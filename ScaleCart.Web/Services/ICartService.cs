using ScaleCart.Models.DTOs.Cart;

namespace ScaleCart.Web.Services;

public interface ICartService
{
    Task<IReadOnlyList<CartItemDto>> GetCartAsync(string userId, CancellationToken cancellationToken = default);
    Task<CartItemDto?> AddAsync(string userId, int productUnitId, int quantity, CancellationToken cancellationToken = default);
    Task<bool> UpdateQuantityAsync(string userId, int cartItemId, int quantity, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(string userId, int cartItemId, CancellationToken cancellationToken = default);
}
