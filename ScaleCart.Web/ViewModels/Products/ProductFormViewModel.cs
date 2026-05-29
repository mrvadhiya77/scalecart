using System.ComponentModel.DataAnnotations;

namespace ScaleCart.Web.ViewModels.Products;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(200), Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required, Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public string? CurrentImageUrl { get; set; }

    [Display(Name = "Product image")]
    public IFormFile? ImageFile { get; set; }

    public List<ProductUnitRowViewModel> Units { get; set; } = new();
}

public class ProductUnitRowViewModel
{
    public int? Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a unit.")]
    [Display(Name = "Unit")]
    public int UnitId { get; set; }

    [Range(0.01, 999999999), Display(Name = "Price")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue), Display(Name = "Stock")]
    public int Stock { get; set; }

    [Display(Name = "Default")]
    public bool IsDefault { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
