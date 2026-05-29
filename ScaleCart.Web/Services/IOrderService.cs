using ScaleCart.Models.DTOs.Orders;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public interface IOrderService
{
    Task<OrderSummaryDto?> PlaceOrderAsync(string userId, PlaceOrderDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryDto>> GetOrderHistoryAsync(string userId, CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetOrderDetailAsync(int orderId, string? userId = null, int? vendorId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryDto>> GetVendorOrdersAsync(int vendorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateOrderStatusAsync(int orderId, int vendorId, OrderStatus status, CancellationToken cancellationToken = default);
    Task<bool> UpdateOrderStatusForAdminAsync(int orderId, OrderStatus status, CancellationToken cancellationToken = default);
}
