using Microsoft.EntityFrameworkCore;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Infrastructure.Persistence;

public class ProductRepository(CatalogDbContext db) : IProductRepository
{
    public Task AddAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Add(product);
        return Task.CompletedTask;
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
