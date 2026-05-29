using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.DTOs.Products;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Infrastructure;
using ScaleCart.Web.Services;
using ScaleCart.Web.ViewModels.Products;
using System.Security.Claims;

namespace ScaleCart.Web.Areas.Vendor.Controllers;

[Area("Vendor")]
[Authorize(Roles = UserRole.Vendor)]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IUnitService _unitService;
    private readonly IVendorService _vendorService;
    private readonly IWebHostEnvironment _env;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IUnitService unitService,
        IVendorService vendorService,
        IWebHostEnvironment env)
    {
        _productService = productService;
        _categoryService = categoryService;
        _unitService = unitService;
        _vendorService = vendorService;
        _env = env;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null)
        {
            TempData["Info"] = "Complete vendor registration before managing products.";
            return RedirectToAction("Index", "Dashboard", new { area = "Vendor" });
        }

        ViewBag.VendorApproved = vendor.Status == VendorStatus.Approved;
        var products = await _productService.GetVendorProductsAsync(vendor.Id, cancellationToken);
        return View(products);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var vendor = await RequireApprovedVendorAsync(cancellationToken);
        if (vendor is null)
            return RedirectToAction(nameof(Index));

        await LoadFormDataAsync(cancellationToken);
        return View(new ProductFormViewModel
        {
            Units = new List<ProductUnitRowViewModel> { new() { IsDefault = true, IsActive = true } }
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        var vendor = await RequireApprovedVendorAsync(cancellationToken);
        if (vendor is null)
            return RedirectToAction(nameof(Index));

        NormalizeUnits(model);

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(cancellationToken);
            return View(model);
        }

        var imageUrl = await FileUploadHelper.SaveProductImageAsync(model.ImageFile, _env);
        await _productService.CreateAsync(new CreateProductDto
        {
            Name = model.Name,
            Description = model.Description,
            CategoryId = model.CategoryId,
            VendorId = vendor.Id,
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

        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null || vendor.Status != VendorStatus.Approved)
        {
            TempData["Error"] = "Your store must be approved before editing products.";
            return RedirectToAction(nameof(Index));
        }

        var product = await _productService.GetEntityAsync(id, cancellationToken);
        if (product is null || product.VendorId != vendor.Id)
            return NotFound();

        await LoadFormDataAsync(cancellationToken);
        return View(BuildFormFromProduct(product));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null || vendor.Status != VendorStatus.Approved)
        {
            TempData["Error"] = "Your store must be approved before editing products.";
            return RedirectToAction(nameof(Index));
        }

        var product = await _productService.GetEntityAsync(model.Id, cancellationToken);
        if (product is null || product.VendorId != vendor.Id)
            return NotFound();

        NormalizeUnits(model);

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(cancellationToken);
            return View(model);
        }

        var imageUrl = await FileUploadHelper.SaveProductImageAsync(model.ImageFile, _env);
        await _productService.UpdateAsync(model.Id, new UpdateProductDto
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

        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null || vendor.Status != VendorStatus.Approved)
        {
            TempData["Error"] = "Your store must be approved before deleting products.";
            return RedirectToAction(nameof(Index));
        }

        var product = await _productService.GetEntityAsync(id, cancellationToken);
        if (product is null || product.VendorId != vendor.Id)
            return NotFound();

        await _productService.DeleteAsync(id, cancellationToken);
        TempData["Success"] = "Product removed.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<global::ScaleCart.Models.Entities.Vendor?> RequireApprovedVendorAsync(CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByUserIdAsync(UserId, cancellationToken);
        if (vendor is null)
        {
            TempData["Info"] = "Complete vendor registration before managing products.";
            return null;
        }

        if (vendor.Status != VendorStatus.Approved)
        {
            TempData["Error"] = "Your store must be approved by an admin before you can add products.";
            return null;
        }

        return vendor;
    }

    private async Task LoadFormDataAsync(CancellationToken cancellationToken)
    {
        ViewBag.Categories = await _categoryService.GetAllAsync(cancellationToken);
        ViewBag.Units = await _unitService.GetAllAsync(activeOnly: true, cancellationToken);
    }

    private static ProductFormViewModel BuildFormFromProduct(global::ScaleCart.Models.Entities.Product product) => new()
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
    };

    private static void NormalizeUnits(ProductFormViewModel model)
    {
        model.Units = (model.Units ?? new List<ProductUnitRowViewModel>())
            .Where(u => u.UnitId > 0)
            .ToList();

        if (model.Units.Count == 0)
            return;

        if (!model.Units.Any(u => u.IsDefault))
            model.Units[0].IsDefault = true;

        if (!model.Units.Any(u => u.IsActive))
            model.Units[0].IsActive = true;

        if (model.Units.Count(u => u.IsDefault) > 1)
        {
            var first = true;
            foreach (var u in model.Units.Where(u => u.IsDefault))
            {
                if (first) { first = false; continue; }
                u.IsDefault = false;
            }
        }
    }
}
