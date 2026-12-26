using OffGrid.Domain.Entities;
using OffGrid.Domain.Enums;
using OffGrid.Domain.Rules;

namespace OffGrid.Domain.Tests.Entities;

public class BackpackTests
{
    private static readonly DateOnly Today = new DateOnly(2026, 12, 12);
    [Fact]
    public void Constructor_WithValidData_SetsProperties()
    {
        //Arrange
        var backpackName = "Daypack";
        var backpackCapacityLiters = 30.0;
        var backpackEmptyWeightGrams = 1200.0;
        
        //Act
        var backpack = new Backpack(backpackName, backpackCapacityLiters, backpackEmptyWeightGrams);
        
        //Assert
        Assert.Equal("Daypack", backpack.Name);
        Assert.Equal(30, backpack.CapacityLiters);
        Assert.Equal(1200, backpack.EmptyWeightGrams);
        Assert.Empty(backpack.Items);
        Assert.Equal(1200, backpack.TotalWeightGrams);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_WithInvalidName_Throws(string? name)
    {
        var backpackName = name;
        var backpackCapacityLiters = 30.0;
        var backpackEmptyWeightGrams = 1200.0;
        
        Assert.ThrowsAny<ArgumentException>(() => new Backpack(backpackName!, backpackCapacityLiters, backpackEmptyWeightGrams));
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithNonPositiveCapacity_Throws(double capacityLiters)
    {
        var backpackName = "Daypack";
        var backpackCapacityLiters = capacityLiters;
        var backpackEmptyWeightGrams = 1200.0;

        Assert.Throws<ArgumentOutOfRangeException>(() => new Backpack(backpackName, backpackCapacityLiters, backpackEmptyWeightGrams));
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithNonPositiveEmptyWeight_Throws(double emptyWeightGrams)
    {
        var backpackName = "Daypack";
        var backpackCapacityLiters = 30.0;
        var backpackEmptyWeightGrams = emptyWeightGrams;

        Assert.Throws<ArgumentOutOfRangeException>(() => new Backpack(backpackName, backpackCapacityLiters, backpackEmptyWeightGrams));
    }

    [Fact]
    public void Add_ValidItems_AddsToItemsAndWeight()
    {
        //Arrange
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);
        var rice = new FoodItem("Rice", 500, 400, Today, new DateOnly(2027, 12, 12));
        var backpack = new Backpack("Light 20L", 20, 1200);
        
        //Act
        backpack.Add(knife);
        backpack.Add(rice);

        //Assert
        Assert.Equal(2, backpack.Items.Count);
        Assert.Equal(1900, backpack.TotalWeightGrams);
    }

    [Fact]
    public void Add_SameItemTwice_Throws()
    {
        //Arrange
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);
        var backpack = new Backpack("Light 20L", 20, 1200);
        
        //Act
        backpack.Add(knife);
        
        //Assert
        Assert.Throws<InvalidOperationException>(() => backpack.Add(knife));
    }

    [Fact]
    public void Add_NullItem_Throws()
    {
        var backpack = new Backpack("Light 20L", 20, 1200);
        
        Assert.Throws<ArgumentNullException>(() => backpack.Add(null!));
    }

    [Fact]
    public void Remove_ExistingItem_RemovesItAndReducesWeight()
    {
        //Arrange
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);
        var rice = new FoodItem("Rice", 500, 400, Today, new DateOnly(2027, 12, 12));
        var backpack = new Backpack("Light 20L", 20, 1200);
        backpack.Add(knife);
        backpack.Add(rice);

        //Act
        backpack.Remove(knife.Id);
        
        //Assert
        Assert.Equal(1, backpack.Items.Count);
        Assert.Equal(1700, backpack.TotalWeightGrams);
    }

    [Fact]
    public void Remove_MissingItem_Throws()
    {
        var backpack = new Backpack("Light 20L", 20, 1200);
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);

        Assert.Throws<KeyNotFoundException>(() => backpack.Remove(knife.Id));
    }
    
    [Fact]
    public void GetMissingFiveCCategories_ForEmptyBackpack_ReturnsAllFive()
    {
        //Arrange
        var backpack = new Backpack("Light 20L", 20, 1200);
        
        //Act
        var result  = backpack.GetMissingFiveCCategories();
        
        //Assert
        Assert.Equal(FiveCRule.Categories, result);
    }

    [Fact]
    public void GetMissingFiveCCategories_WithSomeFiveCItems_ReturnsMissing()
    {
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);
        var rope = new GearItem("Rope", 150, ItemCategory.Cordage, Today);
        var backpack = new Backpack("Light 20L", 20, 1200);
        backpack.Add(knife);
        backpack.Add(rope);

        var expected = new List<ItemCategory> { ItemCategory.FireStarter, ItemCategory.Shelter, ItemCategory.WaterContainer};
        var missing = backpack.GetMissingFiveCCategories();
        Assert.Equal(expected, missing);
    }

    [Fact]
    public void GetMissingFiveCCategories_WithAllFiveCItems_ReturnsEmpty()
    {
        //Arrange
        var knife = new GearItem("Mora Companion", 200, ItemCategory.CuttingTool, Today);
        var rope = new GearItem("Rope", 150, ItemCategory.Cordage, Today);
        var lighter = new GearItem("Lighter", 20, ItemCategory.FireStarter, Today);
        var bottle = new GearItem("Water Bottle", 100, ItemCategory.WaterContainer, Today);
        var tent = new GearItem("Tent", 100, ItemCategory.Shelter, Today);
        var backpack = new Backpack("Light 20L", 20, 1200);
        backpack.Add(knife);
        backpack.Add(rope);
        backpack.Add(lighter);
        backpack.Add(bottle);
        backpack.Add(tent);
        
        //Act
        var missing = backpack.GetMissingFiveCCategories();
        
        //Assert
        Assert.Empty(missing);
    }

    [Fact]
    public void GetMissingFiveCCategories_WithWaterOnly_StillMissesWaterContainer()
    {
        //Arrange
        var water = new WaterItem("Bottled water", 1, Today, isPurified: true);
        var backpack = new Backpack("Light 20L", 20, 1200);
        backpack.Add(water);
        
        //Act
        var missing = backpack.GetMissingFiveCCategories();
        
        //Assert
        Assert.Contains(ItemCategory.WaterContainer, missing);
    }
}