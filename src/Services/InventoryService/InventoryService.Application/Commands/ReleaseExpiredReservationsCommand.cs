using FlashDrop.Cqrs.Abstractions;
using FlashDrop.InventoryService.Application.Interfaces;

namespace FlashDrop.InventoryService.Application.Commands;

// Invoked by the timer-triggered Function every minute. This is what
// gives sold-out stock back if a shopper reserves but never pays.
public record ReleaseExpiredReservationsCommand : ICommand<int>;

public class ReleaseExpiredReservationsHandler(IStockItemRepository repo)
    : ICommandHandler<ReleaseExpiredReservationsCommand, int>
{
    public async Task<int> Handle(ReleaseExpiredReservationsCommand command, CancellationToken ct = default)
    {
        var expired = await repo.GetExpiredReservationsAsync(DateTime.UtcNow, ct);

        foreach (var reservation in expired)
        {
            var stockItem = await repo.GetByProductIdAsync(reservation.ProductId, ct);
            stockItem?.Release(reservation.Quantity);
        }

        await repo.SaveChangesAsync(ct);
        return expired.Count;
    }
}
