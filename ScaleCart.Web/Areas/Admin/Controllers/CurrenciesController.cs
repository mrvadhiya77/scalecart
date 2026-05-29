using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Currencies;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class CurrenciesController : Controller
{
    private readonly ICurrencyService _currencyService;

    public CurrenciesController(ICurrencyService currencyService) => _currencyService = currencyService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var currencies = await _currencyService.GetAllAsync(activeOnly: false, cancellationToken);
        return View(currencies);
    }

    public IActionResult Create() => View(new CurrencyDto { IsActive = true, ExchangeRateToBase = 1m });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CurrencyDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Code) || model.Code.Length != 3)
            ModelState.AddModelError(nameof(model.Code), "Currency code must be a 3-letter ISO code (e.g., USD).");
        if (model.ExchangeRateToBase <= 0)
            ModelState.AddModelError(nameof(model.ExchangeRateToBase), "Exchange rate must be greater than zero.");
        if (!ModelState.IsValid) return View(model);

        await _currencyService.CreateAsync(model, cancellationToken);
        TempData["Success"] = $"Currency {model.Code} added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string code, CancellationToken cancellationToken)
    {
        var dto = await _currencyService.GetByCodeAsync(code, cancellationToken);
        return dto is null ? NotFound() : View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CurrencyDto model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        if (!await _currencyService.UpdateAsync(model, cancellationToken)) return NotFound();
        TempData["Success"] = "Currency updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetBase(string code, CancellationToken cancellationToken)
    {
        if (await _currencyService.SetBaseAsync(code, cancellationToken))
            TempData["Success"] = $"{code} is now the base currency. Existing rates were re-anchored.";
        else
            TempData["Error"] = "Could not set base currency.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code, CancellationToken cancellationToken)
    {
        if (await _currencyService.DeleteAsync(code, cancellationToken))
            TempData["Success"] = "Currency removed.";
        else
            TempData["Error"] = "Cannot delete the base currency.";
        return RedirectToAction(nameof(Index));
    }
}
