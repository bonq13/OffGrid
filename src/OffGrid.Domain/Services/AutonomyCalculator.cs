using OffGrid.Domain.Entities;
using OffGrid.Domain.Enums;

namespace OffGrid.Domain.Services;

public static class AutonomyCalculator
{
    public static int CalculateFoodAutonomyDays(IEnumerable<FoodItem> foodItems, double dailyCaloriesNeeded,
        DateOnly today)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dailyCaloriesNeeded);
        double calories = foodItems
            .Where(foodItem => !foodItem.IsExpiredOn(today))
            .Sum(foodItem => foodItem.TotalCalories);
        return (int)Math.Floor(calories / dailyCaloriesNeeded);
    }
    
    public static int CalculateDrinkableWaterDays(IEnumerable<WaterItem> waterItems, double dailyWaterLitersNeeded)
    {
        return CalculateWaterDays(waterItems.Where(waterItem => waterItem.IsPurified), dailyWaterLitersNeeded);
    }
    
    public static int CalculateTotalWaterDays(IEnumerable<WaterItem> waterItems, double dailyWaterLitersNeeded)
    {
        return CalculateWaterDays(waterItems, dailyWaterLitersNeeded);
    }

    public static AlertPriority? GetFoodAlertPriority(int foodDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(foodDays);
        return foodDays switch
        {
            <= 1 => AlertPriority.Critical,
            <= 3 => AlertPriority.High,
            <= 7 => AlertPriority.Medium,
            <= 14 => AlertPriority.Low,
            _ => null,
        };
    }
    
    public static AlertPriority? GetWaterAlertPriority(int waterDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(waterDays);
        return waterDays switch
        {
            <= 3 => AlertPriority.Critical,
            <= 7 => AlertPriority.High,
            <= 10 => AlertPriority.Medium,
            <= 14 => AlertPriority.Low,
            _ => null,
        };
    }
    
    private static int CalculateWaterDays(IEnumerable<WaterItem> waterItems, double dailyWaterLitersNeeded)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dailyWaterLitersNeeded);
        return (int)Math.Floor(waterItems.Sum(waterItem => waterItem.VolumeLiters) / dailyWaterLitersNeeded);
    }
    
    
}