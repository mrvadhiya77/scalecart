using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers;

public class ShopController : Controller
{
    private readonly IProductService _productService;
    private readonly ApplicationDbContext _context;

    public ShopController(IProductService productService, ApplicationDbContext context)
    {
        _productService = productService;
        _context = context;
    }

    private IActionResult? RedirectAdminToDashboard()
    {
        if (User.IsInRole(UserRole.Admin))
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        return null;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, CancellationToken cancellationToken)
    {
        if (RedirectAdminToDashboard() is { } adminRedirect)
            return adminRedirect;

        ViewBag.Categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        var products = await _productService.GetProductsAsync(search, categoryId, cancellationToken);
        return View(products);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        if (RedirectAdminToDashboard() is { } adminRedirect)
            return adminRedirect;

        var product = await _productService.GetForShopByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : View(product);
    }

    [Authorize(Roles = UserRole.Customer)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id, int productUnitId, int quantity = 1, [FromServices] ICartService cartService = null!)
    {
        if (productUnitId <= 0)
        {
            TempData["Error"] = "Select a unit to add to cart.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var item = await cartService.AddAsync(userId, productUnitId, quantity);
        if (item is null)
        {
            TempData["Error"] = "Could not add to cart. The selected unit may be out of stock.";
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["Success"] = "Added to cart!";
        return RedirectToAction("Index", "Cart");
    }
}
