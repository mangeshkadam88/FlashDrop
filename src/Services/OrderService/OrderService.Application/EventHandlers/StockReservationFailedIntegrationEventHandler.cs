using FlashDrop.EventBus.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.OrderService.Application.Interfaces;

namespace FlashDrop.OrderService.Application.EventHandlers;

public class StockReservationFailedIntegrationEventHandler(IOrderRepository repo) : IIntegrationEventHandler<StockReservationFailedIntegrationEvent>
{
    public async Task Handle(StockReservationFailedIntegrationEvent @event, CancellationToken ct = default)
    {
        var order = await repo.GetByIdAsync(@event.OrderId, ct);
        order?.Fail();
        await repo.SaveChangesAsync(ct);
    }
}
