using FlashDrop.EventBus.Abstractions;

namespace FlashDrop.IntegrationEvents.Contracts;

// Published when a reservation fails (sold out). OrderService
// listens for this to cancel the order instead of leaving it pending.
public record StockReservationFailedIntegrationEvent : IntegrationEvent
{
    public required Guid OrderId { get; init; }
    public required Guid ProductId { get; init; }
    public required string Reason { get; init; }
}
