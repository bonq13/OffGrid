using OffGrid.Domain.Enums;
using OffGrid.Domain.Rules;

namespace OffGrid.Domain.Tests.Rules;

public class FiveCRuleTests
{
    [Theory]
    [InlineData(ItemCategory.CuttingTool)]
    [InlineData(ItemCategory.FireStarter)]
    [InlineData(ItemCategory.Shelter)]
    [InlineData(ItemCategory.WaterContainer)]
    [InlineData(ItemCategory.Cordage)]
    public void IsFiveCCategory_ForFiveCCategory_ReturnsTrue(ItemCategory category)
    {
        var result = FiveCRule.IsFiveCCategory(category);
        Assert.True(result);
    }

    [Theory]
    [InlineData(ItemCategory.Clothing)]
    [InlineData(ItemCategory.Water)]
    [InlineData(ItemCategory.Food)]
    [InlineData(ItemCategory.Tools)]
    [InlineData(ItemCategory.Medical)]
    public void IsFiveCCategory_ForOtherCategory_ReturnsFalse(ItemCategory category)
    {
        var result = FiveCRule.IsFiveCCategory(category);
        Assert.False(result);
    }
    
}