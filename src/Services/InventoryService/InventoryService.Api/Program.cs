using System.Reflection;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.InventoryService.Application.Commands;
using FlashDrop.InventoryService.Application.Interfaces;
using FlashDrop.InventoryService.Application.Queries;
using FlashDrop.InventoryService.Infrastructure.Messaging;
using FlashDrop.InventoryService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Composition root. AddCqrs scans InventoryService.Application's own
// assembly for ICommandHandler<,>/IQueryHandler<,> implementations and
// registers them - nothing here hardcodes which handlers exist.
builder.Services.AddDbContext<InventoryDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDb")));

builder.Services.AddSingleton(_ =>
    new ServiceBusClient(builder.Configuration["ServiceBus:ConnectionString"]));
builder.Services.AddScoped<IEventBus>(sp =>
    new ServiceBusEventBus(sp.GetRequiredService<ServiceBusClient>(), "flashdrop-events"));

builder.Services.AddScoped<IStockItemRepository, StockItemRepository>();
builder.Services.AddScoped<IStockReadRepository, StockItemRepository>();
builder.Services.AddCqrs(Assembly.GetAssembly(typeof(ReserveStockCommand))!);

builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

// Endpoints are now pure translation: HTTP request -> Command/Query ->
// dispatcher. No business logic, no repository calls, nothing to unit
// test here - all of that lives in the handlers, per Microsoft's
// eShopOnWeb guidance to keep the presentation layer thin.
app.MapPost("/stock-items/{productId:guid}/reserve", async (
    Guid productId, ReserveRequest req, IDispatcher dispatcher, CancellationToken ct) =>
{
    var result = await dispatcher.Send(new ReserveStockCommand(req.OrderId, productId, req.Quantity), ct);
    return result.Success
        ? Results.Ok(new { result.RemainingStock })
        : Results.Conflict(new { reason = result.FailureReason });
});

app.MapGet("/stock-items/{productId:guid}", async (Guid productId, IDispatcher dispatcher, CancellationToken ct) =>
{
    var dto = await dispatcher.Send(new GetStockAvailabilityQuery(productId), ct);
    return dto is null ? Results.NotFound() : Results.Ok(dto);
});

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();

record ReserveRequest(Guid OrderId, int Quantity);
