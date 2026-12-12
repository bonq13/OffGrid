using OffGrid.Domain.Enums;

namespace OffGrid.Domain.Entities;

public class WaterItem : Item
{
    private const double GramsPerLiter = 1000; // 1 liter = 1000 milliliters = 1000 g
    public double VolumeLiters { get; private set; }
    public bool IsPurified { get; private set; }
    
    public WaterItem(string name, double volumeLiters, DateOnly addedOn, bool isPurified = false)
        : base(name, LitersToGrams(volumeLiters), ItemCategory.Water, addedOn)
    {
        VolumeLiters = volumeLiters;
        IsPurified = isPurified;
    }
    
    public void UpdateVolume(double volumeLiters)
    {
        SetWeightGrams(LitersToGrams(volumeLiters));
        VolumeLiters = volumeLiters;
    }
    
    public void MarkAsPurified()
    {
        IsPurified = true;
    }
   
    private static double LitersToGrams(double volumeLiters)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(volumeLiters, 0);
        return volumeLiters * GramsPerLiter;
    }

    
}