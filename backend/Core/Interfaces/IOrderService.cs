using Core.Entities;

namespace Core.Interfaces;

public enum CreateOrderFailure
{
    None,
    EmptyCart,
    InvalidCart,
    ProductUnavailable,
    InvalidDeliveryMethod
}

public sealed record CreateOrderResult(
    Order? Order,
    CreateOrderFailure Failure = CreateOrderFailure.None,
    bool Created = false);

public sealed record OrderPage(
    IReadOnlyList<Order> Orders,
    int TotalCount);

public interface IOrderService
{
    Task<CreateOrderResult> CreateAsync(
        string buyerId,
        Guid checkoutId,
        OrderAddress shippingAddress,
        CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(
        string buyerId,
        int orderId,
        CancellationToken cancellationToken = default);

    Task<OrderPage> GetForBuyerAsync(
        string buyerId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
