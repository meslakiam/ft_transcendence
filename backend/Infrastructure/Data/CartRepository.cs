using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class CartRepository(StoreContext context) : ICartRepository
{
    public bool HasActiveTransaction => context.Database.CurrentTransaction is not null;

    public async Task<ShoppingCart?> GetByOwnerAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        return await context.ShoppingCarts
            .AsNoTracking()
            .Include(c => c.Items)
            .SingleOrDefaultAsync(
                c => c.OwnerKind == ownerKind && c.OwnerId == ownerId,
                cancellationToken);
    }

    public async Task<ShoppingCart?> LockForUpdateAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        var trackedCarts = context.ChangeTracker.Entries<ShoppingCart>()
            .Where(e => e.Entity.OwnerKind == ownerKind && e.Entity.OwnerId == ownerId)
            .ToList();

        foreach (var entry in trackedCarts)
        {
            var trackedCartId = entry.Entity.Id;
            if (trackedCartId != 0)
            {
                var trackedItems = context.ChangeTracker.Entries<CartItem>()
                    .Where(e => e.Entity.CartId == trackedCartId)
                    .ToList();

                foreach (var itemEntry in trackedItems)
                {
                    itemEntry.State = EntityState.Detached;
                }
            }

            foreach (var item in entry.Entity.Items.ToList())
            {
                var itemEntry = context.Entry(item);
                if (itemEntry.State != EntityState.Detached)
                {
                    itemEntry.State = EntityState.Detached;
                }
            }

            entry.State = EntityState.Detached;
        }

        var ownerKindValue = ownerKind.ToString();

        var cart = await context.ShoppingCarts
            .FromSqlInterpolated(
                $"SELECT * FROM [ShoppingCarts] WITH (UPDLOCK, HOLDLOCK) WHERE [OwnerKind] = {ownerKindValue} AND [OwnerId] = {ownerId}")
            .SingleOrDefaultAsync(cancellationToken);

        if (cart is not null)
        {
            await context.Entry(cart)
                .Collection(c => c.Items)
                .LoadAsync(cancellationToken);
        }

        return cart;
    }

    public async Task<CartOperation?> FindOperationAsync(
        int cartId,
        string operationId,
        CancellationToken cancellationToken = default)
    {
        return await context.CartOperations
            .AsNoTracking()
            .SingleOrDefaultAsync(
                o => o.CartId == cartId && o.OperationId == operationId,
                cancellationToken);
    }

    public async Task<Dictionary<int, Product>> GetProductsByIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default)
    {
        if (productIds.Count == 0)
        {
            return [];
        }

        return await context.Products
            .AsNoTracking()
            .Include(p => p.Images)
            .Include(p => p.Owner)
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);
    }

    public async Task<HashSet<int>> GetExistingProductIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default)
    {
        if (productIds.Count == 0)
        {
            return [];
        }

        var existingIds = await context.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        return existingIds.ToHashSet();
    }

    public async Task<DeliveryMethod?> GetDeliveryMethodByIdAsync(
        int deliveryMethodId,
        CancellationToken cancellationToken = default)
    {
        return await context.DeliveryMethods
            .AsNoTracking()
            .SingleOrDefaultAsync(
                dm => dm.Id == deliveryMethodId,
                cancellationToken);
    }

    public async Task<Product?> LockProductForStockCheckAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var trackedProducts = context.ChangeTracker.Entries<Product>()
            .Where(e => e.Entity.Id == productId)
            .ToList();

        foreach (var entry in trackedProducts)
        {
            entry.State = EntityState.Detached;
        }

        var product = await context.Products
            .FromSqlInterpolated(
                $"SELECT * FROM [Products] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {productId}")
            .SingleOrDefaultAsync(cancellationToken);

        if (product is not null)
        {
            await context.Entry(product)
                .Reference(p => p.Owner)
                .LoadAsync(cancellationToken);
        }

        return product;
    }

    public async Task<bool> DeleteByOwnerAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        return await ExecuteInTransactionAsync(async ct =>
        {
            var cart = await LockForUpdateAsync(ownerKind, ownerId, ct);
            if (cart is null)
            {
                return false;
            }

            context.ShoppingCarts.Remove(cart);
            await context.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }

    public async Task SaveWithOperationAsync(
        ShoppingCart cart,
        CartOperation? operation = null,
        CartPendingEvent? pendingEvent = null,
        CancellationToken cancellationToken = default)
    {
        await ExecuteInTransactionAsync(async ct =>
        {
            if (cart.Id == 0 && context.Entry(cart).State == EntityState.Detached)
            {
                context.ShoppingCarts.Add(cart);
            }

            if (operation is not null)
            {
                if (operation.CartId == 0)
                {
                    operation.Cart = cart;
                }

                context.CartOperations.Add(operation);
            }

            if (pendingEvent is not null)
            {
                if (pendingEvent.CartId == 0)
                {
                    pendingEvent.Cart = cart;
                }

                context.CartPendingEvents.Add(pendingEvent);
            }

            await context.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
    }

    public void RemoveItem(CartItem item)
    {
        context.CartItems.Remove(item);
    }

    public void RemoveItems(IEnumerable<CartItem> items)
    {
        context.CartItems.RemoveRange(items);
    }

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken = default)
    {
        if (context.Database.CurrentTransaction is not null)
        {
            return await action(cancellationToken);
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
