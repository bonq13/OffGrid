using OffGrid.Domain.Entities;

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

    private static int CalculateWaterDays(IEnumerable<WaterItem> waterItems, double dailyWaterLitersNeeded)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dailyWaterLitersNeeded);
        return (int)Math.Floor(waterItems.Sum(waterItem => waterItem.VolumeLiters) / dailyWaterLitersNeeded);
    }
}