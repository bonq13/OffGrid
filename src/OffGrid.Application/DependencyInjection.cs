using Microsoft.Extensions.DependencyInjection;
using OffGrid.Application.Services;

namespace OffGrid.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<BackpackService>();
        services.AddScoped<ItemService>();
        return services;
    }
}