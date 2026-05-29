using ScaleCart.Models.DTOs.Admin;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateVendorStatusAsync(int vendorId, VendorStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VendorListDto>> GetVendorsAsync(VendorStatus? status = null, CancellationToken cancellationToken = default);
    Task<VendorDetailDto?> GetVendorDetailAsync(int vendorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserListDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserDetailDto?> GetUserDetailAsync(string userId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SetUserActiveAsync(string userId, bool isActive, CancellationToken cancellationToken = default);
}
