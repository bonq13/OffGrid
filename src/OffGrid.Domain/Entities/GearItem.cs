using OffGrid.Domain.Enums;

namespace OffGrid.Domain.Entities;

public class GearItem : Item
{
    public bool IsPartOf5C => Category is ItemCategory.CuttingTool 
                              or ItemCategory.FireStarter 
                              or ItemCategory.WaterContainer 
                              or ItemCategory.Shelter
                              or ItemCategory.Cordage;
    
    public DateOnly? LastServiceDate { get; private set; }
    
    public GearItem(string name, double weightGrams, ItemCategory category, DateOnly addedOn)
        : base(name, weightGrams, EnsureGearCategory(category), addedOn)
    { }
    
    public void ChangeCategory(ItemCategory category)
    {
        ItemCategory validCategory = EnsureGearCategory(category);
        SetCategory(validCategory);
    }

    public void RecordService(DateOnly serviceDate, DateOnly today)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(serviceDate, today);
        if (LastServiceDate.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(serviceDate, LastServiceDate.Value);
        }
        LastServiceDate = serviceDate;
    }

    public int? DaysSinceService(DateOnly today)
    {
        if (LastServiceDate.HasValue)
        {
            return today.DayNumber - LastServiceDate.Value.DayNumber;
        }
        return null;
    }
    
    private static ItemCategory EnsureGearCategory(ItemCategory category)
    {
        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category), category, "Invalid item category");
        }
        if (category == ItemCategory.Water || category == ItemCategory.Food)
        {
            throw new ArgumentException("Water and food items cannot be added to a gear item.", nameof(category));
        }
        
        return category;
    }
}