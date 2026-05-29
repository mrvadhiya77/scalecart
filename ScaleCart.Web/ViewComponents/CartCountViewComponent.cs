using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ScaleCart.Web.ViewComponents;

public class CartCountViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartCountViewComponent(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!HttpContext.User.Identity?.IsAuthenticated ?? true)
            return Content(string.Empty);

        if (!HttpContext.User.IsInRole(UserRole.Customer))
            return Content(string.Empty);

        var user = await _userManager.GetUserAsync(HttpContext.User);
        if (user is null)
            return Content(string.Empty);

        var count = await _context.CartItems.CountAsync(c => c.UserId == user.Id);
        return count > 0 ? View(count) : Content(string.Empty);
    }
}
