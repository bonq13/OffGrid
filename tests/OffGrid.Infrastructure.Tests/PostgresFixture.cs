using Microsoft.EntityFrameworkCore;
using OffGrid.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace OffGrid.Infrastructure.Tests;

public class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18").Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    public OffGridDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<OffGridDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        return new OffGridDbContext(options);
    }
}