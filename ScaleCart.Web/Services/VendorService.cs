using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Vendors;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public class VendorService : IVendorService
{
    private readonly ApplicationDbContext _context;

    public VendorService(ApplicationDbContext context) => _context = context;

    public async Task<Vendor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.Vendors.AsNoTracking().FirstOrDefaultAsync(v => v.UserId == userId, cancellationToken);

    public async Task<VendorDashboardDto?> GetDashboardAsync(string userId, CancellationToken cancellationToken = default)
    {
        var vendor = await _context.Vendors
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.UserId == userId && v.Status == VendorStatus.Approved, cancellationToken);

        if (vendor is null)
            return null;

        var totalProducts = await _context.Products.CountAsync(p => p.VendorId == vendor.Id, cancellationToken);

        var orderItems = _context.OrderItems.Where(oi => oi.VendorId == vendor.Id);

        var totalOrders = await orderItems.Select(oi => oi.OrderId).Distinct().CountAsync(cancellationToken);
        var totalRevenue = await orderItems.SumAsync(oi => oi.LineTotal, cancellationToken);

        var recentSales = await orderItems
            .Include(oi => oi.Order)
            .OrderByDescending(oi => oi.CreatedAt)
            .Take(10)
            .Select(oi => new RecentSaleDto
            {
                OrderNumber = oi.Order.OrderNumber,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                Amount = oi.LineTotal,
                SoldAt = oi.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new VendorDashboardDto
        {
            TotalProducts = totalProducts,
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            RecentSales = recentSales
        };
    }
}
