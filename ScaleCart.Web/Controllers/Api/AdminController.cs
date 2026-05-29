using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Controllers.Api;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = UserRole.Admin)]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService) => _adminService = adminService;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(await _adminService.GetDashboardAsync(cancellationToken));

    [HttpPut("vendors/{vendorId:int}/status")]
    public async Task<IActionResult> UpdateVendorStatus(int vendorId, [FromQuery] VendorStatus status, CancellationToken cancellationToken) =>
        await _adminService.UpdateVendorStatusAsync(vendorId, status, cancellationToken)
            ? NoContent()
            : NotFound();
}
