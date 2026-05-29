using ScaleCart.Models.Enums;

namespace ScaleCart.Models.DTOs.Admin;

public class VendorListDto
{
    public int Id { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public VendorStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
