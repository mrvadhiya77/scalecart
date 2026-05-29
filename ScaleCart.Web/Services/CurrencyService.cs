using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Currencies;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public class CurrencyService : ICurrencyService
{
    private readonly ApplicationDbContext _context;

    public CurrencyService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CurrencyDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Currencies.AsNoTracking().AsQueryable();
        if (activeOnly)
            query = query.Where(c => c.IsActive);

        return await query
            .OrderByDescending(c => c.IsBase)
            .ThenBy(c => c.Code)
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Symbol = c.Symbol,
                ExchangeRateToBase = c.ExchangeRateToBase,
                IsBase = c.IsBase,
                IsActive = c.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CurrencyDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var c = await _context.Currencies.AsNoTracking().FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
        if (c is null) return null;
        return new CurrencyDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Symbol = c.Symbol,
            ExchangeRateToBase = c.ExchangeRateToBase,
            IsBase = c.IsBase,
            IsActive = c.IsActive
        };
    }

    public async Task<Currency?> GetBaseAsync(CancellationToken cancellationToken = default) =>
        await _context.Currencies.AsNoTracking().FirstOrDefaultAsync(c => c.IsBase, cancellationToken);

    public async Task<CurrencyDto> CreateAsync(CurrencyDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Currency
        {
            Code = dto.Code.ToUpperInvariant(),
            Name = dto.Name,
            Symbol = dto.Symbol,
            ExchangeRateToBase = dto.ExchangeRateToBase <= 0 ? 1m : dto.ExchangeRateToBase,
            IsBase = false,
            IsActive = dto.IsActive
        };
        _context.Currencies.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        dto.IsBase = false;
        return dto;
    }

    public async Task<bool> UpdateAsync(CurrencyDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Currencies.FirstOrDefaultAsync(c => c.Id == dto.Id, cancellationToken);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.Symbol = dto.Symbol;
        existing.IsActive = dto.IsActive;
        if (!existing.IsBase && dto.ExchangeRateToBase > 0)
            existing.ExchangeRateToBase = dto.ExchangeRateToBase;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string code, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Currencies.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        if (existing is null || existing.IsBase) return false;

        var hasCountries = await _context.Countries.AnyAsync(c => c.CurrencyCode == code, cancellationToken);
        if (hasCountries)
        {
            existing.IsActive = false;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.Currencies.Remove(existing);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetBaseAsync(string code, CancellationToken cancellationToken = default)
    {
        var target = await _context.Currencies.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        if (target is null) return false;

        var existingBase = await _context.Currencies.Where(c => c.IsBase).ToListAsync(cancellationToken);
        var oldRate = target.ExchangeRateToBase;

        foreach (var c in await _context.Currencies.ToListAsync(cancellationToken))
        {
            if (c.Code == code)
            {
                c.IsBase = true;
                c.ExchangeRateToBase = 1m;
            }
            else
            {
                c.IsBase = false;
                // Convert existing rates so they remain consistent against the new base.
                if (oldRate > 0)
                    c.ExchangeRateToBase = Math.Round(c.ExchangeRateToBase / oldRate, 6, MidpointRounding.AwayFromZero);
            }
            c.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        _ = existingBase; // silence unused
        return true;
    }
}
