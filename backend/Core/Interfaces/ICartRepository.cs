using Core.Entities;
using Core.Enums;

namespace Core.Interfaces;

public interface ICartRepository
{
    Task<ShoppingCart?> GetByOwnerAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default);

    Task<ShoppingCart?> LockForUpdateAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default);

    Task<CartOperation?> FindOperationAsync(
        int cartId,
        string operationId,
        CancellationToken cancellationToken = default);

    Task SaveWithOperationAsync(
        ShoppingCart cart,
        CartOperation? operation = null,
        CancellationToken cancellationToken = default);

    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken = default);
}
