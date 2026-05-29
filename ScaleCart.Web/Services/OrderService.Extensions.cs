using Microsoft.EntityFrameworkCore;
using ScaleCart.Models.DTOs.Orders;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public partial class OrderService
{
    public async Task<OrderDetailDto?> GetOrderDetailAsync(
        int orderId,
        string? userId = null,
        int? vendorId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Address)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Vendor)
            .Include(o => o.Payment)
            .Where(o => o.Id == orderId);

        if (!string.IsNullOrEmpty(userId))
            query = query.Where(o => o.UserId == userId);

        if (vendorId.HasValue)
            query = query.Where(o => o.OrderItems.Any(oi => oi.VendorId == vendorId.Value));

        var order = await query.FirstOrDefaultAsync(cancellationToken);
        if (order is null) return null;

        var items = order.OrderItems.AsEnumerable();
        if (vendorId.HasValue)
            items = items.Where(oi => oi.VendorId == vendorId.Value);

        return new OrderDetailDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            SubTotal = order.SubTotal,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            CustomerName = $"{order.User.FirstName} {order.User.LastName}",
            ShippingAddress = $"{order.Address.Street}, {order.Address.City}, {order.Address.State} {order.Address.PostalCode}",
            PaymentMethod = order.Payment?.Method ?? PaymentMethod.CashOnDelivery,
            PaymentStatus = order.Payment?.Status ?? PaymentStatus.Pending,
            CurrencyCode = order.CurrencyCode,
            CurrencySymbol = order.CurrencySymbol,
            ExchangeRateToBase = order.ExchangeRateToBase,
            Items = items.Select(oi => new OrderLineDto
            {
                ProductName = oi.ProductName,
                VendorName = oi.Vendor.StoreName,
                UnitName = oi.UnitName,
                UnitSymbol = oi.UnitSymbol,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                LineTotal = oi.LineTotal
            }).ToList()
        };
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> GetVendorOrdersAsync(int vendorId, CancellationToken cancellationToken = default) =>
        await _context.Orders
            .AsNoTracking()
            .Where(o => o.OrderItems.Any(oi => oi.VendorId == vendorId))
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                TotalAmount = o.OrderItems.Where(oi => oi.VendorId == vendorId).Sum(oi => oi.LineTotal),
                CurrencyCode = o.CurrencyCode,
                CurrencySymbol = o.CurrencySymbol,
                CreatedAt = o.CreatedAt,
                ItemCount = o.OrderItems.Count(oi => oi.VendorId == vendorId)
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrderSummaryDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default) =>
        await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CurrencyCode = o.CurrencyCode,
                CurrencySymbol = o.CurrencySymbol,
                CreatedAt = o.CreatedAt,
                ItemCount = o.OrderItems.Count
            })
            .ToListAsync(cancellationToken);

    public async Task<bool> UpdateOrderStatusAsync(int orderId, int vendorId, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var hasItems = await _context.OrderItems.AnyAsync(oi => oi.OrderId == orderId && oi.VendorId == vendorId, cancellationToken);
        if (!hasItems) return false;

        var order = await _context.Orders.FindAsync([orderId], cancellationToken);
        if (order is null) return false;

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UpdateOrderStatusForAdminAsync(int orderId, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders.FindAsync([orderId], cancellationToken);
        if (order is null) return false;

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
