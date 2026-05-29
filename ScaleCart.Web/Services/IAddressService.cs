using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface IAddressService
{
    Task<IReadOnlyList<Address>> GetUserAddressesAsync(string userId, CancellationToken cancellationToken = default);
    Task<Address?> GetByIdAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task<Address> CreateAsync(Address address, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Address address, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string userId, CancellationToken cancellationToken = default);
}
