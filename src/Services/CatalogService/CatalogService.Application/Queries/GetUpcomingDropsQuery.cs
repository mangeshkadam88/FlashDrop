using FlashDrop.Cqrs.Abstractions;
using FlashDrop.CatalogService.Application.Interfaces;

namespace FlashDrop.CatalogService.Application.Queries;

// Read-side DTO - a join projection built for exactly what the shopper
// UI needs (product name/image alongside the drop window), not the two
// separate aggregates a write-side load would give you.
public record UpcomingDropDto(Guid DropId, Guid ProductId, string ProductName, string ImageUrl, decimal Price, DateTime StartsAtUtc, int TotalUnits);

public record GetUpcomingDropsQuery : IQuery<IReadOnlyList<UpcomingDropDto>>;

public class GetUpcomingDropsHandler(ICatalogReadRepository readRepo)
    : IQueryHandler<GetUpcomingDropsQuery, IReadOnlyList<UpcomingDropDto>>
{
    public Task<IReadOnlyList<UpcomingDropDto>> Handle(GetUpcomingDropsQuery query, CancellationToken ct = default) =>
        readRepo.GetUpcomingDropsAsync(ct);
}
