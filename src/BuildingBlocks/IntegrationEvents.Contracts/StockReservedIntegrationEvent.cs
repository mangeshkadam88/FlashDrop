using FlashDrop.EventBus.Abstractions;

namespace FlashDrop.IntegrationEvents.Contracts;

// Published by InventoryService once a reservation succeeds.
// Consumed by OrderService to confirm the order, and by the
// SignalR broadcaster to push a live stock-count update.
public record StockReservedIntegrationEvent : IntegrationEvent
{
    public required Guid OrderId { get; init; }
    public required Guid ProductId { get; init; }
    public required int RemainingStock { get; init; }
}
