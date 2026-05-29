using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Orders;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using ScaleCart.Web.ViewModels.Checkout;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers;

[Authorize(Roles = UserRole.Customer)]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IAddressService _addressService;
    private readonly IOrderService _orderService;

    public CheckoutController(ICartService cartService, IAddressService addressService, IOrderService orderService)
    {
        _cartService = cartService;
        _addressService = addressService;
        _orderService = orderService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var cart = await _cartService.GetCartAsync(UserId, cancellationToken);
        if (cart.Count == 0)
        {
            TempData["Info"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await _addressService.GetUserAddressesAsync(UserId, cancellationToken);
        return View(new CheckoutViewModel
        {
            CartItems = cart,
            Addresses = addresses,
            AddressId = addresses.FirstOrDefault(a => a.IsDefault)?.Id ?? addresses.FirstOrDefault()?.Id
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        if (!model.AddressId.HasValue)
        {
            TempData["Error"] = "Please select a shipping address.";
            return RedirectToAction(nameof(Index));
        }

        var order = await _orderService.PlaceOrderAsync(UserId, new PlaceOrderDto
        {
            AddressId = model.AddressId.Value,
            PaymentMethod = model.PaymentMethod,
            Notes = model.Notes
        }, cancellationToken);

        if (order is null)
        {
            TempData["Error"] = "Could not place order. Check stock and address.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"Order {order.OrderNumber} placed successfully!";
        return RedirectToAction("Details", "Orders", new { id = order.Id });
    }
}
