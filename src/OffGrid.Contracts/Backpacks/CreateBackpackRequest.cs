namespace OffGrid.Contracts.Backpacks;

public record CreateBackpackRequest(
    string Name,
    double CapacityLiters,
    double EmptyWeightGrams);