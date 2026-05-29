namespace ScaleCart.Models.Entities;

public class Unit : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Symbol { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<ProductUnit> ProductUnits { get; set; } = [];
}
