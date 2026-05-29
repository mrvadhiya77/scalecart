namespace ScaleCart.Models.DTOs.Products;

public class ProductUnitDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
}
