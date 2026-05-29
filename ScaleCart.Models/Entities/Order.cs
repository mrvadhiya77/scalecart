using ScaleCart.Models.Enums;

namespace ScaleCart.Models.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public int AddressId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal SubTotal { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
    public string CurrencySymbol { get; set; } = string.Empty;
    public decimal ExchangeRateToBase { get; set; } = 1m;

    public ApplicationUser User { get; set; } = null!;
    public Address Address { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public Payment? Payment { get; set; }
}
