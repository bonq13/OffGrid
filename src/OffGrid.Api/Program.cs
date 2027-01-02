using Microsoft.AspNetCore.Http.HttpResults;
using OffGrid.Application;
using OffGrid.Application.Services;
using OffGrid.Contracts.Backpacks;
using OffGrid.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("OffGrid")
                       ?? throw new InvalidOperationException("Connection string 'OffGrid' is not configured");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();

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

app.MapGet("/api/backpacks", async (BackpackService backpackService, CancellationToken cancellationToken) =>
{
    var backpacks = await backpackService.GetAllAsync(cancellationToken);
    return Results.Ok(backpacks);
});

app.MapGet("/api/backpacks/{id:guid}", async (BackpackService backpackService, Guid id, CancellationToken cancellationToken) =>
{
    var backpack = await backpackService.GetByIdAsync(id, cancellationToken);
    return backpack is null ? Results.NotFound() : Results.Ok(backpack);
});

app.MapPost("/api/backpacks", async (BackpackService backpackService, CreateBackpackRequest request, CancellationToken cancellationToken) =>
{
    var backpack = await backpackService.CreateAsync(request, cancellationToken);
    return Results.Created($"/api/backpacks/{backpack.Id}", backpack);
});

app.Run();

