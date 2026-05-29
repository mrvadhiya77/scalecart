using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using ScaleCart.Web.ViewModels.Admin;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class UsersController : Controller
{
    private readonly IAdminService _adminService;

    public UsersController(IAdminService adminService) => _adminService = adminService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await _adminService.GetUsersAsync(cancellationToken);
        return View(users);
    }

    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var user = await _adminService.GetUserDetailAsync(id, cancellationToken);
        return user is null ? NotFound() : View(user);
    }

    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var user = await _adminService.GetUserDetailAsync(id, cancellationToken);
        if (user is null) return NotFound();

        return View(new UserEditViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (success, error) = await _adminService.SetUserActiveAsync(model.Id, model.IsActive, cancellationToken);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Could not update user.");
            var user = await _adminService.GetUserDetailAsync(model.Id, cancellationToken);
            if (user is not null)
            {
                model.FullName = user.FullName;
                model.Email = user.Email;
                model.Role = user.Role;
                model.CreatedAt = user.CreatedAt;
            }
            return View(model);
        }

        TempData["Success"] = "User updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }
}
