using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Application.Interfaces;

public interface IDropRepository
{
    Task AddAsync(Drop drop, CancellationToken ct = default);
    Task<Drop?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
