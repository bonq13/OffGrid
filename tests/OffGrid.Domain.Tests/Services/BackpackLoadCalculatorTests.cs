using OffGrid.Domain.Entities;
using OffGrid.Domain.Enums;
using OffGrid.Domain.Services;

namespace OffGrid.Domain.Tests.Services;

public class BackpackLoadCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 12);
    
    [Theory]
    [InlineData(70.0, 14000.0)]
    [InlineData(80.0, 16000.0)]
    public void GetSuggestedMaxLoadGrams_ForBodyWeight_ReturnsTwentyPercentInGrams(double bodyWeightKg, double expectedGrams)
    {
        var result = BackpackLoadCalculator.GetSuggestedMaxLoadGrams(bodyWeightKg);
        Assert.Equal(expectedGrams, result, tolerance: 0.01);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetSuggestedMaxLoadGrams_WithNonPositiveBodyWeight_Throws(double bodyWeightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BackpackLoadCalculator.GetSuggestedMaxLoadGrams(bodyWeightKg));
    }

    [Fact]
    public void GetOverloadGrams_WhenTooHeavy_ReturnsExcessGrams()
    {
        //Arrange
        var backpack = new Backpack("Light backpack 20L", 20.0, 1200.0);
        backpack.Add(new GearItem("Tent", 13800.0, ItemCategory.Shelter, Today));
        backpack.Add(new GearItem("Stove", 1000.0, ItemCategory.Tools, Today));
        
        //Act
        var overload = BackpackLoadCalculator.GetOverloadGrams(backpack, 70.0);
        
        //Assert
        Assert.Equal(2000, overload, tolerance: 0.01);
    }

    [Fact]
    public void GetOverloadGrams_WhenExactlyAtLimit_ReturnsZero()
    {
        //Arrange
        var backpack = new Backpack("Light backpack 20L", 20.0, 1200.0);
        backpack.Add(new GearItem("Tent", 12800.0, ItemCategory.Shelter, Today));
        
        //Act
        var overload = BackpackLoadCalculator.GetOverloadGrams(backpack, 70.0);
        
        //Assert
        Assert.Equal(0, overload, tolerance: 0.01);
    }

    [Fact]
    public void GetOverloadGrams_WhenUnderLimit_ReturnsZero()
    {
        //Arrange
        var backpack = new Backpack("Light backpack 20L", 20.0, 1200.0);
        
        //Act
        var overload = BackpackLoadCalculator.GetOverloadGrams(backpack, 70.0);
        
        //Assert
        Assert.Equal(0, overload, tolerance: 0.01);
    }

    [Fact]
    public void GetOverloadGrams_WithNullBackpack_Throws()
    {
        var backpack = (Backpack)null!;
        Assert.Throws<ArgumentNullException>(() => BackpackLoadCalculator.GetOverloadGrams(backpack, 70.0));
    }

}