namespace ScaleCart.Models.Entities;

public class Country : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Currency Currency { get; set; } = null!;
}
