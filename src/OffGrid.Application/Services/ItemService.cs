using OffGrid.Application.Repositories;
using OffGrid.Contracts.Items;
using OffGrid.Domain.Entities;
using OffGrid.Domain.Enums;

namespace OffGrid.Application.Services;

public class ItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly TimeProvider _timeProvider;
    
    public ItemService(IItemRepository itemRepository, TimeProvider timeProvider)
    {
        _itemRepository = itemRepository;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<ItemResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _itemRepository.GetAllAsync(cancellationToken);

        return items.Select(ToResponse).ToList();
    }

    public async Task<ItemResponse> CreateFoodAsync(CreateFoodItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var foodItem = new FoodItem(request.Name, request.WeightGrams,
            request.CaloriesPer100g, GetToday(), request.ExpiryDate);
        
        _itemRepository.Add(foodItem);
        await _itemRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(foodItem);
    }
    
    public async Task<ItemResponse> CreateWaterAsync(CreateWaterItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var waterItem = new WaterItem(request.Name, request.VolumeLiters, GetToday(), isPurified: request.IsPurified);
        _itemRepository.Add(waterItem);
        await _itemRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(waterItem);
    }
    
    public async Task<ItemResponse> CreateGearAsync(CreateGearItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = Enum.Parse<ItemCategory>(request.Category, ignoreCase: true);
        var gearItem = new GearItem(request.Name, request.WeightGrams, category, GetToday());
        _itemRepository.Add(gearItem);
        await _itemRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(gearItem);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _itemRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return false;
        }
        
        _itemRepository.Remove(item);
        await _itemRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
    
    private static ItemResponse ToResponse(Item item)
    {
        return item switch
        {
            FoodItem food => new ItemResponse(
                food.Id,
                food.Name,
                "Food",
                food.Category.ToString(),
                food.Condition.ToString(),
                food.WeightGrams,
                food.AddedOn,
                food.CaloriesPer100g,
                food.TotalCalories,
                food.ExpiryDate,
                null,
                null,
                null),
            WaterItem water => new ItemResponse(
                water.Id,
                water.Name,
                "Water",
                water.Category.ToString(),
                water.Condition.ToString(),
                water.WeightGrams,
                water.AddedOn,
                null,
                null,
                null,
                water.VolumeLiters,
                water.IsPurified,
                null),
            GearItem gear => new ItemResponse(
                gear.Id,
                gear.Name,
                "Gear",
                gear.Category.ToString(),
                gear.Condition.ToString(),
                gear.WeightGrams,
                gear.AddedOn,
                null,
                null,
                null,
                null,
                null,
                gear.LastServiceDate),
            _ => throw new InvalidOperationException($"Unknown item type: {item.GetType().Name}")
        };
    }
    
    private DateOnly GetToday()
    {
        return DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
    }
}