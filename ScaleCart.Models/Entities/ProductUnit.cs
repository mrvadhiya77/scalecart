namespace ScaleCart.Models.Entities;

public class ProductUnit : BaseEntity
{
    public int ProductId { get; set; }

    public int UnitId { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;

    public Product Product { get; set; } = null!;

    public Unit Unit { get; set; } = null!;

    public ICollection<CartItem> CartItems { get; set; } = [];

    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
