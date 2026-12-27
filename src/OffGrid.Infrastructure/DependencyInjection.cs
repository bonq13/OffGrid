using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OffGrid.Infrastructure.Persistence;

namespace OffGrid.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OffGridDbContext>(options => options.UseNpgsql(connectionString));
        
        return services;
    }
}