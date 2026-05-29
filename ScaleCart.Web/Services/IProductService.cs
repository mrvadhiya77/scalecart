using ScaleCart.Models.DTOs.Admin;
using ScaleCart.Models.DTOs.Products;
using ScaleCart.Models.Entities;

namespace ScaleCart.Web.Services;

public interface IProductService
{
    Task<IReadOnlyList<AdminProductListDto>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(string? search, int? categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> GetVendorProductsAsync(int vendorId, CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto?> GetForShopByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Product?> GetEntityAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string? imageUrl = null, CancellationToken cancellationToken = default);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto, string? imageUrl = null, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductUnit?> GetProductUnitAsync(int productUnitId, CancellationToken cancellationToken = default);
}
