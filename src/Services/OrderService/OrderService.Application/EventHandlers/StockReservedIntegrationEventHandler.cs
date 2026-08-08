using FlashDrop.EventBus.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.OrderService.Application.Interfaces;

namespace FlashDrop.OrderService.Application.EventHandlers;

public class StockReservedIntegrationEventHandler(IOrderRepository repo) : IIntegrationEventHandler<StockReservedIntegrationEvent>
{
    public async Task Handle(StockReservedIntegrationEvent @event, CancellationToken ct = default)
    {
        var order = await repo.GetByIdAsync(@event.OrderId, ct);
        order?.Confirm();
        await repo.SaveChangesAsync(ct);
    }
}
