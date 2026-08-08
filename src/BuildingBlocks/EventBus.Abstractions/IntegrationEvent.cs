namespace FlashDrop.EventBus.Abstractions;

// Base type for every integration event published across microservices.
// Keep this immutable and free of any domain/business logic - it is a
// wire contract, not a behavior.
public abstract record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}
