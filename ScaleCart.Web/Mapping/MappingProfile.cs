using AutoMapper;
using ScaleCart.Models.DTOs.Currencies;
using ScaleCart.Models.DTOs.Countries;
using ScaleCart.Models.DTOs.Products;
using ScaleCart.Models.DTOs.Units;
using ScaleCart.Models.Entities;
using ScaleCart.Web.Infrastructure;

namespace ScaleCart.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.VendorName, o => o.MapFrom(s => s.Vendor.StoreName))
            .ForMember(d => d.PrimaryImageUrl, o => o.MapFrom(s =>
                ProductImageUrl.Normalize(
                    s.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault())))
            .ForMember(d => d.Units, o => o.MapFrom(s =>
                s.ProductUnits.OrderByDescending(u => u.IsDefault).ThenBy(u => u.Price)));

        CreateMap<ProductUnit, ProductUnitDto>()
            .ForMember(d => d.UnitName, o => o.MapFrom(s => s.Unit.Name))
            .ForMember(d => d.UnitSymbol, o => o.MapFrom(s => s.Unit.Symbol));

        CreateMap<Currency, CurrencyDto>();
        CreateMap<Unit, UnitDto>();

        CreateMap<Country, CountryDto>()
            .ForMember(d => d.CurrencyName, o => o.MapFrom(s => s.Currency.Name))
            .ForMember(d => d.CurrencySymbol, o => o.MapFrom(s => s.Currency.Symbol));
    }
}
