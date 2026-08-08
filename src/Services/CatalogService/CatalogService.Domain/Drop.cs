namespace FlashDrop.CatalogService.Domain;

// A limited-inventory release event tied to a Product - e.g.
// "Air Max Retro drops Friday 6pm, 50 pairs". TotalUnits here is the
// catalog-facing figure shown to shoppers; InventoryService owns the
// authoritative, concurrency-safe count separately - Catalog doesn't
// (and shouldn't) know about reservations at all.
public class Drop
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTime StartsAtUtc { get; private set; }
    public int TotalUnits { get; private set; }

    private Drop() { } // EF Core

    public Drop(Guid productId, DateTime startsAtUtc, int totalUnits)
    {
        if (totalUnits <= 0)
            throw new ArgumentException("A drop needs at least one unit.", nameof(totalUnits));

        Id = Guid.NewGuid();
        ProductId = productId;
        StartsAtUtc = startsAtUtc;
        TotalUnits = totalUnits;
    }

    public bool IsLive(DateTime nowUtc) => nowUtc >= StartsAtUtc;
}
