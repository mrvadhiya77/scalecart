using System.ComponentModel.DataAnnotations;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.ViewModels.Account;

public class RegisterViewModel
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, Compare(nameof(Password)), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = UserRole.Customer;

    [MaxLength(200)]
    public string? StoreName { get; set; }
}
