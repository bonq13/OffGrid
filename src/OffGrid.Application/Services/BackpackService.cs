using OffGrid.Application.Repositories;
using OffGrid.Contracts.Backpacks;
using OffGrid.Domain.Entities;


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

    public async Task<BackpackDetailsResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var backpack = await _backpackRepository.GetByIdAsync(id, cancellationToken);
        if(backpack is null)
        {
            return null;
        }

        return ToDetailsResponse(backpack);
    }
    
    public async Task<BackpackDetailsResponse> CreateAsync(CreateBackpackRequest request, CancellationToken cancellationToken = default)
    {
        var backpack = new Backpack(request.Name, request.CapacityLiters, request.EmptyWeightGrams);
        _backpackRepository.Add(backpack);
        await _backpackRepository.SaveChangesAsync(cancellationToken);
        return ToDetailsResponse(backpack);
    }

    private static BackpackItemResponse ToItemResponse(Item item)
    {
        return item switch
        {
            FoodItem food => new BackpackItemResponse(
                food.Id,
                food.Name,
                "Food",
                food.Category.ToString(),
                food.WeightGrams,
                food.ExpiryDate,
                null,
                null),
            WaterItem water => new BackpackItemResponse(
                water.Id,
                water.Name,
                "Water",
                water.Category.ToString(),
                water.WeightGrams,
                null,
                water.IsPurified,
                null),
            GearItem gear => new BackpackItemResponse(
                gear.Id,
                gear.Name,
                "Gear",
                gear.Category.ToString(),
                gear.WeightGrams,
                null,
                null,
                gear.LastServiceDate),
            _ => throw new InvalidOperationException($"Unknown item type: {item.GetType().Name}"),
        };
    }
    
    private static BackpackDetailsResponse ToDetailsResponse(Backpack backpack)
    {
        return new BackpackDetailsResponse(
            backpack.Id,
            backpack.Name,
            backpack.CapacityLiters,
            backpack.EmptyWeightGrams,
            backpack.TotalWeightGrams,
            backpack.GetMissingFiveCCategories().Select(c => c.ToString()).ToList(),
            backpack.Items.Select(ToItemResponse).ToList());
    }
}