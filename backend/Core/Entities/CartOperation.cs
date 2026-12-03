namespace Core.Entities;

public class CartOperation
{
    public int CartId { get; set; }
    public ShoppingCart Cart { get; set; } = null!;
    public required string OperationId { get; set; }
    public required string RequestFingerprint { get; set; }
    public int AppliedRevision { get; set; }
    public required string Outcome { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
