using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class CartRepository(StoreContext context) : ICartRepository
{
    public async Task<ShoppingCart?> GetByOwnerAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default)
    {
        return await context.ShoppingCarts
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

    public async Task SaveWithOperationAsync(
        ShoppingCart cart,
        CartOperation? operation = null,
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

            await context.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);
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
            throw;
        }
    }
}
