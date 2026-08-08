namespace FlashDrop.InventoryService.Domain;

// Aggregate root. All oversell-prevention logic lives HERE, not in a
// service or a SQL trigger, so it's tested once and can't be bypassed.
public class StockItem
{
    public Guid ProductId { get; private set; }
    public int TotalStock { get; private set; }
    public int Reserved { get; private set; }
    public int Available => TotalStock - Reserved;

    // EF Core concurrency token (SQL Server 'rowversion'). This is what
    // actually stops two simultaneous requests from both succeeding
    // against the last unit of stock - see StockItemRepository.
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private StockItem() { } // EF Core

    public StockItem(Guid productId, int totalStock)
    {
        ProductId = productId;
        TotalStock = totalStock;
    }

    public ReservationResult TryReserve(int quantity)
    {
        if (quantity <= 0)
            return ReservationResult.Failed("Quantity must be positive.");

        if (Available < quantity)
            return ReservationResult.Failed("Sold out.");

        Reserved += quantity;
        return ReservationResult.Succeeded(Available);
    }

    public void Release(int quantity)
    {
        Reserved = Math.Max(0, Reserved - quantity);
    }
}

public record ReservationResult(bool Success, int RemainingStock, string? FailureReason)
{
    public static ReservationResult Succeeded(int remaining) => new(true, remaining, null);
    public static ReservationResult Failed(string reason) => new(false, 0, reason);
}
