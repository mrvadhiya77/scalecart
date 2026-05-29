namespace ScaleCart.Models.DTOs.Admin;

public class AdminProductListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public int TotalStock { get; set; }
    public int UnitCount { get; set; }
    public bool IsActive { get; set; }
}
