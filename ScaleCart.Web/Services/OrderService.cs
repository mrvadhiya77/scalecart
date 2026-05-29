using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Orders;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public partial class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyService _currencyService;
    private readonly ICurrencyContext _currencyContext;

    public OrderService(
        ApplicationDbContext context,
        ICurrencyService currencyService,
        ICurrencyContext currencyContext)
    {
        _context = context;
        _currencyService = currencyService;
        _currencyContext = currencyContext;
    }

    public async Task<OrderSummaryDto?> PlaceOrderAsync(string userId, PlaceOrderDto dto, CancellationToken cancellationToken = default)
    {
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Include(c => c.ProductUnit).ThenInclude(pu => pu.Unit)
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        if (cartItems.Count == 0)
            return null;

        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == dto.AddressId && a.UserId == userId, cancellationToken);

        if (address is null)
            return null;

        foreach (var item in cartItems)
        {
            if (item.ProductUnit is null || !item.ProductUnit.IsActive || item.ProductUnit.Stock < item.Quantity)
                return null;
        }

        await _currencyContext.EnsureLoadedAsync(cancellationToken);
        var baseCurrency = await _currencyService.GetBaseAsync(cancellationToken);

        var subTotal = cartItems.Sum(c => c.ProductUnit.Price * c.Quantity);
        var order = new Order
        {
            OrderNumber = $"SC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            UserId = userId,
            AddressId = dto.AddressId,
            Status = OrderStatus.Pending,
            SubTotal = subTotal,
            TotalAmount = subTotal,
            Notes = dto.Notes,
            CurrencyCode = baseCurrency?.Code ?? _currencyContext.CurrentCode,
            CurrencySymbol = baseCurrency?.Symbol ?? _currencyContext.CurrentSymbol,
            ExchangeRateToBase = 1m
        };

        foreach (var item in cartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                VendorId = item.Product.VendorId,
                ProductUnitId = item.ProductUnitId,
                UnitId = item.ProductUnit.UnitId,
                ProductName = item.Product.Name,
                UnitName = item.ProductUnit.Unit.Name,
                UnitSymbol = item.ProductUnit.Unit.Symbol,
                Quantity = item.Quantity,
                UnitPrice = item.ProductUnit.Price,
                LineTotal = item.ProductUnit.Price * item.Quantity
            });

            item.ProductUnit.Stock -= item.Quantity;
            item.ProductUnit.UpdatedAt = DateTime.UtcNow;
        }

        order.Payment = new Payment
        {
            Method = dto.PaymentMethod,
            Amount = order.TotalAmount,
            Status = dto.PaymentMethod == PaymentMethod.TestPayment
                ? PaymentStatus.Completed
                : PaymentStatus.Pending,
            TransactionReference = dto.PaymentMethod == PaymentMethod.TestPayment
                ? $"TEST-{Guid.NewGuid():N}"
                : null,
            PaidAt = dto.PaymentMethod == PaymentMethod.TestPayment ? DateTime.UtcNow : null
        };

        if (order.Payment.Status == PaymentStatus.Completed)
            order.Status = OrderStatus.Confirmed;

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync(cancellationToken);

        return new OrderSummaryDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            CurrencyCode = order.CurrencyCode,
            CurrencySymbol = order.CurrencySymbol,
            CreatedAt = order.CreatedAt,
            ItemCount = order.OrderItems.Count
        };
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> GetOrderHistoryAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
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
}
