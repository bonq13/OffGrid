using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OffGrid.Application.Repositories;
using OffGrid.Infrastructure.Persistence;
using OffGrid.Infrastructure.Persistence.Repositories;

namespace OffGrid.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OffGridDbContext>(options => options.UseNpgsql(connectionString));
        
        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IBackpackRepository, BackpackRepository>();
        return services;
    }
}