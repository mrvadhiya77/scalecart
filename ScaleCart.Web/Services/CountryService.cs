using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Countries;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public class CountryService : ICountryService
{
    private readonly ApplicationDbContext _context;

    public CountryService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CountryDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Countries.AsNoTracking().Include(c => c.Currency).AsQueryable();
        if (activeOnly)
            query = query.Where(c => c.IsActive);

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                CurrencyCode = c.CurrencyCode,
                CurrencyName = c.Currency.Name,
                CurrencySymbol = c.Currency.Symbol,
                IsActive = c.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Country?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        await _context.Countries.AsNoTracking().Include(c => c.Currency).FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

    public async Task<CountryDto> CreateAsync(CountryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Country
        {
            Code = dto.Code.ToUpperInvariant(),
            Name = dto.Name,
            CurrencyCode = dto.CurrencyCode.ToUpperInvariant(),
            IsActive = dto.IsActive
        };
        _context.Countries.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(CountryDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Countries.FirstOrDefaultAsync(c => c.Id == dto.Id, cancellationToken);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.CurrencyCode = dto.CurrencyCode.ToUpperInvariant();
        existing.IsActive = dto.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string code, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Countries.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        if (existing is null) return false;

        existing.IsActive = false;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
