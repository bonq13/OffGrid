using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OffGrid.Domain.Entities;

namespace OffGrid.Infrastructure.Persistence.Configurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items");
        
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        
        builder.Property(i => i.Name).IsRequired().HasMaxLength(200);
        
        builder.Property(i => i.Category).HasConversion<string>().HasMaxLength(50);
        builder.Property(i => i.Condition).HasConversion<string>().HasMaxLength(50);

        builder.HasDiscriminator<string>("ItemType")
            .HasValue<FoodItem>("Food")
            .HasValue<WaterItem>("Water")
            .HasValue<GearItem>("Gear");
    }
}