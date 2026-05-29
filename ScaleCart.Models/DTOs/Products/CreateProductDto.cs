namespace ScaleCart.Models.DTOs.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int VendorId { get; set; }
    public IList<ProductUnitInputDto> Units { get; set; } = new List<ProductUnitInputDto>();
}
