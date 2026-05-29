using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Orders;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers.Api;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = UserRole.Customer)]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    public async Task<IActionResult> Place([FromBody] PlaceOrderDto dto, CancellationToken cancellationToken)
    {
        var order = await _orderService.PlaceOrderAsync(UserId, dto, cancellationToken);
        return order is null ? BadRequest(new { message = "Unable to place order." }) : Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> History(CancellationToken cancellationToken) =>
        Ok(await _orderService.GetOrderHistoryAsync(UserId, cancellationToken));
}
