namespace ScaleCart.Models.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int VendorId { get; set; }
    public int? ProductUnitId { get; set; }
    public int? UnitId { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public Vendor Vendor { get; set; } = null!;
    public ProductUnit? ProductUnit { get; set; }
    public Unit? Unit { get; set; }
}
