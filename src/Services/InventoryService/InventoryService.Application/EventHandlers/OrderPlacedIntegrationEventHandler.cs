using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.InventoryService.Application.Commands;

namespace FlashDrop.InventoryService.Application.EventHandlers;

// Called by the ReservationWorker Function after dequeuing an
// OrderPlaced message from Service Bus. Translates the integration
// event into a command and sends it through the same dispatcher the
// sync API uses - one code path for the actual reservation logic.
public class OrderPlacedIntegrationEventHandler(IDispatcher dispatcher)
    : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
{
    public Task Handle(OrderPlacedIntegrationEvent @event, CancellationToken ct = default) =>
        dispatcher.Send(new ReserveStockCommand(@event.OrderId, @event.ProductId, @event.Quantity), ct);
}
