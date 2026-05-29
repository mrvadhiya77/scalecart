namespace ScaleCart.Models.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalCustomers { get; set; }
    public int TotalVendors { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalSales { get; set; }
    public int PendingVendorApprovals { get; set; }
}
