using OffGrid.Domain.Entities;

namespace OffGrid.Domain.Services;

public static class BackpackLoadCalculator
{
    private const double SuggestedMaxLoadRatio = 0.20; // ~20% of body weight for multi-day trips (REI)
    private const double GramsPerKilogram = 1000.0;
    
    public static double GetSuggestedMaxLoadGrams(double bodyWeightKg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bodyWeightKg);
        
        return bodyWeightKg * GramsPerKilogram * SuggestedMaxLoadRatio;
    }

    public static double GetOverloadGrams(Backpack backpack, double bodyWeightKg)
    {
        ArgumentNullException.ThrowIfNull(backpack);
        var suggestedMaxLoadGrams = GetSuggestedMaxLoadGrams(bodyWeightKg);
        
        return Math.Max(0, backpack.TotalWeightGrams - suggestedMaxLoadGrams);
    }
}