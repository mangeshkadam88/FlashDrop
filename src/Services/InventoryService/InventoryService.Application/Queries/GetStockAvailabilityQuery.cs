using FlashDrop.Cqrs.Abstractions;
using FlashDrop.InventoryService.Application.Interfaces;

namespace FlashDrop.InventoryService.Application.Queries;

// Read-side DTO - deliberately NOT the StockItem domain entity. The
// query only returns what a UI/gateway consumer needs, so the read
// path can evolve (add fields, project differently, swap to a cache)
// without touching the write-side aggregate at all.
public record StockAvailabilityDto(Guid ProductId, int Available, int TotalStock);

public record GetStockAvailabilityQuery(Guid ProductId) : IQuery<StockAvailabilityDto?>;

public class GetStockAvailabilityHandler(IStockReadRepository readRepo)
    : IQueryHandler<GetStockAvailabilityQuery, StockAvailabilityDto?>
{
    public Task<StockAvailabilityDto?> Handle(GetStockAvailabilityQuery query, CancellationToken ct = default) =>
        readRepo.GetAvailabilityAsync(query.ProductId, ct);
}
