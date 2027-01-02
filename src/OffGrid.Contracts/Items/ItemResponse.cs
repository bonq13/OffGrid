namespace OffGrid.Contracts.Items;

public record ItemResponse(
    Guid Id,
    string Name,
    string Type,
    string Category,
    string Condition,
    double WeightGrams,
    DateOnly AddedOn,
    double? CaloriesPer100g,
    double? TotalCalories,
    DateOnly? ExpiryDate,
    double? VolumeLiters,
    bool? IsPurified,
    DateOnly? LastServiceDate);