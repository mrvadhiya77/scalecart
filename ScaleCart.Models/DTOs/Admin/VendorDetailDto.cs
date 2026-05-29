using ScaleCart.Models.Enums;

namespace ScaleCart.Models.DTOs.Admin;

public class VendorDetailDto
{
    public int Id { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VendorStatus Status { get; set; }
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public int ProductCount { get; set; }
}
