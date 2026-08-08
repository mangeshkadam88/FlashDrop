using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using FlashDrop.Cqrs.Abstractions;
using FlashDrop.InventoryService.Application.Commands;

namespace FlashDrop.ReservationWorker;

// Gives sold-out stock back to the pool if a shopper reserves but
// abandons checkout - runs every minute regardless of load.
public class ReleaseExpiredReservationsFunction(IDispatcher dispatcher, ILogger<ReleaseExpiredReservationsFunction> logger)
{
    [Function(nameof(ReleaseExpiredReservationsFunction))]
    public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo timer, CancellationToken ct)
    {
        var released = await dispatcher.Send(new ReleaseExpiredReservationsCommand(), ct);
        if (released > 0)
            logger.LogInformation("Released {Count} expired reservations", released);
    }
}
