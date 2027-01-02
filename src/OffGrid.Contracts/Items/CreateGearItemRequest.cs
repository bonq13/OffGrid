namespace OffGrid.Contracts.Items;

public record CreateGearItemRequest(
    string Name,
    double WeightGrams,
    string Category);