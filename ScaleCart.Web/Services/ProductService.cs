using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Admin;
using ScaleCart.Models.DTOs.Products;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ProductService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AdminProductListDto>> GetAllForAdminAsync(CancellationToken cancellationToken = default) =>
        await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.ProductUnits)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new AdminProductListDto
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                VendorName = p.Vendor.StoreName,
                MinPrice = p.ProductUnits.Where(u => u.IsActive).Select(u => (decimal?)u.Price).Min() ?? 0m,
                MaxPrice = p.ProductUnits.Where(u => u.IsActive).Select(u => (decimal?)u.Price).Max() ?? 0m,
                TotalStock = p.ProductUnits.Where(u => u.IsActive).Sum(u => u.Stock),
                UnitCount = p.ProductUnits.Count(u => u.IsActive),
                IsActive = p.IsActive
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(
        string? search,
        int? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.Images)
            .Include(p => p.ProductUnits).ThenInclude(pu => pu.Unit)
            .Where(p => p.IsActive && p.Vendor.Status == VendorStatus.Approved);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return products.Select(p => _mapper.Map<ProductDto>(p)).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.Images)
            .Include(p => p.ProductUnits).ThenInclude(pu => pu.Unit)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto?> GetForShopByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.Images)
            .Include(p => p.ProductUnits).ThenInclude(pu => pu.Unit)
            .FirstOrDefaultAsync(
                p => p.Id == id && p.IsActive && p.Vendor.Status == VendorStatus.Approved,
                cancellationToken);

        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<IReadOnlyList<ProductDto>> GetVendorProductsAsync(int vendorId, CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.Images)
            .Include(p => p.ProductUnits).ThenInclude(pu => pu.Unit)
            .Where(p => p.VendorId == vendorId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return products.Select(p => _mapper.Map<ProductDto>(p)).ToList();
    }

    public async Task<Product?> GetEntityAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.Products
            .Include(p => p.Images)
            .Include(p => p.Category)
            .Include(p => p.Vendor)
            .Include(p => p.ProductUnits).ThenInclude(pu => pu.Unit)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string? imageUrl = null, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            VendorId = dto.VendorId,
            IsActive = true
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        ApplyUnits(product, dto.Units);

        if (!string.IsNullOrEmpty(imageUrl))
        {
            _context.ProductImages.Add(new ProductImage
            {
                ProductId = product.Id,
                ImageUrl = imageUrl,
                IsPrimary = true
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(product.Id, cancellationToken))!;
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto, string? imageUrl = null, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .Include(p => p.Images)
            .Include(p => p.ProductUnits)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null) return null;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        ApplyUnits(product, dto.Units);

        if (!string.IsNullOrEmpty(imageUrl))
        {
            var primary = product.Images.FirstOrDefault(i => i.IsPrimary);
            if (primary is not null)
                primary.ImageUrl = imageUrl;
            else
                _context.ProductImages.Add(new ProductImage { ProductId = id, ImageUrl = imageUrl, IsPrimary = true });
        }

        await _context.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.FindAsync([id], cancellationToken);
        if (product is null) return false;

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<ProductUnit?> GetProductUnitAsync(int productUnitId, CancellationToken cancellationToken = default) =>
        await _context.ProductUnits
            .Include(pu => pu.Product)
            .Include(pu => pu.Unit)
            .FirstOrDefaultAsync(pu => pu.Id == productUnitId, cancellationToken);

    private void ApplyUnits(Product product, IList<ProductUnitInputDto> inputs)
    {
        var rows = (inputs ?? new List<ProductUnitInputDto>())
            .Where(u => u.UnitId > 0 && u.Price > 0)
            .ToList();

        if (rows.Count == 0)
            return;

        if (!rows.Any(r => r.IsDefault))
            rows[0].IsDefault = true;
        else if (rows.Count(r => r.IsDefault) > 1)
        {
            var first = true;
            foreach (var r in rows.Where(r => r.IsDefault))
            {
                if (first) { first = false; continue; }
                r.IsDefault = false;
            }
        }

        var inputIds = rows.Where(r => r.Id.HasValue).Select(r => r.Id!.Value).ToHashSet();

        foreach (var existing in product.ProductUnits.ToList())
        {
            if (!inputIds.Contains(existing.Id))
                _context.ProductUnits.Remove(existing);
        }

        foreach (var row in rows)
        {
            ProductUnit? entity = row.Id.HasValue
                ? product.ProductUnits.FirstOrDefault(pu => pu.Id == row.Id.Value)
                : null;

            if (entity is null)
            {
                entity = new ProductUnit
                {
                    ProductId = product.Id,
                    UnitId = row.UnitId,
                    Price = row.Price,
                    Stock = row.Stock,
                    IsDefault = row.IsDefault,
                    IsActive = true
                };
                product.ProductUnits.Add(entity);
            }
            else
            {
                entity.UnitId = row.UnitId;
                entity.Price = row.Price;
                entity.Stock = row.Stock;
                entity.IsDefault = row.IsDefault;
                entity.IsActive = row.IsActive;
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
