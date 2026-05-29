using FluentValidation;
using ScaleCart.Models.DTOs.Products;

namespace ScaleCart.Web.Validators.Products;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.VendorId).GreaterThan(0);

        RuleFor(x => x.Units)
            .NotNull()
            .Must(u => u != null && u.Count > 0)
            .WithMessage("At least one selling unit is required.");

        RuleForEach(x => x.Units).SetValidator(new ProductUnitInputValidator());
    }
}

public class ProductUnitInputValidator : AbstractValidator<ProductUnitInputDto>
{
    public ProductUnitInputValidator()
    {
        RuleFor(u => u.UnitId).GreaterThan(0).WithMessage("Select a unit.");
        RuleFor(u => u.Price).GreaterThan(0).WithMessage("Price must be greater than zero.");
        RuleFor(u => u.Stock).GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
    }
}
