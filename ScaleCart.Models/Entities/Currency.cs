namespace ScaleCart.Models.Entities;

public class Currency : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Symbol { get; set; } = string.Empty;

    public decimal ExchangeRateToBase { get; set; } = 1m;

    public bool IsBase { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Country> Countries { get; set; } = [];
}
