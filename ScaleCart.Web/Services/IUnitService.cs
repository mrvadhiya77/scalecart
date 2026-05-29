using ScaleCart.Models.DTOs.Units;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface IUnitService
{
    Task<IReadOnlyList<UnitDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<Unit?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UnitDto> CreateAsync(UnitDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(UnitDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
