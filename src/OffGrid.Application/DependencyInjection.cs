using Microsoft.Extensions.DependencyInjection;
using OffGrid.Application.Services;

namespace OffGrid.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<BackpackService>();
        return services;
    }
}