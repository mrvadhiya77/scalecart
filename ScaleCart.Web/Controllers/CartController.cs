using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers;

[Authorize(Roles = UserRole.Customer)]
public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService) => _cartService = cartService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await _cartService.GetCartAsync(UserId, cancellationToken);
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productUnitId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        var item = await _cartService.AddAsync(UserId, productUnitId, quantity, cancellationToken);
        if (item is null)
            TempData["Error"] = "Unable to add to cart. The unit may be out of stock.";
        else
            TempData["Success"] = "Product added to cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity, CancellationToken cancellationToken = default)
    {
        if (!await _cartService.UpdateQuantityAsync(UserId, cartItemId, quantity, cancellationToken))
            TempData["Error"] = "Could not update quantity.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId, CancellationToken cancellationToken = default)
    {
        await _cartService.RemoveAsync(UserId, cartItemId, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
