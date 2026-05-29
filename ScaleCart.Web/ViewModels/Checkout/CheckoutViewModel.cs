using ScaleCart.Models.DTOs.Cart;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.Web.ViewModels.Checkout;

public class CheckoutViewModel
{
    public IReadOnlyList<CartItemDto> CartItems { get; set; } = [];
    public IReadOnlyList<Address> Addresses { get; set; } = [];
    public int? AddressId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
    public string? Notes { get; set; }
    public decimal Total => CartItems.Sum(c => c.LineTotal);
}
