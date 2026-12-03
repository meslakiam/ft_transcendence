namespace Core.Entities;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public ShoppingCart Cart { get; set; } = null!;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}