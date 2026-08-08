using Microsoft.EntityFrameworkCore;
using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Infrastructure.Persistence;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Drop> Drops => Set<Drop>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.Price).HasColumnType("decimal(10,2)");
        });

        b.Entity<Drop>(e =>
        {
            e.HasKey(d => d.Id);
            // No EF navigation/FK constraint deliberately - Drop just
            // holds a ProductId. Keeping this a soft reference (rather
            // than a full nav property) keeps Product and Drop
            // independently loadable, which matters once CatalogReadRepository
            // needs to join them for a query without pulling in
            // write-side aggregate-loading behavior.
            e.HasIndex(d => d.StartsAtUtc);
            e.HasIndex(d => d.ProductId);
        });
    }
}
