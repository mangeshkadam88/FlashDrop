using FlashDrop.CatalogService.Application.Queries;

namespace FlashDrop.CatalogService.Application.Interfaces;

// Read side, joined and projected for exactly what the shopper UI needs -
// separate from IProductRepository/IDropRepository, which exist purely
// to load aggregates for the write side.
public interface ICatalogReadRepository
{
    Task<IReadOnlyList<UpcomingDropDto>> GetUpcomingDropsAsync(CancellationToken ct = default);
    Task<UpcomingDropDto?> GetDropByIdAsync(Guid dropId, CancellationToken ct = default);
}
