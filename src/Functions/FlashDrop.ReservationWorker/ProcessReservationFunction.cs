using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.InventoryService.Application.Commands;

namespace FlashDrop.ReservationWorker;

// THE burst absorber. Under a traffic spike, OrderService just drops
// OrderPlaced messages on the queue as fast as they arrive and returns
// immediately - it's Service Bus that buffers the backlog, and this
// Function (which Azure autoscales based on queue length) drains it at
// whatever rate the database can safely sustain.
public class ProcessReservationFunction(IDispatcher dispatcher, ILogger<ProcessReservationFunction> logger)
{
    [Function(nameof(ProcessReservationFunction))]
    public async Task Run(
        [ServiceBusTrigger("flashdrop-events", "orderplaced-subscription", Connection = "ServiceBusConnectionString")]
        string messageBody,
        CancellationToken ct)
    {
        var @event = JsonSerializer.Deserialize<OrderPlacedIntegrationEvent>(messageBody)
            ?? throw new InvalidOperationException("Could not deserialize OrderPlacedIntegrationEvent.");

        var result = await dispatcher.Send(
            new ReserveStockCommand(@event.OrderId, @event.ProductId, @event.Quantity), ct);

        logger.LogInformation("Order {OrderId}: reservation {Outcome}",
            @event.OrderId, result.Success ? "succeeded" : $"failed ({result.FailureReason})");
    }
}
