using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Core.Models;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CartService(
    ICartRepository cartRepository,
    ICacheService cache,
    ILogger<CartService> logger) : ICartService
{
    private const string LegacyAccountCartKeyPrefix = "cart:user:";
    private const string StorageUnavailableMessage = "Cart storage is temporarily unavailable. Please try again.";
    private const int MaxDistinctLines = 50;
    private const int MaxItemQuantity = 99;
    private const int MaxOperationIdLength = 128;

    private static readonly JsonSerializerOptions OutcomeJsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<CartView> GetCartViewAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        var cart = await cartRepository.GetByOwnerAsync(ownerKind, ownerId, cancellationToken);
        if (cart is null && ownerKind == CartOwnerKind.Account)
        {
            cart = await EnsureLegacyRedisCartImportedAsync(ownerId, cancellationToken);
        }

        var isSignedIn = ownerKind == CartOwnerKind.Account;
        var view = await BuildCartViewAsync(cart, isSignedIn, cancellationToken);

        if (cart is null)
        {
            return view;
        }

        var currentHash = ComputeDisplayedDataHash(view);
        if (string.Equals(cart.DisplayedDataHash, currentHash, StringComparison.Ordinal))
        {
            return view;
        }

        return await cartRepository.ExecuteInTransactionAsync(async ct =>
        {
            var lockedCart = await cartRepository.LockForUpdateAsync(ownerKind, ownerId, ct);
            if (lockedCart is null)
            {
                return await BuildCartViewAsync(null, isSignedIn, ct);
            }

            return await SyncDisplayedDataIfChangedAsync(
                lockedCart,
                isSignedIn,
                DateTime.UtcNow,
                ct);
        }, cancellationToken);
    }

    public async Task<CartView> BuildCartViewAsync(
        ShoppingCart? cart,
        bool isSignedIn,
        CancellationToken cancellationToken = default)
    {
        if (cart is null)
        {
            return new CartView(
                CartId: null,
                Revision: 0,
                ItemCount: 0,
                Lines: [],
                Currency: "USD",
                Subtotal: 0m,
                DeliveryMethodId: null,
                DeliveryFee: null,
                Total: null,
                CanStartCheckout: false,
                CanCheckout: false,
                Issues: [],
                AdjustmentNotices: []);
        }

        var productIds = cart.Items
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        var products = await cartRepository.GetProductsByIdsAsync(
            productIds,
            cancellationToken);

        var lines = new List<CartLineView>(cart.Items.Count);
        var issues = new List<CartIssue>();
        var subtotal = 0m;
        var hasUnavailableLine = false;

        foreach (var item in cart.Items)
        {
            products.TryGetValue(item.ProductId, out var product);

            var pictureUrl = product?.Images
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.Id)
                .Select(i => i.Url)
                .FirstOrDefault() ?? string.Empty;

            if (product is null || product.Owner?.IsDeleted == true || product.QuantityInStock <= 0)
            {
                hasUnavailableLine = true;
                lines.Add(new CartLineView(
                    ProductId: item.ProductId,
                    ProductName: product?.Name ?? string.Empty,
                    PictureUrl: pictureUrl,
                    Quantity: item.Quantity,
                    AvailableQuantity: 0,
                    UnitPrice: null,
                    LineTotal: null,
                    Status: "productUnavailable"));

                issues.Add(new CartIssue(
                    Code: "productUnavailable",
                    ProductId: item.ProductId,
                    Message: "This product is no longer available."));
                continue;
            }

            var unitPrice = product.Price;
            var lineTotal = unitPrice * item.Quantity;
            subtotal += lineTotal;

            var status = "ok";
            if (item.Quantity > product.QuantityInStock)
            {
                status = "stockShort";
                issues.Add(new CartIssue(
                    Code: "stockShort",
                    ProductId: item.ProductId,
                    Message: $"Only {product.QuantityInStock} left in stock."));
            }

            lines.Add(new CartLineView(
                ProductId: item.ProductId,
                ProductName: product.Name,
                PictureUrl: pictureUrl,
                Quantity: item.Quantity,
                AvailableQuantity: product.QuantityInStock,
                UnitPrice: unitPrice,
                LineTotal: lineTotal,
                Status: status));
        }

        int? deliveryMethodId = null;
        decimal? deliveryFee = null;

        if (cart.DeliveryMethodId is int requestedDeliveryMethodId)
        {
            var deliveryMethod = await cartRepository.GetDeliveryMethodByIdAsync(
                requestedDeliveryMethodId,
                cancellationToken);

            if (deliveryMethod is not null)
            {
                deliveryMethodId = deliveryMethod.Id;
                deliveryFee = deliveryMethod.Price;
            }
        }

        var itemCount = cart.Items.Sum(i => i.Quantity);
        decimal? total = !hasUnavailableLine && deliveryFee is not null
            ? subtotal + deliveryFee.Value
            : null;
        var canStartCheckout = isSignedIn && lines.Count > 0 && issues.Count == 0;
        var canCheckout = canStartCheckout && deliveryFee is not null;

        return new CartView(
            CartId: cart.Id,
            Revision: cart.Revision,
            ItemCount: itemCount,
            Lines: lines,
            Currency: "USD",
            Subtotal: subtotal,
            DeliveryMethodId: deliveryMethodId,
            DeliveryFee: deliveryFee,
            Total: total,
            CanStartCheckout: canStartCheckout,
            CanCheckout: canCheckout,
            Issues: issues,
            AdjustmentNotices: []);
    }

    public async Task<CartCommandResult> ExecuteCommandAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CartCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!TryNormalizeCommand(command, out var normalized, out var validationError))
        {
            return new CartCommandResult(
                CartCommandStatus.BadRequest,
                Message: validationError);
        }

        var isSignedIn = ownerKind == CartOwnerKind.Account;
        var shouldDeleteLegacyRedisKey = false;

        var result = await cartRepository.ExecuteInTransactionAsync(async ct =>
        {
            var now = DateTime.UtcNow;
            var cart = await cartRepository.LockForUpdateAsync(ownerKind, ownerId, ct);

            if (cart is null && ownerKind == CartOwnerKind.Account)
            {
                var importResult = await ImportLegacyRedisCartLockedAsync(ownerId, now, ct);
                if (importResult.StorageUnavailable)
                {
                    throw new CartStorageUnavailableException(StorageUnavailableMessage);
                }

                cart = importResult.Cart;
                if (importResult.HadLegacyRedisKey)
                {
                    shouldDeleteLegacyRedisKey = true;
                }
            }

            if (cart is not null)
            {
                var existingOperation = await cartRepository.FindOperationAsync(
                    cart.Id,
                    normalized.OperationId,
                    ct);

                if (existingOperation is not null)
                {
                    if (string.Equals(
                            existingOperation.RequestFingerprint,
                            normalized.RequestFingerprint,
                            StringComparison.Ordinal))
                    {
                        var recordedView = JsonSerializer.Deserialize<CartView>(
                            existingOperation.Outcome,
                            OutcomeJsonOptions);

                        if (recordedView is not null)
                        {
                            return new CartCommandResult(CartCommandStatus.Ok, Cart: recordedView);
                        }

                        var fallbackView = await SyncDisplayedDataIfChangedAsync(
                            cart,
                            isSignedIn,
                            now,
                            ct);
                        return new CartCommandResult(CartCommandStatus.Ok, Cart: fallbackView);
                    }

                    var conflictView = await SyncDisplayedDataIfChangedAsync(
                        cart,
                        isSignedIn,
                        now,
                        ct);
                    return new CartCommandResult(
                        CartCommandStatus.Conflict,
                        Cart: conflictView,
                        ErrorCode: "operationConflict");
                }
            }

            Product? lockedProduct = null;
            var requiresProductLock = normalized.Kind == CartCommandKind.Add ||
                (normalized.Kind == CartCommandKind.SetQuantity &&
                 cart is not null &&
                 cart.Items.FirstOrDefault(i => i.ProductId == normalized.ProductId!.Value) is { } existingItem &&
                 normalized.Quantity!.Value > existingItem.Quantity);

            if (requiresProductLock)
            {
                lockedProduct = await cartRepository.LockProductForStockCheckAsync(
                    normalized.ProductId!.Value,
                    ct);
            }

            var currentView = cart is not null
                ? await SyncDisplayedDataIfChangedAsync(cart, isSignedIn, now, ct)
                : await BuildCartViewAsync(null, isSignedIn, ct);

            if (normalized.Kind != CartCommandKind.Add &&
                currentView.Revision != normalized.ExpectedRevision!.Value)
            {
                return new CartCommandResult(
                    CartCommandStatus.Conflict,
                    Cart: currentView,
                    ErrorCode: "staleRevision");
            }

            CartCommandResult? commandError = null;
            switch (normalized.Kind)
            {
                case CartCommandKind.Add:
                    (cart, commandError) = ApplyAdd(
                        cart,
                        ownerKind,
                        ownerId,
                        normalized,
                        lockedProduct,
                        currentView,
                        now);
                    break;

                case CartCommandKind.SetQuantity:
                    commandError = ApplySetQuantity(
                        cart,
                        normalized,
                        lockedProduct,
                        currentView);
                    break;

                case CartCommandKind.Remove:
                    cart = ApplyRemove(cart, ownerKind, ownerId, normalized, now);
                    break;

                case CartCommandKind.Clear:
                    cart = ApplyClear(cart, ownerKind, ownerId, now);
                    if (ownerKind == CartOwnerKind.Account)
                    {
                        shouldDeleteLegacyRedisKey = true;
                    }
                    break;

                case CartCommandKind.SetDeliveryMethod:
                    (cart, commandError) = await ApplySetDeliveryMethodAsync(
                        cart,
                        ownerKind,
                        ownerId,
                        normalized,
                        now,
                        ct);
                    break;
            }

            if (commandError is not null)
            {
                return commandError;
            }

            return await CommitCartCommandAsync(cart!, normalized, isSignedIn, now, ct);
        }, cancellationToken);

        if (shouldDeleteLegacyRedisKey && ownerKind == CartOwnerKind.Account)
        {
            await CleanupLegacyRedisKeyBestEffortAsync($"{LegacyAccountCartKeyPrefix}{ownerId}");
        }

        return result;
    }

    public async Task<bool> DeleteCartAsync(string key)
    {
        if (TryParseOwnerKey(key, out var ownerKind, out var ownerId))
        {
            if (ownerKind == CartOwnerKind.Account)
            {
                var now = DateTime.UtcNow;

                await cartRepository.ExecuteInTransactionAsync(async ct =>
                {
                    var cart = await cartRepository.LockForUpdateAsync(
                        CartOwnerKind.Account,
                        ownerId,
                        ct);

                    cart = ApplyClear(cart, CartOwnerKind.Account, ownerId, now);
                    cart.Revision += 1;
                    cart.UpdatedAt = now;

                    await SaveCartSnapshotAndEventAsync(
                        cart,
                        isSignedIn: true,
                        now,
                        operation: null,
                        cancellationToken: ct);
                    return true;
                });

                await CleanupLegacyRedisKeyBestEffortAsync(key);
                return true;
            }

            var deleted = await cartRepository.DeleteByOwnerAsync(ownerKind, ownerId);

            try
            {
                if (await cache.DeleteAsync(key))
                {
                    deleted = true;
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Failed to delete guest Redis cart key {CartKey}",
                    key);
            }

            return deleted;
        }

        return await cache.DeleteAsync(key);
    }

    public async Task<ShoppingCart?> GetCartAsync(string key)
    {
        if (TryParseOwnerKey(key, out var ownerKind, out var ownerId))
        {
            var sqlCart = await cartRepository.GetByOwnerAsync(ownerKind, ownerId);
            if (sqlCart is not null)
            {
                return sqlCart;
            }

            if (ownerKind == CartOwnerKind.Account)
            {
                return await EnsureLegacyRedisCartImportedAsync(ownerId, CancellationToken.None);
            }

            return null;
        }

        return await cache.GetAsync<ShoppingCart>(key);
    }

    private async Task<CartView> SyncDisplayedDataIfChangedAsync(
        ShoppingCart lockedCart,
        bool isSignedIn,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var lockedView = await BuildCartViewAsync(lockedCart, isSignedIn, cancellationToken);
        var lockedHash = ComputeDisplayedDataHash(lockedView);

        if (string.Equals(lockedCart.DisplayedDataHash, lockedHash, StringComparison.Ordinal))
        {
            return lockedView;
        }

        lockedCart.Revision += 1;
        lockedCart.UpdatedAt = now;

        var bumpedView = lockedView with { Revision = lockedCart.Revision };
        return await SaveCartSnapshotAndEventAsync(
            lockedCart,
            isSignedIn,
            now,
            operation: null,
            prebuiltView: bumpedView,
            precomputedHash: lockedHash,
            cancellationToken: cancellationToken);
    }

    private static CartCommandResult? ValidateStockIncrease(
        Product? product,
        long desiredQuantity,
        bool isNewLine,
        int currentLineCount,
        CartView currentView)
    {
        if (product is null || product.Owner?.IsDeleted == true || product.QuantityInStock <= 0)
        {
            return new CartCommandResult(
                CartCommandStatus.Conflict,
                Cart: currentView,
                ErrorCode: "productUnavailable");
        }

        if (isNewLine && currentLineCount >= MaxDistinctLines)
        {
            return new CartCommandResult(
                CartCommandStatus.Conflict,
                Cart: currentView,
                ErrorCode: "cartFull");
        }

        var maxAllowed = Math.Min(MaxItemQuantity, product.QuantityInStock);
        if (desiredQuantity > maxAllowed)
        {
            return new CartCommandResult(
                CartCommandStatus.Conflict,
                Cart: currentView,
                ErrorCode: "stockShort");
        }

        return null;
    }

    private static (ShoppingCart? Cart, CartCommandResult? Error) ApplyAdd(
        ShoppingCart? cart,
        CartOwnerKind ownerKind,
        string ownerId,
        NormalizedCommand normalized,
        Product? lockedProduct,
        CartView currentView,
        DateTime now)
    {
        var productId = normalized.ProductId!.Value;
        var amount = normalized.Amount!.Value;
        var existingItem = cart?.Items.FirstOrDefault(i => i.ProductId == productId);
        var desiredQuantity = existingItem is null
            ? (long)amount
            : (long)existingItem.Quantity + amount;

        var stockError = ValidateStockIncrease(
            lockedProduct,
            desiredQuantity,
            isNewLine: existingItem is null,
            currentLineCount: cart?.Items.Count ?? 0,
            currentView);

        if (stockError is not null)
        {
            return (cart, stockError);
        }

        if (existingItem is null)
        {
            cart ??= CreateEmptyCart(ownerKind, ownerId, now);
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = amount
            });
        }
        else
        {
            existingItem.Quantity = (int)desiredQuantity;
        }

        return (cart, null);
    }

    private static CartCommandResult? ApplySetQuantity(
        ShoppingCart? cart,
        NormalizedCommand normalized,
        Product? lockedProduct,
        CartView currentView)
    {
        var productId = normalized.ProductId!.Value;
        var quantity = normalized.Quantity!.Value;
        var existingItem = cart?.Items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem is null)
        {
            return new CartCommandResult(
                CartCommandStatus.BadRequest,
                Message: "Product is not in the cart.");
        }

        if (quantity > existingItem.Quantity)
        {
            var stockError = ValidateStockIncrease(
                lockedProduct,
                quantity,
                isNewLine: false,
                currentLineCount: cart!.Items.Count,
                currentView);

            if (stockError is not null)
            {
                return stockError;
            }
        }

        existingItem.Quantity = quantity;
        return null;
    }

    private ShoppingCart ApplyRemove(
        ShoppingCart? cart,
        CartOwnerKind ownerKind,
        string ownerId,
        NormalizedCommand normalized,
        DateTime now)
    {
        if (cart is null)
        {
            return CreateEmptyCart(ownerKind, ownerId, now);
        }

        var productId = normalized.ProductId!.Value;
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            cart.Items.Remove(existingItem);
            cartRepository.RemoveItem(existingItem);
        }

        return cart;
    }

    private ShoppingCart ApplyClear(
        ShoppingCart? cart,
        CartOwnerKind ownerKind,
        string ownerId,
        DateTime now)
    {
        if (cart is null)
        {
            return CreateEmptyCart(ownerKind, ownerId, now);
        }

        var itemsToRemove = cart.Items.ToList();
        cart.Items.Clear();
        cartRepository.RemoveItems(itemsToRemove);
        cart.DeliveryMethodId = null;

        return cart;
    }

    private async Task<(ShoppingCart? Cart, CartCommandResult? Error)> ApplySetDeliveryMethodAsync(
        ShoppingCart? cart,
        CartOwnerKind ownerKind,
        string ownerId,
        NormalizedCommand normalized,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (normalized.DeliveryMethodId is int deliveryMethodId)
        {
            var deliveryMethod = await cartRepository.GetDeliveryMethodByIdAsync(
                deliveryMethodId,
                cancellationToken);

            if (deliveryMethod is null || deliveryMethod.Price < 0)
            {
                return (cart, new CartCommandResult(
                    CartCommandStatus.BadRequest,
                    Message: "Invalid delivery method."));
            }
        }

        if (cart is null)
        {
            cart = CreateEmptyCart(ownerKind, ownerId, now, normalized.DeliveryMethodId);
        }
        else
        {
            cart.DeliveryMethodId = normalized.DeliveryMethodId;
        }

        return (cart, null);
    }

    private async Task<CartCommandResult> CommitCartCommandAsync(
        ShoppingCart cart,
        NormalizedCommand normalized,
        bool isSignedIn,
        DateTime now,
        CancellationToken cancellationToken)
    {
        cart.Revision += 1;
        cart.UpdatedAt = now;

        var operation = new CartOperation
        {
            CartId = cart.Id,
            OperationId = normalized.OperationId,
            RequestFingerprint = normalized.RequestFingerprint,
            AppliedRevision = cart.Revision,
            Outcome = string.Empty,
            CreatedAt = now
        };

        var updatedView = await SaveCartSnapshotAndEventAsync(
            cart,
            isSignedIn,
            now,
            operation,
            cancellationToken: cancellationToken);

        return new CartCommandResult(CartCommandStatus.Ok, Cart: updatedView);
    }

    private async Task<CartView> SaveCartSnapshotAndEventAsync(
        ShoppingCart cart,
        bool isSignedIn,
        DateTime now,
        CartOperation? operation = null,
        CartView? prebuiltView = null,
        string? precomputedHash = null,
        CancellationToken cancellationToken = default)
    {
        if (cart.Id == 0)
        {
            await cartRepository.SaveWithOperationAsync(cart, null, null, cancellationToken);
        }

        var view = prebuiltView ?? await BuildCartViewAsync(cart, isSignedIn, cancellationToken);
        var viewJson = JsonSerializer.Serialize(view, OutcomeJsonOptions);
        cart.DisplayedDataHash = precomputedHash ?? ComputeDisplayedDataHash(view);
        cart.CachedViewJson = viewJson;

        if (operation is not null)
        {
            operation.CartId = cart.Id;
            operation.AppliedRevision = cart.Revision;
            operation.Outcome = viewJson;
        }

        var pendingEvent = CreateCartUpdatedPendingEvent(
            cart.Id,
            cart.Revision,
            view,
            now);

        await cartRepository.SaveWithOperationAsync(cart, operation, pendingEvent, cancellationToken);
        return view;
    }

    private async Task<ShoppingCart?> EnsureLegacyRedisCartImportedAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var importResult = await cartRepository.ExecuteInTransactionAsync(async ct =>
        {
            var existing = await cartRepository.LockForUpdateAsync(
                CartOwnerKind.Account,
                userId,
                ct);

            if (existing is not null)
            {
                return new LegacyImportResult(
                    existing,
                    HadLegacyRedisKey: false,
                    StorageUnavailable: false);
            }

            return await ImportLegacyRedisCartLockedAsync(userId, DateTime.UtcNow, ct);
        }, cancellationToken);

        if (importResult.StorageUnavailable)
        {
            throw new CartStorageUnavailableException(StorageUnavailableMessage);
        }

        if (importResult.HadLegacyRedisKey)
        {
            await CleanupLegacyRedisKeyBestEffortAsync($"{LegacyAccountCartKeyPrefix}{userId}");
        }

        return importResult.Cart;
    }

    private async Task<LegacyImportResult> ImportLegacyRedisCartLockedAsync(
        string userId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var legacyKey = $"{LegacyAccountCartKeyPrefix}{userId}";
        var read = await cache.TryGetAsync<LegacyRedisCart>(legacyKey);
        if (!read.Succeeded)
        {
            return new LegacyImportResult(
                Cart: null,
                HadLegacyRedisKey: false,
                StorageUnavailable: true);
        }

        if (!read.Found || read.Value is null)
        {
            return new LegacyImportResult(
                Cart: null,
                HadLegacyRedisKey: false,
                StorageUnavailable: false);
        }

        var legacyCart = read.Value;
        var rawItems = (legacyCart.Items ?? [])
            .Where(i => i.ProductId > 0 && i.Quantity > 0)
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = Math.Clamp(g.Sum(x => x.Quantity), 1, MaxItemQuantity)
            })
            .Take(MaxDistinctLines)
            .ToList();

        if (rawItems.Count == 0 && legacyCart.DeliveryMethodId is null)
        {
            return new LegacyImportResult(
                Cart: null,
                HadLegacyRedisKey: true,
                StorageUnavailable: false);
        }

        var candidateProductIds = rawItems.Select(i => i.ProductId).ToList();
        var existingProductIds = await cartRepository.GetExistingProductIdsAsync(
            candidateProductIds,
            cancellationToken);

        var validItems = rawItems
            .Where(i => existingProductIds.Contains(i.ProductId))
            .Select(i => new CartItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            })
            .ToList();

        int? validDeliveryMethodId = null;
        if (legacyCart.DeliveryMethodId is int requestedDeliveryMethodId)
        {
            var deliveryMethod = await cartRepository.GetDeliveryMethodByIdAsync(
                requestedDeliveryMethodId,
                cancellationToken);

            if (deliveryMethod is not null)
            {
                validDeliveryMethodId = requestedDeliveryMethodId;
            }
        }

        if (validItems.Count == 0 && validDeliveryMethodId is null)
        {
            return new LegacyImportResult(
                Cart: null,
                HadLegacyRedisKey: true,
                StorageUnavailable: false);
        }

        var cart = new ShoppingCart
        {
            OwnerKind = CartOwnerKind.Account,
            OwnerId = userId,
            Revision = 1,
            DeliveryMethodId = validDeliveryMethodId,
            CreatedAt = now,
            UpdatedAt = now,
            Items = validItems
        };

        await SaveCartSnapshotAndEventAsync(
            cart,
            isSignedIn: true,
            now,
            operation: null,
            cancellationToken: cancellationToken);

        return new LegacyImportResult(
            Cart: cart,
            HadLegacyRedisKey: true,
            StorageUnavailable: false);
    }

    private async Task CleanupLegacyRedisKeyBestEffortAsync(string legacyKey)
    {
        if (cartRepository.HasActiveTransaction)
        {
            return;
        }

        try
        {
            var deleted = await cache.DeleteAsync(legacyKey);
            if (!deleted)
            {
                logger.LogWarning(
                    "Legacy Redis cart key {LegacyCartKey} was not deleted after SQL cart commit.",
                    legacyKey);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Failed to delete legacy Redis cart key {LegacyCartKey} after SQL cart commit.",
                legacyKey);
        }
    }

    private static ShoppingCart CreateEmptyCart(
        CartOwnerKind ownerKind,
        string ownerId,
        DateTime now,
        int? deliveryMethodId = null)
    {
        return new ShoppingCart
        {
            OwnerKind = ownerKind,
            OwnerId = ownerId,
            Revision = 0,
            DeliveryMethodId = deliveryMethodId,
            CreatedAt = now,
            UpdatedAt = now,
            Items = []
        };
    }

    private static bool TryNormalizeCommand(
        CartCommand command,
        out NormalizedCommand normalized,
        out string? errorMessage)
    {
        normalized = default!;
        errorMessage = null;

        var operationId = command.OperationId?.Trim();
        if (string.IsNullOrWhiteSpace(operationId) || operationId.Length > MaxOperationIdLength)
        {
            errorMessage = "OperationId is required and must be at most 128 characters.";
            return false;
        }

        var rawType = command.Type?.Trim();
        if (string.IsNullOrWhiteSpace(rawType))
        {
            errorMessage = "Command type is required.";
            return false;
        }

        CartCommandKind kind;
        string canonical;

        if (rawType.Equals("add", StringComparison.OrdinalIgnoreCase))
        {
            if (command.ProductId is not int productId || productId <= 0)
            {
                errorMessage = "ProductId must be greater than 0.";
                return false;
            }

            if (command.Amount is not int amount || amount < 1)
            {
                errorMessage = "Amount must be at least 1.";
                return false;
            }

            kind = CartCommandKind.Add;
            canonical = $"add|productId={productId}|amount={amount}";
        }
        else if (rawType.Equals("setQuantity", StringComparison.OrdinalIgnoreCase))
        {
            if (command.ProductId is not int productId || productId <= 0)
            {
                errorMessage = "ProductId must be greater than 0.";
                return false;
            }

            if (command.Quantity is not int quantity || quantity < 1 || quantity > MaxItemQuantity)
            {
                errorMessage = "Quantity must be between 1 and 99.";
                return false;
            }

            if (command.ExpectedRevision is not int expectedRevision || expectedRevision < 0)
            {
                errorMessage = "ExpectedRevision is required and must be non-negative.";
                return false;
            }

            kind = CartCommandKind.SetQuantity;
            canonical = $"setquantity|productId={productId}|quantity={quantity}|expectedRevision={expectedRevision}";
        }
        else if (rawType.Equals("remove", StringComparison.OrdinalIgnoreCase))
        {
            if (command.ProductId is not int productId || productId <= 0)
            {
                errorMessage = "ProductId must be greater than 0.";
                return false;
            }

            if (command.ExpectedRevision is not int expectedRevision || expectedRevision < 0)
            {
                errorMessage = "ExpectedRevision is required and must be non-negative.";
                return false;
            }

            kind = CartCommandKind.Remove;
            canonical = $"remove|productId={productId}|expectedRevision={expectedRevision}";
        }
        else if (rawType.Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            if (command.ExpectedRevision is not int expectedRevision || expectedRevision < 0)
            {
                errorMessage = "ExpectedRevision is required and must be non-negative.";
                return false;
            }

            kind = CartCommandKind.Clear;
            canonical = $"clear|expectedRevision={expectedRevision}";
        }
        else if (rawType.Equals("setDeliveryMethod", StringComparison.OrdinalIgnoreCase))
        {
            if (command.DeliveryMethodId is int deliveryMethodId && deliveryMethodId <= 0)
            {
                errorMessage = "DeliveryMethodId must be greater than 0.";
                return false;
            }

            if (command.ExpectedRevision is not int expectedRevision || expectedRevision < 0)
            {
                errorMessage = "ExpectedRevision is required and must be non-negative.";
                return false;
            }

            kind = CartCommandKind.SetDeliveryMethod;
            var dmValue = command.DeliveryMethodId?.ToString() ?? "null";
            canonical = $"setdeliverymethod|deliveryMethodId={dmValue}|expectedRevision={expectedRevision}";
        }
        else
        {
            errorMessage = "Unsupported cart command type.";
            return false;
        }

        var fingerprint = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));

        normalized = new NormalizedCommand(
            OperationId: operationId,
            Kind: kind,
            RequestFingerprint: fingerprint,
            ProductId: command.ProductId,
            Amount: command.Amount,
            Quantity: command.Quantity,
            DeliveryMethodId: command.DeliveryMethodId,
            ExpectedRevision: command.ExpectedRevision);

        return true;
    }

    private static string ComputeDisplayedDataHash(CartView view)
    {
        var snapshot = new
        {
            view.Lines,
            view.Currency,
            view.Subtotal,
            view.DeliveryMethodId,
            view.DeliveryFee,
            view.Total,
            view.Issues,
            view.AdjustmentNotices
        };

        var json = JsonSerializer.Serialize(snapshot, OutcomeJsonOptions);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
    }

    private static CartPendingEvent CreateCartUpdatedPendingEvent(
        int cartId,
        int revision,
        CartView view,
        DateTime now)
    {
        var payload = JsonSerializer.Serialize(
            new { cart = view, changes = Array.Empty<object>() },
            OutcomeJsonOptions);

        return new CartPendingEvent
        {
            CartId = cartId,
            Revision = revision,
            EventType = "CartUpdated",
            Payload = payload,
            CreatedAt = now
        };
    }

    private static bool TryParseOwnerKey(
        string key,
        out CartOwnerKind ownerKind,
        out string ownerId)
    {
        if (key.StartsWith(LegacyAccountCartKeyPrefix, StringComparison.Ordinal))
        {
            var userId = key[LegacyAccountCartKeyPrefix.Length..];
            if (!string.IsNullOrWhiteSpace(userId))
            {
                ownerKind = CartOwnerKind.Account;
                ownerId = userId;
                return true;
            }
        }

        const string guestPrefix = "cart:guest:";
        if (key.StartsWith(guestPrefix, StringComparison.Ordinal))
        {
            var guestId = key[guestPrefix.Length..];
            if (!string.IsNullOrWhiteSpace(guestId))
            {
                ownerKind = CartOwnerKind.Guest;
                ownerId = guestId;
                return true;
            }
        }

        ownerKind = default;
        ownerId = string.Empty;
        return false;
    }

    private enum CartCommandKind
    {
        Add,
        SetQuantity,
        Remove,
        Clear,
        SetDeliveryMethod
    }

    private readonly record struct LegacyImportResult(
        ShoppingCart? Cart,
        bool HadLegacyRedisKey,
        bool StorageUnavailable);

    private sealed record NormalizedCommand(
        string OperationId,
        CartCommandKind Kind,
        string RequestFingerprint,
        int? ProductId,
        int? Amount,
        int? Quantity,
        int? DeliveryMethodId,
        int? ExpectedRevision);

    private sealed class LegacyRedisCart
    {
        public List<LegacyRedisCartItem>? Items { get; set; }
        public int? DeliveryMethodId { get; set; }
    }

    private sealed class LegacyRedisCartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
