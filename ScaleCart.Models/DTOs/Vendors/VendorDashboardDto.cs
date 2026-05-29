namespace ScaleCart.Models.DTOs.Vendors;

public class VendorDashboardDto
{
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public IReadOnlyList<RecentSaleDto> RecentSales { get; set; } = [];
}

public class RecentSaleDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public DateTime SoldAt { get; set; }
}
