using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
