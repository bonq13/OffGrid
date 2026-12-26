using OffGrid.Domain.Enums;
using OffGrid.Domain.Rules;

namespace OffGrid.Domain.Entities;

public class Backpack
{
    private readonly List<Item> _items = [];
    public IReadOnlyList<Item> Items => _items;
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public double CapacityLiters { get; private set; }
    public double EmptyWeightGrams { get; private set; }
    public double TotalWeightGrams => _items.Sum(item => item.WeightGrams) + EmptyWeightGrams;
    
    public Backpack(string name, double capacityLiters, double emptyWeightGrams)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacityLiters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(emptyWeightGrams);
        Name = name;
        CapacityLiters = capacityLiters;
        EmptyWeightGrams = emptyWeightGrams;
    }

    public void Add(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);
        
        if (_items.Any(i => i.Id == item.Id))
        {
            throw new InvalidOperationException("Item is already in the backpack");
        }
        _items.Add(item);
    }
    
    public void Remove(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
        {
            throw new KeyNotFoundException($"Item {itemId} is not in the backpack");
        }
        _items.Remove(item);
    }

    public IReadOnlyList<ItemCategory> GetMissingFiveCCategories()
    {
        return FiveCRule.Categories
            .Where(c => !_items.Any(i => i.Category == c))
            .ToList();
    }
}