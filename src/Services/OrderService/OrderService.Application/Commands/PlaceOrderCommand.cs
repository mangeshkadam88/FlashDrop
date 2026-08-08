using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Domain;

namespace FlashDrop.OrderService.Application.Commands;

public record PlaceOrderCommand(Guid CustomerId, Guid ProductId, int Quantity) : ICommand<Guid>;

// Deliberately does NOT call InventoryService synchronously. It writes
// the order as Pending and publishes an event - reservation happens
// asynchronously via the ReservationWorker Function, keeping this
// endpoint responsive during a spike regardless of Inventory's load.
public class PlaceOrderHandler(IOrderRepository repo, IEventBus eventBus)
    : ICommandHandler<PlaceOrderCommand, Guid>
{
    public async Task<Guid> Handle(PlaceOrderCommand cmd, CancellationToken ct = default)
    {
        var order = Order.Create(cmd.CustomerId, cmd.ProductId, cmd.Quantity);
        await repo.AddAsync(order, ct);
        await repo.SaveChangesAsync(ct);

        await eventBus.PublishAsync(new OrderPlacedIntegrationEvent
        {
            OrderId = order.Id,
            ProductId = cmd.ProductId,
            Quantity = cmd.Quantity,
            CustomerId = cmd.CustomerId
        }, ct);

        return order.Id;
    }
}
