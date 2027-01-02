namespace OffGrid.Contracts.Backpacks;

public record BackpackDetailsResponse(
    Guid Id,
    string Name,
    double CapacityLiters,
    double EmptyWeightGrams,
    double TotalWeightGrams,
    IReadOnlyList<string> MissingFiveCCategories,
    IReadOnlyList<BackpackItemResponse> Items);