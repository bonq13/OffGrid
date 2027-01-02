using OffGrid.Application.Repositories;
using OffGrid.Contracts;
using OffGrid.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("OffGrid")
                       ?? throw new InvalidOperationException("Connection string 'OffGrid' is not configured");

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/api/ping", () =>
{
    return new
    {
        status = "ok",
        app = "OffGrid"
    };
});

app.MapGet("/api/backpacks", async (IBackpackRepository repository, CancellationToken cancellationToken) =>
{
    var backpacks = await repository.GetAllAsync(cancellationToken);

    var response = backpacks
        .Select(b => new BackpackSummaryResponse(
            b.Id, 
            b.Name,
            b.CapacityLiters,
            b.TotalWeightGrams,
            b.Items.Count,
            b.GetMissingFiveCCategories().Select(c => c.ToString()).ToList()))
        .ToList();

    return Results.Ok(response);
});

app.Run();

