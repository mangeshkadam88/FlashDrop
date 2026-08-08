namespace FlashDrop.OrderService.Domain;

public enum OrderStatus { Pending, Confirmed, Failed }

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid CustomerId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public DateTime PlacedAtUtc { get; private set; }

    private Order() { } // EF Core

    public static Order Create(Guid customerId, Guid productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        return new Order
        {
            CustomerId = customerId,
            ProductId = productId,
            Quantity = quantity,
            PlacedAtUtc = DateTime.UtcNow
        };
    }

    public void Confirm() => Status = OrderStatus.Confirmed;
    public void Fail() => Status = OrderStatus.Failed;
}
