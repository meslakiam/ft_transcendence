using Core.Entities;
using Core.Enums;

namespace Core.Interfaces;

public interface ICartRepository
{
    bool HasActiveTransaction { get; }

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

    Task<Dictionary<int, Product>> GetProductsByIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default);

    Task<HashSet<int>> GetExistingProductIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default);

    Task<DeliveryMethod?> GetDeliveryMethodByIdAsync(
        int deliveryMethodId,
        CancellationToken cancellationToken = default);

    Task<Product?> LockProductForStockCheckAsync(
        int productId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteByOwnerAsync(
        CartOwnerKind ownerKind,
        string ownerId,
        CancellationToken cancellationToken = default);

    Task SaveWithOperationAsync(
        ShoppingCart cart,
        CartOperation? operation = null,
        CartPendingEvent? pendingEvent = null,
        CancellationToken cancellationToken = default);

    void RemoveItem(CartItem item);

    void RemoveItems(IEnumerable<CartItem> items);

    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken = default);
}
