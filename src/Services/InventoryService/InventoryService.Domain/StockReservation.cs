namespace FlashDrop.InventoryService.Domain;

// Tracks an individual hold so the timer-triggered Function knows what
// to release if the order isn't confirmed within the hold window.
public class StockReservation
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public bool Confirmed { get; private set; }

    private StockReservation() { } // EF Core

    public StockReservation(Guid orderId, Guid productId, int quantity, TimeSpan holdDuration)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        ExpiresAtUtc = DateTime.UtcNow.Add(holdDuration);
    }

    public bool IsExpired(DateTime nowUtc) => !Confirmed && nowUtc >= ExpiresAtUtc;

    public void Confirm() => Confirmed = true;
}
