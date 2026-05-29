namespace ScaleCart.Models.Entities;

public class CartItem : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int ProductUnitId { get; set; }
    public int Quantity { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ProductUnit ProductUnit { get; set; } = null!;
}
