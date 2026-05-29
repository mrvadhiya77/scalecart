using ScaleCart.Models.Enums;

namespace ScaleCart.Models.DTOs.Orders;

public class PlaceOrderDto
{
    public int AddressId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
    public string? Notes { get; set; }
}
