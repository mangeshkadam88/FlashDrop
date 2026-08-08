using FlashDrop.Cqrs.Abstractions;
using FlashDrop.OrderService.Application.Interfaces;
using FlashDrop.OrderService.Domain;

namespace FlashDrop.OrderService.Application.Queries;

// The checkout confirmation / order-history view - a shopper checking
// "did my flash-sale order go through" after the drop.
public record OrderSummaryDto(Guid OrderId, Guid ProductId, int Quantity, OrderStatus Status, DateTime PlacedAtUtc);

public record GetOrdersByCustomerQuery(Guid CustomerId) : IQuery<IReadOnlyList<OrderSummaryDto>>;

public class GetOrdersByCustomerHandler(IOrderReadRepository readRepo)
    : IQueryHandler<GetOrdersByCustomerQuery, IReadOnlyList<OrderSummaryDto>>
{
    public Task<IReadOnlyList<OrderSummaryDto>> Handle(GetOrdersByCustomerQuery query, CancellationToken ct = default) =>
        readRepo.GetByCustomerAsync(query.CustomerId, ct);
}
