using FlashDrop.EventBus.Abstractions;

namespace FlashDrop.IntegrationEvents.Contracts;

// Published by OrderService when a shopper submits a buy request.
// Consumed by the ReservationWorker Function to attempt a stock hold.
public record OrderPlacedIntegrationEvent : IntegrationEvent
{
    public required Guid OrderId { get; init; }
    public required Guid ProductId { get; init; }
    public required int Quantity { get; init; }
    public required Guid CustomerId { get; init; }
}
