using FlashDrop.InventoryService.Application.Queries;
using FlashDrop.InventoryService.Domain;

namespace FlashDrop.InventoryService.Application.Interfaces;

// Write-side repository - Application/Domain only know this interface.
// EF Core is an Infrastructure implementation detail behind it.
public interface IStockItemRepository
{
    Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task AddReservationAsync(StockReservation reservation, CancellationToken ct = default);
    Task<IReadOnlyList<StockReservation>> GetExpiredReservationsAsync(DateTime nowUtc, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

// Separate, narrower interface for the read side - per GetStockAvailabilityQuery,
// this can be backed by a lightweight projection (raw SQL/Dapper, or a Redis
// cache) instead of loading the full StockItem aggregate. That's the actual
// payoff of CQRS: writes go through the aggregate's business rules, reads
// skip straight to whatever's fastest to query.
public interface IStockReadRepository
{
    Task<StockAvailabilityDto?> GetAvailabilityAsync(Guid productId, CancellationToken ct = default);
}
