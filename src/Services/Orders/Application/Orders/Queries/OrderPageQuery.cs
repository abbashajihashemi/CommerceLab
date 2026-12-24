using Application.Abstractions.Messaging;
using Application.Abstractions.Results;
using Application.Pagination;
using Orders.Domain;

namespace Orders.Application.Orders.Queries;

public sealed record OrderPageQuery(OrderPageFilter Filter) : IRequest<Result<PagedResult<OrderDto>>>;

public record OrderPageFilter(
    int? VendorCode,
    decimal? MinTotal,
    decimal? MaxTotal
) : PageFilter;

public record OrderDto(
    Guid Id,
    string Code,
    int VendorCode,
    string VendorDisplayName,
    OrderStepStatus StepStatus,
    decimal TotalAmount,
    decimal DiscountAmount,
    DateTime CreatedAt
);