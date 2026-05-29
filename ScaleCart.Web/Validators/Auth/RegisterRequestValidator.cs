using FluentValidation;
using ScaleCart.Models.DTOs.Auth;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role).Must(r => UserRole.All.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", UserRole.All)}");
        RuleFor(x => x.StoreName)
            .NotEmpty()
            .When(x => x.Role == UserRole.Vendor)
            .WithMessage("Store name is required for vendor registration.");
    }
}
