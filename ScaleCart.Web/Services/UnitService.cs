using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Units;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public class UnitService : IUnitService
{
    private readonly ApplicationDbContext _context;

    public UnitService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<UnitDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.Units.AsNoTracking().AsQueryable();
        if (activeOnly)
            query = query.Where(u => u.IsActive);

        return await query
            .OrderBy(u => u.Name)
            .Select(u => new UnitDto
            {
                Id = u.Id,
                Name = u.Name,
                Symbol = u.Symbol,
                Description = u.Description,
                IsActive = u.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Unit?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.Units.FindAsync([id], cancellationToken);

    public async Task<UnitDto> CreateAsync(UnitDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Unit
        {
            Name = dto.Name,
            Symbol = dto.Symbol,
            Description = dto.Description,
            IsActive = dto.IsActive
        };
        _context.Units.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(UnitDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Units.FindAsync([dto.Id], cancellationToken);
        if (existing is null) return false;

        existing.Name = dto.Name;
        existing.Symbol = dto.Symbol;
        existing.Description = dto.Description;
        existing.IsActive = dto.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Units.FindAsync([id], cancellationToken);
        if (existing is null) return false;

        var inUse = await _context.ProductUnits.AnyAsync(pu => pu.UnitId == id, cancellationToken);
        if (inUse)
        {
            existing.IsActive = false;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.Units.Remove(existing);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
