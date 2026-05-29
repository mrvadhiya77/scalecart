namespace ScaleCart.Models.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? PrimaryImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public IReadOnlyList<ProductUnitDto> Units { get; set; } = [];

    /// <summary>Units customers can purchase (active only).</summary>
    public IReadOnlyList<ProductUnitDto> ActiveUnits =>
        Units.Where(u => u.IsActive).ToList();

    public decimal MinPrice => ActiveUnits.Count == 0 ? 0m : ActiveUnits.Min(u => u.Price);
    public decimal MaxPrice => ActiveUnits.Count == 0 ? 0m : ActiveUnits.Max(u => u.Price);
    public int TotalStock => ActiveUnits.Sum(u => u.Stock);
    public ProductUnitDto? DefaultUnit =>
        ActiveUnits.FirstOrDefault(u => u.IsDefault) ?? ActiveUnits.OrderBy(u => u.Price).FirstOrDefault();
}
