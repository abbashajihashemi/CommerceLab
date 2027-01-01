using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Abstractions.Results;
using BuildingBlocks.Application.Pagination;
using Microsoft.Extensions.Logging;
using Orders.Application.Abstractions.Persistence;

namespace Orders.Application.Orders.Queries;

public class OrderPageHandler(
    IOrderRepository orderRepository,
    ILogger<OrderPageHandler> logger
) : IHandler<OrderPageQuery, Result<PagedResult<OrderDto>>>
{
    public async Task<Result<PagedResult<OrderDto>>> HandleAsync(OrderPageQuery request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request.Filter);

        var data = await orderRepository.GetByFilterAsync(request.Filter, ct);
        logger.LogInformation("OrderPageQuery data fetched successfully, count {count}", data.Items.Count());

        var mapData = data.Map(x => x.ToOrderDto());
        logger.LogInformation("OrderPageQuery mapped successfully");

        return Result<PagedResult<OrderDto>>.Success(mapData);
    }
}