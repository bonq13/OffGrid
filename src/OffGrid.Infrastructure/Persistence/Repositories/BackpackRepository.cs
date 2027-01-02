using Microsoft.EntityFrameworkCore;
using OffGrid.Application.Repositories;
using OffGrid.Domain.Entities;

namespace OffGrid.Infrastructure.Persistence.Repositories;

public class BackpackRepository : IBackpackRepository
{
    private readonly OffGridDbContext _context;

    public BackpackRepository(OffGridDbContext context)
    {
        _context = context;
    }

    public async Task<Backpack?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Backpacks
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Backpack>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Backpacks
            .Include(b => b.Items)
            .ToListAsync(cancellationToken);
    }

    public void Add(Backpack backpack)
    {
        _context.Backpacks.Add(backpack);
    }

    public void Remove(Backpack backpack)
    {
        _context.Backpacks.Remove(backpack);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}