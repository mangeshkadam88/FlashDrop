using Microsoft.EntityFrameworkCore;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Application.Queries;

namespace FlashDrop.OrderService.Infrastructure.Persistence;

public class OrderReadRepository(OrderDbContext db) : IOrderReadRepository
{
    public Task<IReadOnlyList<OrderSummaryDto>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        db.Orders.AsNoTracking()
          .Where(o => o.CustomerId == customerId)
          .OrderByDescending(o => o.PlacedAtUtc)
          .Select(o => new OrderSummaryDto(o.Id, o.ProductId, o.Quantity, o.Status, o.PlacedAtUtc))
          .ToListAsync(ct)
          .ContinueWith(t => (IReadOnlyList<OrderSummaryDto>)t.Result, ct);
}
