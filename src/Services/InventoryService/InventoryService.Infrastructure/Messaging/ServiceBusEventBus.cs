using System.Text.Json;
using Azure.Messaging.ServiceBus;
using FlashDrop.EventBus.Abstractions;

namespace FlashDrop.InventoryService.Infrastructure.Messaging;

// The only place InventoryService knows it's talking to Azure Service
// Bus specifically. Swap this for a different IEventBus implementation
// and nothing in Application/Domain changes.
public class ServiceBusEventBus(ServiceBusClient client, string topicName) : IEventBus
{
    public async Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : IntegrationEvent
    {
        var sender = client.CreateSender(topicName);
        var message = new ServiceBusMessage(JsonSerializer.Serialize(@event))
        {
            Subject = typeof(T).Name,
            ContentType = "application/json"
        };
        await sender.SendMessageAsync(message, ct);
    }
}
