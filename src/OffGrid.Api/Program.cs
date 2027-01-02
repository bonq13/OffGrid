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

app.Run();

