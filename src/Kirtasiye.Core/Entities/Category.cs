namespace Kirtasiye.Core.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int ActiveProductCount { get; set; }
    public int PassiveProductCount { get; set; }
    public int TotalStockQuantity { get; set; }

    public string VarietyDisplayText => !IsActive
        ? $"0 aktif ({PassiveProductCount} pasif çeşit)"
        : PassiveProductCount > 0
            ? $"{ActiveProductCount} çeşit (+{PassiveProductCount} pasif)"
            : $"{ActiveProductCount} çeşit";
}
