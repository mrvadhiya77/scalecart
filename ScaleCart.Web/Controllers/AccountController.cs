using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;
using ScaleCart.Web.ViewModels.Account;

namespace ScaleCart.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _context;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (await _userManager.IsInRoleAsync(user, UserRole.Admin))
        {
            ModelState.AddModelError(string.Empty, "Administrators must sign in at the admin login page.");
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

        return Redirect(await GetRedirectUrlAsync(user));
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Role != UserRole.Customer && model.Role != UserRole.Vendor)
        {
            ModelState.AddModelError(nameof(model.Role), "Invalid role selected.");
            return View(model);
        }

        if (model.Role == UserRole.Vendor && string.IsNullOrWhiteSpace(model.StoreName))
        {
            ModelState.AddModelError(nameof(model.StoreName), "Store name is required for vendors.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        if (model.Role == UserRole.Vendor)
        {
            _context.Vendors.Add(new Vendor
            {
                UserId = user.Id,
                StoreName = model.StoreName!,
                Status = VendorStatus.Pending
            });
            await _context.SaveChangesAsync();
            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["Info"] = "Vendor account created. Your store is pending admin approval.";
            return RedirectToAction("Index", "Shop");
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Shop");
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() => View();

    private async Task<string> GetRedirectUrlAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains(UserRole.Admin))
            return Url.Action("Index", "Dashboard", new { area = "Admin" })!;
        if (roles.Contains(UserRole.Vendor))
        {
            var vendor = await _context.Vendors.AsNoTracking().FirstOrDefaultAsync(v => v.UserId == user.Id);
            if (vendor?.Status == VendorStatus.Approved)
                return Url.Action("Index", "Dashboard", new { area = "Vendor" })!;
            TempData["Info"] = "Your vendor account is pending approval.";
        }
        return Url.Action("Index", "Shop")!;
    }
}
