using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Cart;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CartItemDto>> GetCartAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.CartItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Include(c => c.Product).ThenInclude(p => p.Images)
            .Include(c => c.ProductUnit).ThenInclude(pu => pu.Unit)
            .Select(c => new CartItemDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ProductUnitId = c.ProductUnitId,
                ProductName = c.Product.Name,
                UnitName = c.ProductUnit.Unit.Name,
                UnitSymbol = c.ProductUnit.Unit.Symbol,
                ImageUrl = c.Product.Images.FirstOrDefault(i => i.IsPrimary) != null
                    ? c.Product.Images.First(i => i.IsPrimary).ImageUrl
                    : c.Product.Images.Select(i => i.ImageUrl).FirstOrDefault(),
                UnitPrice = c.ProductUnit.Price,
                Quantity = c.Quantity,
                AvailableStock = c.ProductUnit.Stock,
                LineTotal = c.ProductUnit.Price * c.Quantity
            })
            .ToListAsync(cancellationToken);

    public async Task<CartItemDto?> AddAsync(string userId, int productUnitId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0) return null;

        var productUnit = await _context.ProductUnits
            .Include(pu => pu.Product)
            .FirstOrDefaultAsync(pu => pu.Id == productUnitId, cancellationToken);

        if (productUnit is null || !productUnit.IsActive || !productUnit.Product.IsActive)
            return null;

        var existing = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductUnitId == productUnitId, cancellationToken);

        var desiredTotal = (existing?.Quantity ?? 0) + quantity;
        if (productUnit.Stock < desiredTotal)
            return null;

        if (existing is not null)
        {
            existing.Quantity = desiredTotal;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productUnit.ProductId,
                ProductUnitId = productUnitId,
                Quantity = quantity
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
        var items = await GetCartAsync(userId, cancellationToken);
        return items.FirstOrDefault(i => i.ProductUnitId == productUnitId);
    }

    public async Task<bool> UpdateQuantityAsync(string userId, int cartItemId, int quantity, CancellationToken cancellationToken = default)
    {
        var item = await _context.CartItems
            .Include(c => c.ProductUnit)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId, cancellationToken);

        if (item is null || quantity <= 0 || item.ProductUnit.Stock < quantity)
            return false;

        item.Quantity = quantity;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveAsync(string userId, int cartItemId, CancellationToken cancellationToken = default)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId, cancellationToken);

        if (item is null) return false;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
