using System.Reflection;
using Microsoft.EntityFrameworkCore;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.CatalogService.Application.Commands;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CatalogDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("CatalogDb")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IDropRepository, DropRepository>();
builder.Services.AddScoped<ICatalogReadRepository, CatalogReadRepository>();
builder.Services.AddCqrs(Assembly.GetAssembly(typeof(CreateProductCommand))!);
builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

// --- Products (ops/admin-facing - creating catalog entries) ---
app.MapPost("/products", async (CreateProductRequest req, IDispatcher dispatcher, CancellationToken ct) =>
{
    var id = await dispatcher.Send(new CreateProductCommand(req.Name, req.Description, req.ImageUrl, req.Price), ct);
    return Results.Created($"/products/{id}", new { id });
});

// --- Drops (ops/admin-facing - scheduling a drop window) ---
app.MapPost("/drops", async (ScheduleDropRequest req, IDispatcher dispatcher, CancellationToken ct) =>
{
    try
    {
        var id = await dispatcher.Send(new ScheduleDropCommand(req.ProductId, req.StartsAtUtc, req.TotalUnits), ct);
        return Results.Created($"/drops/{id}", new { id });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// --- Shopper-facing reads: what the demo UI actually calls ---
app.MapGet("/drops", async (IDispatcher dispatcher, CancellationToken ct) =>
    await dispatcher.Send(new FlashDrop.CatalogService.Application.Queries.GetUpcomingDropsQuery(), ct));

app.MapGet("/drops/{id:guid}", async (Guid id, IDispatcher dispatcher, CancellationToken ct) =>
    await dispatcher.Send(new FlashDrop.CatalogService.Application.Queries.GetDropByIdQuery(id), ct) is { } drop
        ? Results.Ok(drop) : Results.NotFound());

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();

record CreateProductRequest(string Name, string Description, string ImageUrl, decimal Price);
record ScheduleDropRequest(Guid ProductId, DateTime StartsAtUtc, int TotalUnits);
