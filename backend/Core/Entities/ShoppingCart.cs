using Core.Enums;

namespace Core.Entities;

public class ShoppingCart : BaseEntity
{
    public CartOwnerKind OwnerKind { get; set; }
    public required string OwnerId { get; set; }
    public int Revision { get; set; }
    public int? DeliveryMethodId { get; set; }
    public DeliveryMethod? DeliveryMethod { get; set; }
    public string? DisplayedDataHash { get; set; }
    public string? CachedViewJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<CartItem> Items { get; set; } = [];
    public List<CartOperation> Operations { get; set; } = [];
    public List<CartPendingEvent> PendingEvents { get; set; } = [];
}