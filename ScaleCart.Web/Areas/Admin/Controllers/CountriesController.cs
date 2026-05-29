using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Countries;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class CountriesController : Controller
{
    private readonly ICountryService _countryService;
    private readonly ICurrencyService _currencyService;

    public CountriesController(ICountryService countryService, ICurrencyService currencyService)
    {
        _countryService = countryService;
        _currencyService = currencyService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _countryService.GetAllAsync(activeOnly: false, cancellationToken));

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await LoadCurrenciesAsync(cancellationToken);
        return View(new CountryDto { IsActive = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CountryDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Code) || model.Code.Length != 2)
            ModelState.AddModelError(nameof(model.Code), "Country code must be a 2-letter ISO code (e.g., IN).");
        if (string.IsNullOrWhiteSpace(model.CurrencyCode))
            ModelState.AddModelError(nameof(model.CurrencyCode), "Select a currency.");

        if (!ModelState.IsValid)
        {
            await LoadCurrenciesAsync(cancellationToken);
            return View(model);
        }

        await _countryService.CreateAsync(model, cancellationToken);
        TempData["Success"] = $"Country {model.Code} added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string code, CancellationToken cancellationToken)
    {
        var entity = await _countryService.GetByCodeAsync(code, cancellationToken);
        if (entity is null) return NotFound();

        await LoadCurrenciesAsync(cancellationToken);
        return View(new CountryDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            CurrencyCode = entity.CurrencyCode,
            CurrencyName = entity.Currency.Name,
            CurrencySymbol = entity.Currency.Symbol,
            IsActive = entity.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CountryDto model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadCurrenciesAsync(cancellationToken);
            return View(model);
        }

        if (!await _countryService.UpdateAsync(model, cancellationToken)) return NotFound();

        TempData["Success"] = "Country updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code, CancellationToken cancellationToken)
    {
        if (await _countryService.DeleteAsync(code, cancellationToken))
            TempData["Success"] = "Country deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCurrenciesAsync(CancellationToken cancellationToken) =>
        ViewBag.Currencies = await _currencyService.GetAllAsync(activeOnly: true, cancellationToken);
}
