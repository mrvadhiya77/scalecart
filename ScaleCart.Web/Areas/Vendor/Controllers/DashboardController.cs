using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using System.Security.Claims;

namespace ScaleCart.Web.Areas.Vendor.Controllers;

[Area("Vendor")]
[Authorize(Roles = UserRole.Vendor)]
public class DashboardController : Controller
{
    private readonly IVendorService _vendorService;

    public DashboardController(IVendorService vendorService) => _vendorService = vendorService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var dashboard = await _vendorService.GetDashboardAsync(userId, cancellationToken);
        if (dashboard is null)
        {
            TempData["Info"] = "Your vendor account is not approved yet.";
            return RedirectToAction("Index", "Shop", new { area = "" });
        }
        return View(dashboard);
    }
}
