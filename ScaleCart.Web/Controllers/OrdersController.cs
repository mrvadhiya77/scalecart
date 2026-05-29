using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers;

[Authorize(Roles = UserRole.Customer)]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrderHistoryAsync(UserId, cancellationToken);
        return View(orders);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderDetailAsync(id, UserId, cancellationToken: cancellationToken);
        return order is null ? NotFound() : View(order);
    }
}
