using System.Reflection;
using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.OrderService.Application.Commands;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Application.Queries;
using FlashDrop.OrderService.Application.Queries;
using FlashDrop.OrderService.Infrastructure.Messaging;
using FlashDrop.OrderService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("OrderDb")));

builder.Services.AddSingleton(_ => new ServiceBusClient(builder.Configuration["ServiceBus:ConnectionString"]));
builder.Services.AddScoped<IEventBus>(sp =>
    new ServiceBusEventBus(sp.GetRequiredService<ServiceBusClient>(), "flashdrop-events"));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderReadRepository, OrderReadRepository>();
builder.Services.AddCqrs(Assembly.GetAssembly(typeof(PlaceOrderCommand))!);
builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

// This is the endpoint API Management throttles during the spike -
// pure translation, no business logic here.
app.MapPost("/orders", async (PlaceOrderRequest req, IDispatcher dispatcher, CancellationToken ct) =>
{
    var orderId = await dispatcher.Send(new PlaceOrderCommand(req.CustomerId, req.ProductId, req.Quantity), ct);
    return Results.Accepted($"/orders/{orderId}", new { orderId, status = "Pending" });
});

app.MapGet("/orders/{id:guid}", async (Guid id, IDispatcher dispatcher, CancellationToken ct) =>
{
    var dto = await dispatcher.Send(new GetOrderByIdQuery(id), ct);
    return dto is null ? Results.NotFound() : Results.Ok(dto);
});

app.MapGet("/customers/{customerId:guid}/orders", async (Guid customerId, IDispatcher dispatcher, CancellationToken ct) =>
    await dispatcher.Send(new GetOrdersByCustomerQuery(customerId), ct));

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();

record PlaceOrderRequest(Guid CustomerId, Guid ProductId, int Quantity);
