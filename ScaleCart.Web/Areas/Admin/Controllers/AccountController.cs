using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;
using ScaleCart.Web.ViewModels.Account;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.IsInRole(UserRole.Admin))
            return RedirectToAction("Index", "Dashboard");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        ApplicationUser? user;
        try
        {
            user = await _userManager.FindByEmailAsync(model.Email);
        }
        catch (Exception ex) when (IsDatabaseUnavailable(ex))
        {
            ModelState.AddModelError(string.Empty,
                "Cannot reach the database. For local work, run with the Development profile and ensure MySQL is running. On the hosted site, run scripts/setup-hosted-database.sql in phpMyAdmin, then restart the app.");
            return View(model);
        }

        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (!await _userManager.IsInRoleAsync(user, UserRole.Admin))
        {
            ModelState.AddModelError(string.Empty, "This login is for administrators only. Use the store login for customers and vendors.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    private static bool IsDatabaseUnavailable(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is MySqlException)
                return true;
        }

        return ex is InvalidOperationException invalid
            && (invalid.Message.Contains("transient failure", StringComparison.OrdinalIgnoreCase)
                || invalid.Message.Contains("Connect Timeout", StringComparison.OrdinalIgnoreCase));
    }
}
