namespace FlashDrop.EventBus.Abstractions;

// Application layers depend only on this interface. Infrastructure
// decides whether it's backed by Azure Service Bus, RabbitMQ, etc.
public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IntegrationEvent;
}
