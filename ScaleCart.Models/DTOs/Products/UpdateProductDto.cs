namespace ScaleCart.Models.DTOs.Products;

public class UpdateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public bool IsActive { get; set; } = true;
    public IList<ProductUnitInputDto> Units { get; set; } = new List<ProductUnitInputDto>();
}
