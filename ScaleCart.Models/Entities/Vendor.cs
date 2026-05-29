using ScaleCart.Models.Enums;

namespace ScaleCart.Models.Entities;

public class Vendor : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VendorStatus Status { get; set; } = VendorStatus.Pending;
    public DateTime? ApprovedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = [];
}
