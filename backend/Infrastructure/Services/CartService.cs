using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CartService(
    ICartRepository cartRepository,
    StoreContext context,
    ICacheService cache) : ICartService
{
    private const string LegacyAccountCartKeyPrefix = "cart:user:";

    public async Task<CartView> GetCartViewAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        var cart = await cartRepository.GetByOwnerAsync(ownerKind, ownerId, cancellationToken);
        if (cart is null && ownerKind == CartOwnerKind.Account)
        {
            cart = await TryMigrateLegacyRedisCartAsync(ownerId, cancellationToken);
        }

        var isSignedIn = ownerKind == CartOwnerKind.Account;
        return await BuildCartViewAsync(cart, isSignedIn, cancellationToken);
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

        var products = productIds.Count > 0
            ? await context.Products
                .AsNoTracking()
                .Include(p => p.Images)
                .Include(p => p.Owner)
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, cancellationToken)
            : new Dictionary<int, Product>();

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
            var deliveryMethod = await context.DeliveryMethods
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    dm => dm.Id == requestedDeliveryMethodId,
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

    public async Task<bool> DeleteCartAsync(string key)
    {
        if (TryParseOwnerKey(key, out var ownerKind, out var ownerId))
        {
            if (ownerKind == CartOwnerKind.Account)
            {
                var now = DateTime.UtcNow;

                await cartRepository.ExecuteInTransactionAsync(async ct =>
                {
                    var existing = await cartRepository.LockForUpdateAsync(
                        CartOwnerKind.Account,
                        ownerId,
                        ct);

                    if (existing is not null)
                    {
                        foreach (var item in existing.Items.ToList())
                        {
                            existing.Items.Remove(item);
                            context.CartItems.Remove(item);
                        }

                        existing.DeliveryMethodId = null;
                        existing.Revision += 1;
                        existing.UpdatedAt = now;
                        await cartRepository.SaveWithOperationAsync(existing, null, ct);
                        return true;
                    }

                    var emptyCart = new ShoppingCart
                    {
                        OwnerKind = CartOwnerKind.Account,
                        OwnerId = ownerId,
                        Revision = 1,
                        DeliveryMethodId = null,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Items = []
                    };

                    await cartRepository.SaveWithOperationAsync(emptyCart, null, ct);
                    return true;
                });

                try
                {
                    await cache.DeleteAsync(key);
                }
                catch
                {
                }

                return true;
            }

            var deleted = false;
            var guestCart = await cartRepository.GetByOwnerAsync(ownerKind, ownerId);
            if (guestCart is not null)
            {
                context.ShoppingCarts.Remove(guestCart);
                await context.SaveChangesAsync();
                deleted = true;
            }

            try
            {
                if (await cache.DeleteAsync(key))
                {
                    deleted = true;
                }
            }
            catch
            {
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
                return await TryMigrateLegacyRedisCartAsync(ownerId, CancellationToken.None);
            }

            return null;
        }

        return await cache.GetAsync<ShoppingCart>(key);
    }

    public async Task<ShoppingCart?> SetCartAsync(ShoppingCart cart)
    {
        var now = DateTime.UtcNow;

        var saved = await cartRepository.ExecuteInTransactionAsync(async ct =>
        {
            var existing = await cartRepository.LockForUpdateAsync(
                cart.OwnerKind,
                cart.OwnerId,
                ct);

            if (existing is null)
            {
                var created = new ShoppingCart
                {
                    OwnerKind = cart.OwnerKind,
                    OwnerId = cart.OwnerId,
                    Revision = 1,
                    DeliveryMethodId = cart.DeliveryMethodId,
                    CreatedAt = now,
                    UpdatedAt = now,
                    Items = cart.Items
                        .Select(i => new CartItem
                        {
                            ProductId = i.ProductId,
                            Quantity = i.Quantity
                        })
                        .ToList()
                };

                await cartRepository.SaveWithOperationAsync(created, null, ct);
                return created;
            }

            existing.DeliveryMethodId = cart.DeliveryMethodId;
            existing.Revision += 1;
            existing.UpdatedAt = now;

            var desiredByProductId = cart.Items.ToDictionary(i => i.ProductId, i => i.Quantity);

            foreach (var existingItem in existing.Items.ToList())
            {
                if (desiredByProductId.TryGetValue(existingItem.ProductId, out var newQuantity))
                {
                    existingItem.Quantity = newQuantity;
                    desiredByProductId.Remove(existingItem.ProductId);
                }
                else
                {
                    existing.Items.Remove(existingItem);
                    context.CartItems.Remove(existingItem);
                }
            }

            foreach (var (productId, quantity) in desiredByProductId)
            {
                existing.Items.Add(new CartItem
                {
                    CartId = existing.Id,
                    ProductId = productId,
                    Quantity = quantity
                });
            }

            await cartRepository.SaveWithOperationAsync(existing, null, ct);
            return existing;
        });

        if (cart.OwnerKind == CartOwnerKind.Account)
        {
            try
            {
                await cache.DeleteAsync($"{LegacyAccountCartKeyPrefix}{cart.OwnerId}");
            }
            catch
            {
            }
        }

        return saved;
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

    private async Task<ShoppingCart?> TryMigrateLegacyRedisCartAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var legacyKey = $"{LegacyAccountCartKeyPrefix}{userId}";
        var legacyCart = await cache.GetAsync<LegacyRedisCart>(legacyKey);
        if (legacyCart is null)
        {
            return null;
        }

        var rawItems = (legacyCart.Items ?? [])
            .Where(i => i.ProductId > 0 && i.Quantity > 0)
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = Math.Clamp(g.Sum(x => x.Quantity), 1, 99)
            })
            .Take(50)
            .ToList();

        if (rawItems.Count == 0 && legacyCart.DeliveryMethodId is null)
        {
            return null;
        }

        ShoppingCart? migrated;
        try
        {
            migrated = await cartRepository.ExecuteInTransactionAsync(async ct =>
            {
                var existing = await cartRepository.LockForUpdateAsync(
                    CartOwnerKind.Account,
                    userId,
                    ct);

                if (existing is not null)
                {
                    return existing;
                }

                var candidateProductIds = rawItems.Select(i => i.ProductId).ToList();
                var existingProductIds = candidateProductIds.Count > 0
                    ? (await context.Products
                        .AsNoTracking()
                        .Where(p => candidateProductIds.Contains(p.Id))
                        .Select(p => p.Id)
                        .ToListAsync(ct))
                        .ToHashSet()
                    : [];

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
                    var deliveryMethodExists = await context.DeliveryMethods
                        .AsNoTracking()
                        .AnyAsync(dm => dm.Id == requestedDeliveryMethodId, ct);

                    if (deliveryMethodExists)
                    {
                        validDeliveryMethodId = requestedDeliveryMethodId;
                    }
                }

                if (validItems.Count == 0 && validDeliveryMethodId is null)
                {
                    return null;
                }

                var cart = new ShoppingCart
                {
                    OwnerKind = CartOwnerKind.Account,
                    OwnerId = userId,
                    Revision = 1,
                    DeliveryMethodId = validDeliveryMethodId,
                    Items = validItems
                };

                await cartRepository.SaveWithOperationAsync(cart, null, ct);
                return cart;
            }, cancellationToken);
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            migrated = await cartRepository.GetByOwnerAsync(
                CartOwnerKind.Account,
                userId,
                cancellationToken);
        }

        try
        {
            await cache.DeleteAsync(legacyKey);
        }
        catch
        {
        }

        return migrated;
    }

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
