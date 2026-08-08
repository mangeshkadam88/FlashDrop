using Microsoft.EntityFrameworkCore;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Application.Queries;

namespace FlashDrop.CatalogService.Infrastructure.Persistence;

// Read side: a plain LINQ join projected straight to the DTO the query
// asked for. No tracking, no loading Product/Drop as separate aggregates -
// this is the concrete payoff of splitting IProductRepository/IDropRepository
// (write) from ICatalogReadRepository (read) at the interface level.
public class CatalogReadRepository(CatalogDbContext db) : ICatalogReadRepository
{
    public Task<IReadOnlyList<UpcomingDropDto>> GetUpcomingDropsAsync(CancellationToken ct = default) =>
        Project(db.Drops.AsNoTracking().OrderBy(d => d.StartsAtUtc)).ToListAsync(ct)
            .ContinueWith(t => (IReadOnlyList<UpcomingDropDto>)t.Result, ct);

    public Task<UpcomingDropDto?> GetDropByIdAsync(Guid dropId, CancellationToken ct = default) =>
        Project(db.Drops.AsNoTracking().Where(d => d.Id == dropId)).FirstOrDefaultAsync(ct);

    private IQueryable<UpcomingDropDto> Project(IQueryable<Domain.Drop> drops) =>
        from drop in drops
        join product in db.Products.AsNoTracking() on drop.ProductId equals product.Id
        select new UpcomingDropDto(drop.Id, product.Id, product.Name, product.ImageUrl, product.Price, drop.StartsAtUtc, drop.TotalUnits);
}
