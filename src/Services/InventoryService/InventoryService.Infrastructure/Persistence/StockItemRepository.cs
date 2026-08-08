using Microsoft.EntityFrameworkCore;
using FlashDrop.InventoryService.Application.Commands;
using FlashDrop.InventoryService.Application.Interfaces;
using FlashDrop.InventoryService.Application.Queries;
using FlashDrop.InventoryService.Domain;

namespace FlashDrop.InventoryService.Infrastructure.Persistence;

// Implements BOTH the write-side and read-side interfaces here for
// simplicity in this demo. In a system with heavier read traffic, split
// these into separate classes (or point the read side at Dapper/a Redis
// cache/a replica) without Application ever knowing - that's the whole
// point of IStockReadRepository being its own interface.
public class StockItemRepository(InventoryDbContext db) : IStockItemRepository, IStockReadRepository
{
    public Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken ct = default) =>
        db.StockItems.FirstOrDefaultAsync(s => s.ProductId == productId, ct);

    public Task AddReservationAsync(StockReservation reservation, CancellationToken ct = default)
    {
        db.Reservations.Add(reservation);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<StockReservation>> GetExpiredReservationsAsync(DateTime nowUtc, CancellationToken ct = default) =>
        db.Reservations
          .Where(r => !r.Confirmed && r.ExpiresAtUtc <= nowUtc)
          .Cast<StockReservation>()
          .ToListAsync(ct)
          .ContinueWith(t => (IReadOnlyList<StockReservation>)t.Result, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Translate the EF-specific exception into the Application-layer
            // marker so ReserveStockHandler's retry loop never has to
            // reference EF Core - keeps that dependency confined here.
            db.ChangeTracker.Clear();
            throw new DbUpdateConcurrencyExceptionMarker();
        }
    }

    // Read side: a plain projection with no tracking, no aggregate
    // hydration - exactly what the query needs and nothing more.
    public Task<StockAvailabilityDto?> GetAvailabilityAsync(Guid productId, CancellationToken ct = default) =>
        db.StockItems
          .AsNoTracking()
          .Where(s => s.ProductId == productId)
          .Select(s => new StockAvailabilityDto(s.ProductId, s.Available, s.TotalStock))
          .FirstOrDefaultAsync(ct);
}
