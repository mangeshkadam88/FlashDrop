using FlashDrop.Cqrs.Abstractions;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Domain;

namespace FlashDrop.OrderService.Application.Queries;

public record OrderStatusDto(Guid OrderId, OrderStatus Status);

public record GetOrderByIdQuery(Guid OrderId) : IQuery<OrderStatusDto?>;

public class GetOrderByIdHandler(IOrderRepository repo) : IQueryHandler<GetOrderByIdQuery, OrderStatusDto?>
{
    public async Task<OrderStatusDto?> Handle(GetOrderByIdQuery query, CancellationToken ct = default)
    {
        var order = await repo.GetByIdAsync(query.OrderId, ct);
        return order is null ? null : new OrderStatusDto(order.Id, order.Status);
    }
}
