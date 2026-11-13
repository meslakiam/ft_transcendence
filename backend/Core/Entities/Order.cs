namespace Core.Entities;

public class Order : BaseEntity
{
    public required string BuyerId { get; set; }
    public AppUser? Buyer { get; set; }

    // Client-generated, stable across retries. Unique per buyer.
    public Guid CheckoutId { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;

    public required OrderAddress ShippingAddress { get; set; }

    public int DeliveryMethodId { get; set; }
    public required string DeliveryMethodName { get; set; }
    public decimal DeliveryPrice { get; set; }

    public decimal Subtotal { get; set; }
    public decimal Total => Subtotal + DeliveryPrice;

    // Set later by the trusted Stripe service, never from the client.
    public string? PaymentIntentId { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}
