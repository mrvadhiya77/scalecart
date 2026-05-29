using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Units;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class UnitsController : Controller
{
    private readonly IUnitService _unitService;

    public UnitsController(IUnitService unitService) => _unitService = unitService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _unitService.GetAllAsync(activeOnly: false, cancellationToken));

    public IActionResult Create() => View(new UnitDto { IsActive = true });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UnitDto model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            ModelState.AddModelError(nameof(model.Name), "Name is required.");
        if (string.IsNullOrWhiteSpace(model.Symbol))
            ModelState.AddModelError(nameof(model.Symbol), "Symbol is required (e.g., kg, g, pc).");

        if (!ModelState.IsValid) return View(model);

        await _unitService.CreateAsync(model, cancellationToken);
        TempData["Success"] = $"Unit \"{model.Name}\" added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var entity = await _unitService.GetByIdAsync(id, cancellationToken);
        if (entity is null) return NotFound();
        return View(new UnitDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Symbol = entity.Symbol,
            Description = entity.Description,
            IsActive = entity.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UnitDto model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        if (!await _unitService.UpdateAsync(model, cancellationToken)) return NotFound();
        TempData["Success"] = "Unit updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _unitService.DeleteAsync(id, cancellationToken);
        TempData["Success"] = "Unit removed.";
        return RedirectToAction(nameof(Index));
    }
}
