using BuildingBlocks.Application.Pagination;
using Orders.Application.Orders.Queries;
using Orders.Domain;

namespace Orders.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    Task<PagedResult<Order>> GetByFilterAsync(OrderPageFilter filter, CancellationToken ct = default);
    Task<Order?> GetOrderWithItemsByIdAsync(Guid id, CancellationToken ct = default);
}
