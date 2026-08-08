using Microsoft.EntityFrameworkCore;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Domain;

namespace FlashDrop.OrderService.Infrastructure.Persistence;

public class OrderRepository(OrderDbContext db) : IOrderRepository
{
    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Add(order);
        return Task.CompletedTask;
    }

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
