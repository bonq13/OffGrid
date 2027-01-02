using OffGrid.Domain.Entities;

namespace OffGrid.Application.Repositories;

public interface IItemRepository
{
    Task<Item?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FoodItem>> GetFoodItemsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WaterItem>> GetWaterItemsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GearItem>> GetGearItemsAsync(CancellationToken cancellationToken = default);
    void Add(Item item);
    void Remove(Item item);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}