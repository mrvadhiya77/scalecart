using ScaleCart.Models.DTOs.Currencies;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface ICurrencyService
{
    Task<IReadOnlyList<CurrencyDto>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<CurrencyDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<Currency?> GetBaseAsync(CancellationToken cancellationToken = default);
    Task<CurrencyDto> CreateAsync(CurrencyDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(CurrencyDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> SetBaseAsync(string code, CancellationToken cancellationToken = default);
}
