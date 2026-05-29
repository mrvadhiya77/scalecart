using ScaleCart.Models.DTOs.Countries;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface ICountryService
{
    Task<IReadOnlyList<CountryDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<Country?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<CountryDto> CreateAsync(CountryDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(CountryDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string code, CancellationToken cancellationToken = default);
}
