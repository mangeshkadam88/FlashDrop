using FlashDrop.OrderService.Application.Queries;

namespace FlashDrop.OrderService.Application.Interfaces;

public interface IOrderReadRepository
{
    Task<IReadOnlyList<OrderSummaryDto>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default);
}
