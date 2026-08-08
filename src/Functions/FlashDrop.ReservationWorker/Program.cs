using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Azure.Messaging.ServiceBus;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.InventoryService.Application.Commands;
using FlashDrop.InventoryService.Application.Interfaces;
using FlashDrop.InventoryService.Infrastructure.Messaging;
using FlashDrop.InventoryService.Infrastructure.Persistence;

// Classic HostBuilder pattern - the right choice here because this app
// has NO HTTP-triggered functions (only ServiceBusTrigger + TimerTrigger).
// FunctionsApplication.CreateBuilder()/ConfigureFunctionsWebApplication()
// is for HTTP-triggered functions that need ASP.NET Core request/response
// integration - using it without that scenario is what causes
// "FunctionsApplication is inaccessible due to its protection level".
var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults(worker =>
    {
        worker.Services.AddApplicationInsightsTelemetryWorkerService();
    })
    .ConfigureServices(services =>
    {
        // Same composition pattern as InventoryService.Api, same AddCqrs
        // scan over the same Application assembly - this Function is
        // just a different entry point (queue + timer instead of HTTP)
        // into identical command/query handlers.
        services.AddDbContext<InventoryDbContext>(opt =>
            opt.UseSqlServer(Environment.GetEnvironmentVariable("InventoryDbConnectionString")));

        services.AddSingleton(_ =>
            new ServiceBusClient(Environment.GetEnvironmentVariable("ServiceBusConnectionString")));
        services.AddScoped<IEventBus>(sp =>
            new ServiceBusEventBus(sp.GetRequiredService<ServiceBusClient>(), "flashdrop-events"));

        services.AddScoped<IStockItemRepository, StockItemRepository>();
        services.AddScoped<IStockReadRepository, StockItemRepository>();
        services.AddCqrs(Assembly.GetAssembly(typeof(ReserveStockCommand))!);
    })
    .Build();

host.Run();
