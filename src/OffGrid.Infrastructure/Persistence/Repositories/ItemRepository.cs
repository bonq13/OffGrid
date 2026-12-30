using Microsoft.EntityFrameworkCore;
using OffGrid.Application.Repositories;
using OffGrid.Domain.Entities;

namespace OffGrid.Infrastructure.Persistence.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly OffGridDbContext _context;

    public ItemRepository(OffGridDbContext context)
    {
        _context = context;
    }
    
    public async Task<Item?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Items.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
    
    public async Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Items.ToListAsync(cancellationToken);
    }
    
    public async Task<IReadOnlyList<FoodItem>> GetFoodItemsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Items.OfType<FoodItem>().ToListAsync(cancellationToken);
    }
    
    public async Task<IReadOnlyList<WaterItem>> GetWaterItemsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Items.OfType<WaterItem>().ToListAsync(cancellationToken);
    }
    
    public async Task<IReadOnlyList<GearItem>> GetGearItemsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Items.OfType<GearItem>().ToListAsync(cancellationToken);
    }
    
    public void Add(Item item)
    {
        _context.Items.Add(item);
    }

    public void Remove(Item item)
    {
        _context.Items.Remove(item);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}