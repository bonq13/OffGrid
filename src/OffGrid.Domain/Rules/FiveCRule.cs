using OffGrid.Domain.Enums;

namespace OffGrid.Domain.Rules;

public static class FiveCRule
{
    public static readonly IReadOnlyList<ItemCategory> Categories =
    [
        ItemCategory.CuttingTool,
        ItemCategory.FireStarter,
        ItemCategory.Shelter,
        ItemCategory.WaterContainer,
        ItemCategory.Cordage,
    ];

    public static bool IsFiveCCategory(ItemCategory category)
    {
        return Categories.Contains(category);
    }
}