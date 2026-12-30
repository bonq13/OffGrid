using OffGrid.Domain.Entities;

namespace OffGrid.Application.Repositories;

public interface IBackpackRepository
{
    Task<Backpack?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Backpack>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(Backpack backpack);
    void Remove(Backpack backpack);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    
}