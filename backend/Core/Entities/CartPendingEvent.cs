namespace Core.Entities;

public class CartPendingEvent : BaseEntity
{
    public int CartId { get; set; }
    public ShoppingCart Cart { get; set; } = null!;
    public int Revision { get; set; }
    public required string EventType { get; set; }
    public required string Payload { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
}
