using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class VendorsController : Controller
{
    private readonly IAdminService _adminService;

    public VendorsController(IAdminService adminService) => _adminService = adminService;

    public async Task<IActionResult> Index(VendorStatus? status, CancellationToken cancellationToken)
    {
        ViewBag.Status = status;
        var vendors = await _adminService.GetVendorsAsync(status, cancellationToken);
        return View(vendors);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vendor = await _adminService.GetVendorDetailAsync(id, cancellationToken);
        return vendor is null ? NotFound() : View(vendor);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        await _adminService.UpdateVendorStatusAsync(id, VendorStatus.Approved, cancellationToken);
        TempData["Success"] = "Vendor approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, CancellationToken cancellationToken)
    {
        await _adminService.UpdateVendorStatusAsync(id, VendorStatus.Rejected, cancellationToken);
        TempData["Success"] = "Vendor rejected.";
        return RedirectToAction(nameof(Index));
    }
}
