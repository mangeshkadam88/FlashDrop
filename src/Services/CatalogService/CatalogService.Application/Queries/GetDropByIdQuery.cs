using FlashDrop.Cqrs.Abstractions;
using FlashDrop.CatalogService.Application.Interfaces;

namespace FlashDrop.CatalogService.Application.Queries;

public record GetDropByIdQuery(Guid DropId) : IQuery<UpcomingDropDto?>;

public class GetDropByIdHandler(ICatalogReadRepository readRepo) : IQueryHandler<GetDropByIdQuery, UpcomingDropDto?>
{
    public Task<UpcomingDropDto?> Handle(GetDropByIdQuery query, CancellationToken ct = default) =>
        readRepo.GetDropByIdAsync(query.DropId, ct);
}
