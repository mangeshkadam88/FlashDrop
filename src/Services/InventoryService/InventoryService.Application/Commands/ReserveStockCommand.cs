using FlashDrop.Cqrs.Abstractions;
using FlashDrop.EventBus.Abstractions;
using FlashDrop.IntegrationEvents.Contracts;
using FlashDrop.InventoryService.Application.Interfaces;
using FlashDrop.InventoryService.Domain;

namespace FlashDrop.InventoryService.Application.Commands;

// A command carries intent to change state and nothing else -
// no query logic, no formatting for a UI. Implements ICommand<T> so
// the dispatcher can route it to exactly one handler below.
public record ReserveStockCommand(Guid OrderId, Guid ProductId, int Quantity) : ICommand<ReservationResult>;

// Called either from InventoryService.Api directly (sync HTTP, demo/manual
// testing) or from the ReservationWorker Function (async, off the
// OrderPlaced queue) - both go through the same IDispatcher.Send(), so
// this handler has exactly one implementation regardless of transport.
public class ReserveStockHandler(IStockItemRepository repo, IEventBus eventBus)
    : ICommandHandler<ReserveStockCommand, ReservationResult>
{
    private static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(10);
    private const int MaxConcurrencyRetries = 3;

    public async Task<ReservationResult> Handle(ReserveStockCommand cmd, CancellationToken ct = default)
    {
        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            var stockItem = await repo.GetByProductIdAsync(cmd.ProductId, ct);
            if (stockItem is null)
                return ReservationResult.Failed("Product not found.");

            var result = stockItem.TryReserve(cmd.Quantity);

            if (!result.Success)
            {
                await eventBus.PublishAsync(new StockReservationFailedIntegrationEvent
                {
                    OrderId = cmd.OrderId,
                    ProductId = cmd.ProductId,
                    Reason = result.FailureReason ?? "Unknown"
                }, ct);
                return result;
            }

            await repo.AddReservationAsync(
                new StockReservation(cmd.OrderId, cmd.ProductId, cmd.Quantity, HoldDuration), ct);

            try
            {
                // rowversion mismatch (another shopper reserved the same
                // row concurrently) throws here - retry a few times with
                // a fresh read before giving up, rather than failing a
                // shopper who legitimately still had stock available.
                await repo.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyExceptionMarker)
            {
                if (attempt == MaxConcurrencyRetries)
                    return ReservationResult.Failed("Could not reserve stock under contention - please retry.");
                continue;
            }

            await eventBus.PublishAsync(new StockReservedIntegrationEvent
            {
                OrderId = cmd.OrderId,
                ProductId = cmd.ProductId,
                RemainingStock = result.RemainingStock
            }, ct);

            return result;
        }

        return ReservationResult.Failed("Unexpected retry exhaustion.");
    }
}

// Application layer can't reference EF Core directly (Infrastructure-only
// dependency), so Infrastructure's repository implementation catches the
// real DbUpdateConcurrencyException and rethrows this marker type instead.
// Keeps the retry policy in Application while the EF-specific exception
// type stays confined to Infrastructure.
public class DbUpdateConcurrencyExceptionMarker : Exception;
