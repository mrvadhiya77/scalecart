namespace ScaleCart.Models.DTOs.Products;

public class ProductUnitInputDto
{
    public int? Id { get; set; }
    public int UnitId { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
