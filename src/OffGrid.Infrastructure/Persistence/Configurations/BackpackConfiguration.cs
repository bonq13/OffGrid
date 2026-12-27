using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OffGrid.Domain.Entities;

namespace OffGrid.Infrastructure.Persistence.Configurations;

public class BackpackConfiguration : IEntityTypeConfiguration<Backpack>
{
    public void Configure(EntityTypeBuilder<Backpack> builder)
    {
        builder.ToTable("Backpacks");
        
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        
        builder.Property(b => b.Name).IsRequired().HasMaxLength(200);

        builder.HasMany(b => b.Items)
            .WithOne()
            .HasForeignKey("BackpackId")
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.Navigation(b => b.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}