namespace OffGrid.Contracts.Backpacks;

public record BackpackItemResponse(
    Guid Id,
    string Name,
    string Type,
    string Category,
    double WeightGrams,
    DateOnly? ExpiryDate,
    bool? IsPurified,
    DateOnly? LastServiceDate);