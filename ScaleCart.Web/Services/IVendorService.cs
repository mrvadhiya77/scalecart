using ScaleCart.Models.DTOs.Vendors;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface IVendorService
{
    Task<Vendor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<VendorDashboardDto?> GetDashboardAsync(string userId, CancellationToken cancellationToken = default);
}
