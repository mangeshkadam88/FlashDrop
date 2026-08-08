using Microsoft.EntityFrameworkCore;
using FlashDrop.InventoryService.Domain;

namespace FlashDrop.InventoryService.Infrastructure.Persistence;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockReservation> Reservations => Set<StockReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StockItem>(e =>
        {
            e.HasKey(s => s.ProductId);
            // rowversion is what makes SaveChangesAsync throw
            // DbUpdateConcurrencyException on a lost race - the
            // mechanism that stops overselling under concurrent load.
            e.Property(s => s.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<StockReservation>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => new { r.Confirmed, r.ExpiresAtUtc });
        });
    }
}
