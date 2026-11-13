namespace Core.Entities;

// Product and seller details are snapshots so historical orders survive catalog edits.
public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public required string ProductName { get; set; }
    public required string PictureUrl { get; set; }
    public string? SellerId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
