using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Admin;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _userManager.GetUsersInRoleAsync(UserRole.Customer);
        var totalVendors = await _context.Vendors.CountAsync(v => v.Status == VendorStatus.Approved, cancellationToken);
        var totalOrders = await _context.Orders.CountAsync(cancellationToken);
        var totalSales = await _context.Payments
            .Where(p => p.Status == PaymentStatus.Completed)
            .SumAsync(p => p.Amount, cancellationToken);
        var pendingApprovals = await _context.Vendors.CountAsync(v => v.Status == VendorStatus.Pending, cancellationToken);

        return new AdminDashboardDto
        {
            TotalCustomers = customers.Count,
            TotalVendors = totalVendors,
            TotalOrders = totalOrders,
            TotalSales = totalSales,
            PendingVendorApprovals = pendingApprovals
        };
    }

    public async Task<IReadOnlyList<VendorListDto>> GetVendorsAsync(VendorStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Vendors.AsNoTracking().Include(v => v.User).AsQueryable();
        if (status.HasValue)
            query = query.Where(v => v.Status == status.Value);

        return await query
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VendorListDto
            {
                Id = v.Id,
                StoreName = v.StoreName,
                OwnerEmail = v.User.Email ?? "",
                OwnerName = v.User.FirstName + " " + v.User.LastName,
                Status = v.Status,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserListDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).ToListAsync(cancellationToken);
        var result = new List<UserListDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserListDto
            {
                Id = user.Id,
                Email = user.Email ?? "",
                FullName = $"{user.FirstName} {user.LastName}",
                Role = roles.FirstOrDefault() ?? "—",
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        return result;
    }

    public async Task<VendorDetailDto?> GetVendorDetailAsync(int vendorId, CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors
            .AsNoTracking()
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == vendorId, cancellationToken);

        if (vendor is null)
            return null;

        var productCount = await _context.Products.CountAsync(p => p.VendorId == vendorId, cancellationToken);

        return new VendorDetailDto
        {
            Id = vendor.Id,
            StoreName = vendor.StoreName,
            Description = vendor.Description,
            Status = vendor.Status,
            OwnerEmail = vendor.User.Email ?? "",
            OwnerName = $"{vendor.User.FirstName} {vendor.User.LastName}",
            CreatedAt = vendor.CreatedAt,
            ApprovedAt = vendor.ApprovedAt,
            ProductCount = productCount
        };
    }

    public async Task<UserDetailDto?> GetUserDetailAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserDetailDto
        {
            Id = user.Id,
            Email = user.Email ?? "",
            FullName = $"{user.FirstName} {user.LastName}",
            Role = roles.FirstOrDefault() ?? "—",
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<(bool Success, string? Error)> SetUserActiveAsync(string userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return (false, "User not found.");

        user.IsActive = isActive;
        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
            return (true, null);

        return (false, string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    public async Task<bool> UpdateVendorStatusAsync(int vendorId, VendorStatus status, CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors.FindAsync([vendorId], cancellationToken);
        if (vendor is null) return false;

        vendor.Status = status;
        vendor.UpdatedAt = DateTime.UtcNow;
        if (status == VendorStatus.Approved)
            vendor.ApprovedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
