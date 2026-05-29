using Microsoft.AspNetCore.Mvc;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Controllers;

public class CurrencyController : Controller
{
    private readonly ICurrencyContext _currencyContext;

    public CurrencyController(ICurrencyContext currencyContext) => _currencyContext = currencyContext;

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Set(string code, string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(code))
        {
            _currencyContext.SetCurrent(code);
            TempData["Success"] = $"Showing prices in {code.ToUpperInvariant()}.";
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Shop");
    }
}
