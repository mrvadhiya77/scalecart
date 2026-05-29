using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public class AddressService : IAddressService
{
    private readonly ApplicationDbContext _context;

    public AddressService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<Address>> GetUserAddressesAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Address?> GetByIdAsync(int id, string userId, CancellationToken cancellationToken = default) =>
        await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, cancellationToken);

    public async Task<Address> CreateAsync(Address address, CancellationToken cancellationToken = default)
    {
        if (address.IsDefault)
            await ClearDefaultAsync(address.UserId, cancellationToken);

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync(cancellationToken);
        return address;
    }

    public async Task<bool> UpdateAsync(Address address, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Addresses.FindAsync([address.Id], cancellationToken);
        if (existing is null || existing.UserId != address.UserId)
            return false;

        if (address.IsDefault)
            await ClearDefaultAsync(address.UserId, cancellationToken);

        existing.FullName = address.FullName;
        existing.Phone = address.Phone;
        existing.Street = address.Street;
        existing.City = address.City;
        existing.State = address.State;
        existing.PostalCode = address.PostalCode;
        existing.Country = address.Country;
        existing.IsDefault = address.IsDefault;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        var address = await GetByIdAsync(id, userId, cancellationToken);
        if (address is null) return false;

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task ClearDefaultAsync(string userId, CancellationToken cancellationToken)
    {
        var defaults = await _context.Addresses.Where(a => a.UserId == userId && a.IsDefault).ToListAsync(cancellationToken);
        foreach (var addr in defaults)
            addr.IsDefault = false;
    }
}
