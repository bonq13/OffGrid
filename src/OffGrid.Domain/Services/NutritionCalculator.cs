using OffGrid.Domain.Enums;

namespace OffGrid.Domain.Services;

public static class NutritionCalculator
{
    // Mifflin-St Jeor (1990)
    private const double WeightCoefficient = 10.0;
    private const double HeightCoefficient = 6.25;
    private const double AgeCoefficient = 5.0;
    private const double MaleOffset = 5;
    private const double FemaleOffset = -161;
    private const double RestingPal = 1.2;
    private const double LightPal = 1.5;
    private const double ModeratePal = 1.75;
    private const double HeavyPal = 2;
    private const double WaterMlPerKg = 35;
    private const double MlPerLiter = 1000;

    public static double CalculateBmr(Sex sex, double weightKg, double heightCm, int ageYears)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(heightCm);
        ArgumentOutOfRangeException.ThrowIfNegative(ageYears);


        return WeightCoefficient * weightKg + HeightCoefficient * heightCm - AgeCoefficient * ageYears +
               GetSexOffset(sex);
    }

    public static double CalculateDailyCalories(double bmr, ActivityLevel activityLevel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bmr);


        return bmr * GetPalFactor(activityLevel);
    }

    public static double CalculateDailyWaterLiters(double weightKg, ActivityLevel activityLevel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);

        return weightKg * WaterMlPerKg / MlPerLiter * (GetPalFactor(activityLevel) / ModeratePal);
    }

    private static double GetSexOffset(Sex sex)
    {
        return sex switch
        {
            Sex.Male => MaleOffset,
            Sex.Female => FemaleOffset,
            _ => throw new ArgumentOutOfRangeException(nameof(sex), sex, "Invalid sex value")
        };
    }

    private static double GetPalFactor(ActivityLevel activityLevel)
    {
        return activityLevel switch
        {
            ActivityLevel.Resting => RestingPal,
            ActivityLevel.Light => LightPal,
            ActivityLevel.Moderate => ModeratePal,
            ActivityLevel.Heavy => HeavyPal,
            _ => throw new ArgumentOutOfRangeException(nameof(activityLevel), activityLevel,
                "Invalid activity level value")
        };
    }
}