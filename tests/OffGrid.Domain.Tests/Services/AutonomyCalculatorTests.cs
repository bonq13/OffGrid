using OffGrid.Domain.Entities;
using OffGrid.Domain.Services;

namespace OffGrid.Domain.Tests.Services;

public class AutonomyCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 12);

    [Fact]
    public void CalculateFoodAutonomyDays_ForValidFood_ReturnsFullDays()
    {
        //Arrange
        var rice = new FoodItem("Rice", 1000.0, 400.0, Today, Today.AddDays(30));
        var beans = new FoodItem("Beans", 500.0, 200.0, Today, Today.AddDays(20));
        var foodItems = new List<FoodItem> { rice, beans };
        var dailyCaloriesNeeded = 2000.0;
        
        //Act
        var days = AutonomyCalculator.CalculateFoodAutonomyDays(foodItems, dailyCaloriesNeeded, Today);
        
        //Assert
        Assert.Equal(2, days);
    }

    [Fact]
    public void CalculateFoodAutonomyDays_WithExpiredFood_SkipsExpired()
    {
        //Arrange
        var rice = new FoodItem("Rice", 1000.0, 400.0, Today, Today.AddDays(30));
        var beans = new FoodItem("Beans", 500.0, 200.0, Today, Today.AddDays(20));
        var cannedFood = new FoodItem("CannedFood", 2000.0, 500.0, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 1));
        var foodItems = new List<FoodItem> { rice, beans, cannedFood};
        var dailyCaloriesNeeded = 2000.0;
        
        //Act
        var days = AutonomyCalculator.CalculateFoodAutonomyDays(foodItems, dailyCaloriesNeeded, Today);
        
        //Assert
        Assert.Equal(2, days);
    }

    [Fact]
    public void CalculateFoodAutonomyDays_FoodExpiringToday_IsCounted()
    {
        //Arrange
        var rice = new FoodItem("Rice", 1000.0, 400.0, new DateOnly(2026, 1, 1), Today);
        var foodItems = new List<FoodItem> { rice };
        var dailyCaloriesNeeded = 2000.0;
        
        //Act
        var days = AutonomyCalculator.CalculateFoodAutonomyDays(foodItems, dailyCaloriesNeeded, Today);
        
        //Assert
        Assert.Equal(2, days);
    }

    [Fact]
    public void CalculateFoodAutonomyDays_WithNoFood_ReturnsZero()
    {
        //Arrange
        var foodItems = new List<FoodItem> { };
        var dailyCaloriesNeeded = 2000.0;
        
        //Act
        var days = AutonomyCalculator.CalculateFoodAutonomyDays(foodItems, dailyCaloriesNeeded, Today);
        
        //Assert
        Assert.Equal(0, days);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CalculateFoodAutonomyDays_WithNonPositiveDailyCalories_Throws(double dailyCaloriesNeeded)
    {
        var rice = new FoodItem("Rice", 1000.0, 400.0, new DateOnly(2026, 1, 1), Today.AddDays(30));
        var foodItems = new List<FoodItem> { rice };

        
        Assert.Throws<ArgumentOutOfRangeException>(() => AutonomyCalculator.CalculateFoodAutonomyDays(foodItems, dailyCaloriesNeeded, Today));
    }

    [Fact]
    public void CalculateDrinkableWaterDays_WithMixedWater_CountsOnlyPurified()
    {
        //Arrange
        var bottledWater = new WaterItem("Poland Spring", 6, Today, isPurified: true);
        var riverWater = new WaterItem("River water", 10, Today, isPurified: false);
        var waterItems = new List<WaterItem> { bottledWater, riverWater };
        var dailyWaterLitersNeeded = 2.8;
        
        //Act
        var days = AutonomyCalculator.CalculateDrinkableWaterDays(waterItems, dailyWaterLitersNeeded);
        
        //Assert
        Assert.Equal(2, days);
    }

    [Fact]
    public void CalculateTotalWaterDays_WithMixedWater_CountsAllWater()
    {
        //Arrange
        var bottledWater = new WaterItem("Poland Spring", 6, Today, isPurified: true);
        var riverWater = new WaterItem("River water", 10, Today, isPurified: false);
        var waterItems = new List<WaterItem> { bottledWater, riverWater };
        var dailyWaterLitersNeeded = 2.8;
        
        //Act
        var days = AutonomyCalculator.CalculateTotalWaterDays(waterItems, dailyWaterLitersNeeded);
        
        //Assert
        Assert.Equal(5, days);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalculateDrinkableWaterDays_WithNonPositiveDailyWater_Throws(double dailyWaterLitersNeeded)
    {
        
        var bottledWater = new WaterItem("Poland Spring", 6, Today, isPurified: true);
        var riverWater = new WaterItem("River water", 10, Today, isPurified: false);
        var waterItems = new List<WaterItem> { bottledWater, riverWater };
        
        Assert.Throws<ArgumentOutOfRangeException>(() => AutonomyCalculator.CalculateDrinkableWaterDays(waterItems, dailyWaterLitersNeeded));
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalculateTotalWaterDays_WithNonPositiveDailyWater_Throws(double dailyWaterLitersNeeded)
    {
        
        var bottledWater = new WaterItem("Poland Spring", 6, Today, isPurified: true);
        var riverWater = new WaterItem("River water", 10, Today, isPurified: false);
        var waterItems = new List<WaterItem> { bottledWater, riverWater };
        
        Assert.Throws<ArgumentOutOfRangeException>(() => AutonomyCalculator.CalculateTotalWaterDays(waterItems, dailyWaterLitersNeeded));
    }
    
}