using OffGrid.Application.Repositories;
using OffGrid.Contracts.Backpacks;


namespace OffGrid.Application.Services;

public class BackpackService
{
    private readonly IBackpackRepository _backpackRepository;
    
    public BackpackService(IBackpackRepository backpackRepository)
    {
        _backpackRepository = backpackRepository;
    }

    public async Task<IReadOnlyList<BackpackSummaryResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var backpacks = await _backpackRepository.GetAllAsync(cancellationToken);

        var response = backpacks
            .Select(b => new BackpackSummaryResponse(
                b.Id, 
                b.Name,
                b.CapacityLiters,
                b.TotalWeightGrams,
                b.Items.Count,
                b.GetMissingFiveCCategories().Select(c => c.ToString()).ToList()))
            .ToList();

        return response;
    }
}