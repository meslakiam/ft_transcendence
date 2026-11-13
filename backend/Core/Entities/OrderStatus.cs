namespace Core.Entities;

// Only Stripe webhook/payment workflows should transition an order out of PendingPayment.
public enum OrderStatus
{
    PendingPayment = 0,
    Paid = 1,
    PaymentFailed = 2,
    Cancelled = 3,
    Refunded = 4
}
