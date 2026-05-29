using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers.Api;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = UserRole.Customer)]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService) => _cartService = cartService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await _cartService.GetCartAsync(UserId, cancellationToken));

    [HttpPost("{productUnitId:int}")]
    public async Task<IActionResult> Add(int productUnitId, [FromQuery] int quantity = 1, CancellationToken cancellationToken = default)
    {
        var item = await _cartService.AddAsync(UserId, productUnitId, quantity, cancellationToken);
        return item is null ? BadRequest(new { message = "Unable to add product to cart." }) : Ok(item);
    }

    [HttpPut("{cartItemId:int}")]
    public async Task<IActionResult> Update(int cartItemId, [FromQuery] int quantity, CancellationToken cancellationToken)
    {
        var success = await _cartService.UpdateQuantityAsync(UserId, cartItemId, quantity, cancellationToken);
        return success ? NoContent() : BadRequest();
    }

    [HttpDelete("{cartItemId:int}")]
    public async Task<IActionResult> Remove(int cartItemId, CancellationToken cancellationToken) =>
        await _cartService.RemoveAsync(UserId, cartItemId, cancellationToken) ? NoContent() : NotFound();
}
