using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Areas.Vendor.Controllers;

[Area("Vendor")]
[Authorize(Roles = UserRole.Vendor)]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IVendorService _vendorService;

    public OrdersController(IOrderService orderService, IVendorService vendorService)
    {
        _orderService = orderService;
        _vendorService = vendorService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null)
            return RedirectToAction("Index", "Dashboard", new { area = "Vendor" });

        var orders = await _orderService.GetVendorOrdersAsync(vendor.Id, cancellationToken);
        return View(orders);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null) return NotFound();

        var order = await _orderService.GetOrderDetailAsync(id, vendorId: vendor.Id, cancellationToken: cancellationToken);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status, CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null) return NotFound();

        await _orderService.UpdateOrderStatusAsync(id, vendor.Id, status, cancellationToken);
        TempData["Success"] = "Order status updated.";
        return RedirectToAction(nameof(Details), new { area = "Vendor", id });
    }
}
