namespace OffGrid.Contracts.Items;

public record CreateFoodItemRequest(
    string Name,
    double WeightGrams,
    double CaloriesPer100g,
    DateOnly ExpiryDate);