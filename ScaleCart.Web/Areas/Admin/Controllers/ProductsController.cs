using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Products;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Infrastructure;
using ScaleCart.Web.Services;
using ScaleCart.Web.ViewModels.Products;

namespace ScaleCart.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = UserRole.Admin)]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IUnitService _unitService;
    private readonly IWebHostEnvironment _env;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IUnitService unitService,
        IWebHostEnvironment env)
    {
        _productService = productService;
        _categoryService = categoryService;
        _unitService = unitService;
        _env = env;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllForAdminAsync(cancellationToken);
        return View(products);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var dto = await _productService.GetByIdAsync(id, cancellationToken);
        if (dto is null) return NotFound();
        return View(dto);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetEntityAsync(id, cancellationToken);
        if (product is null) return NotFound();

        await LoadFormDataAsync(cancellationToken);

        return View(new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryId,
            IsActive = product.IsActive,
            CurrentImageUrl = product.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl,
            Units = product.ProductUnits
                .OrderByDescending(u => u.IsDefault)
                .ThenBy(u => u.Price)
                .Select(u => new ProductUnitRowViewModel
                {
                    Id = u.Id,
                    UnitId = u.UnitId,
                    Price = u.Price,
                    Stock = u.Stock,
                    IsDefault = u.IsDefault,
                    IsActive = u.IsActive
                })
                .ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        model.Units = (model.Units ?? new List<ProductUnitRowViewModel>())
            .Where(u => u.UnitId > 0)
            .ToList();

        if (model.Units.Count > 0 && !model.Units.Any(u => u.IsDefault))
            model.Units[0].IsDefault = true;

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(cancellationToken);
            return View(model);
        }

        var imageUrl = await FileUploadHelper.SaveProductImageAsync(model.ImageFile, _env);
        var updated = await _productService.UpdateAsync(model.Id, new UpdateProductDto
        {
            Name = model.Name,
            Description = model.Description,
            CategoryId = model.CategoryId,
            IsActive = model.IsActive,
            Units = model.Units.Select(u => new ProductUnitInputDto
            {
                Id = u.Id,
                UnitId = u.UnitId,
                Price = u.Price,
                Stock = u.Stock,
                IsDefault = u.IsDefault,
                IsActive = u.IsActive
            }).ToList()
        }, imageUrl, cancellationToken);

        if (updated is null) return NotFound();

        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, cancellationToken);
        TempData["Success"] = "Product deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFormDataAsync(CancellationToken cancellationToken)
    {
        ViewBag.Categories = await _categoryService.GetAllAsync(cancellationToken);
        ViewBag.Units = await _unitService.GetAllAsync(activeOnly: true, cancellationToken);
    }
}
