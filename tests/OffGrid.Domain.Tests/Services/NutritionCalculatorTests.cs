using System.Diagnostics;
using OffGrid.Domain.Enums;
using OffGrid.Domain.Services;

namespace OffGrid.Domain.Tests.Services;

public class NutritionCalculatorTests
{
    [Fact]
    public void CalculateBmr_ForMale_ReturnsMifflinStJeorValue()
    {
        //Arrange
        var sex = Sex.Male;
        var weightKg = 80.0;
        var heightCm = 180.0;
        var ageYears = 30;

        //Act
        var result = NutritionCalculator.CalculateBmr(sex, weightKg, heightCm, ageYears);

        //Assert
        Assert.Equal(1780, result, tolerance: 1);
    }

    [Fact]
    public void CalculateBmr_ForFemale_ReturnsMifflinStJeorValue()
    {
        //Arrange 
        var sex = Sex.Female;
        var weightKg = 60.0;
        var heightCm = 165.0;
        var ageYears = 25;

        //Act
        var result = NutritionCalculator.CalculateBmr(sex, weightKg, heightCm, ageYears);

        //Assert
        Assert.Equal(1345, result, tolerance: 1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CalculateBmr_WithNonPositiveWeight_Throws(double weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateBmr(Sex.Male, weightKg, 180.0, 30));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalculateBmr_WithNonPositiveHeight_Throws(double heightCm)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateBmr(Sex.Male, 80.0, heightCm, 30));
    }

    [Theory]
    [InlineData(-1)]
    public void CalculateBmr_WithNegativeAge_Throws(int ageYears)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateBmr(Sex.Male, 80.0, 180.0, ageYears));
    }

    [Theory]
    [InlineData(0)]
    public void CalculateBmr_ForZeroAge_ReturnsValue(int ageYears)
    {
        Assert.Equal(555, NutritionCalculator.CalculateBmr(Sex.Male, 5.0, 80.0, ageYears), tolerance: 1);
    }

    [Theory]
    [InlineData((Sex)99)]
    public void CalculateBmr_WithUndefinedSex_Throws(Sex sex)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateBmr(sex, 80.0, 180.0, 30));
    }

    [Theory]
    [InlineData(ActivityLevel.Resting, 2136)]
    [InlineData(ActivityLevel.Light, 2670)]
    [InlineData(ActivityLevel.Moderate, 3115)]
    [InlineData(ActivityLevel.Heavy, 3560)]
    public void CalculateDailyCalories_ForActivityLevel_ReturnsBmrTimesPal(ActivityLevel activityLevel,
        double expectedCalories)
    {
        //Arrange
        var bmr = 1780.0;

        //Act
        var calories = NutritionCalculator.CalculateDailyCalories(bmr, activityLevel);

        //Assert
        Assert.Equal(expectedCalories, calories, tolerance: 1);
    }

    [Theory]
    [InlineData((ActivityLevel)99)]
    public void CalculateDailyCalories_WithUndefinedActivityLevel_Throws(ActivityLevel activityLevel)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateDailyCalories(1780.0, activityLevel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CalculateDailyCalories_WithNonPositiveBmr_Throws(double bmr)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateDailyCalories(bmr, ActivityLevel.Resting));
    }

    [Theory]
    [InlineData(ActivityLevel.Resting, 1.92)]
    [InlineData(ActivityLevel.Light, 2.4)]
    [InlineData(ActivityLevel.Moderate, 2.8)]
    [InlineData(ActivityLevel.Heavy, 3.2)]
    public void CalculateDailyWaterLiters_ForActivityLevel_ReturnLiters(ActivityLevel activityLevel,
        double expectedLiters)
    {
        //Arrange
        var weightKg = 80.0;

        //Act
        var liters = NutritionCalculator.CalculateDailyWaterLiters(weightKg, activityLevel);

        //Assert
        Assert.Equal(expectedLiters, liters, tolerance: 0.01);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CalculateDailyWaterLiters_WithNonPositiveWeight_Throws(double weightKg)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NutritionCalculator.CalculateDailyWaterLiters(weightKg, ActivityLevel.Resting));
    }
}