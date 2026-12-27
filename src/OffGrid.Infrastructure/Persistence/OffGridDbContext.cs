using Microsoft.EntityFrameworkCore;
using OffGrid.Domain.Entities;

namespace OffGrid.Infrastructure.Persistence;

public class OffGridDbContext : DbContext
{
    public OffGridDbContext(DbContextOptions<OffGridDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Backpack> Backpacks => Set<Backpack>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OffGridDbContext).Assembly);
    }
    
}