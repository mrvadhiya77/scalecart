using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;
using ScaleCart.Web.Services;
using ScaleCart.Web.ViewModels.Addresses;
using System.Security.Claims;

namespace ScaleCart.Web.Controllers;

[Authorize(Roles = UserRole.Customer)]
public class AddressesController : Controller
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService) => _addressService = addressService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var addresses = await _addressService.GetUserAddressesAsync(UserId, cancellationToken);
        return View(addresses);
    }

    public IActionResult Create() => View(new AddressViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddressViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        await _addressService.CreateAsync(new Address
        {
            UserId = UserId,
            FullName = model.FullName,
            Phone = model.Phone,
            Street = model.Street,
            City = model.City,
            State = model.State,
            PostalCode = model.PostalCode,
            Country = model.Country,
            IsDefault = model.IsDefault
        }, cancellationToken);

        TempData["Success"] = "Address saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var address = await _addressService.GetByIdAsync(id, UserId, cancellationToken);
        if (address is null) return NotFound();

        return View(new AddressViewModel
        {
            Id = address.Id,
            FullName = address.FullName,
            Phone = address.Phone,
            Street = address.Street,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Country = address.Country,
            IsDefault = address.IsDefault
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AddressViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var ok = await _addressService.UpdateAsync(new Address
        {
            Id = model.Id,
            UserId = UserId,
            FullName = model.FullName,
            Phone = model.Phone,
            Street = model.Street,
            City = model.City,
            State = model.State,
            PostalCode = model.PostalCode,
            Country = model.Country,
            IsDefault = model.IsDefault
        }, cancellationToken);

        if (!ok) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _addressService.DeleteAsync(id, UserId, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
