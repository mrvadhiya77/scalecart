namespace ScaleCart.Models.DTOs.Cart;

public class AddToCartDto
{
    public int ProductUnitId { get; set; }
    public int Quantity { get; set; } = 1;
}
