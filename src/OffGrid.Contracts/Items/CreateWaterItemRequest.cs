namespace OffGrid.Contracts.Items;

public record CreateWaterItemRequest(
    string Name,
    double VolumeLiters,
    bool IsPurified);