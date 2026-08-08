using Microsoft.EntityFrameworkCore;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Infrastructure.Persistence;

public class DropRepository(CatalogDbContext db) : IDropRepository
{
    public Task AddAsync(Drop drop, CancellationToken ct = default)
    {
        db.Drops.Add(drop);
        return Task.CompletedTask;
    }

    public Task<Drop?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Drops.FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
