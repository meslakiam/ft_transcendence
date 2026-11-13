using Core.Entities;

namespace API.DTOs;

public sealed record OrderItemDto(
    int ProductId,
    string ProductName,
    string PictureUrl,
    string? SellerId,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record OrderDto(
    int Id,
    Guid CheckoutId,
    DateTimeOffset CreatedAt,
    string Status,
    OrderAddress ShippingAddress,
    int DeliveryMethodId,
    string DeliveryMethodName,
    decimal DeliveryPrice,
    decimal Subtotal,
    decimal Total,
    IReadOnlyList<OrderItemDto> Items)
{
    public static OrderDto FromEntity(Order order) => new(
        order.Id,
        order.CheckoutId,
        order.CreatedAt,
        order.Status.ToString(),
        order.ShippingAddress,
        order.DeliveryMethodId,
        order.DeliveryMethodName,
        order.DeliveryPrice,
        order.Subtotal,
        order.Total,
        order.Items.Select(x => new OrderItemDto(
            x.ProductId, x.ProductName, x.PictureUrl, x.SellerId,
            x.UnitPrice, x.Quantity, x.UnitPrice * x.Quantity)).ToList());
}

public sealed record OrderListDto(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<OrderDto> Items);
