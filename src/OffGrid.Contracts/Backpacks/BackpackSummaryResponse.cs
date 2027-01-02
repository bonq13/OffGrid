namespace OffGrid.Contracts.Backpacks;

public record BackpackSummaryResponse(
    Guid Id,
    string Name,
    double CapacityLiters,
    double TotalWeightGrams,
    int ItemCount,
    IReadOnlyList<string> MissingFiveCCategories);