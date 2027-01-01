using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Abstractions.Results;
using Orders.Domain;

namespace Orders.Application.Orders.Queries;

public sealed record OrderDetailQuery(Guid Id) : IRequest<Result<OrderDetailDto>>;

public class OrderDetailDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public int VendorCode { get; set; }
    public string VendorDisplayName { get; set; } = null!;
    public OrderStepStatus StepStatus { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<OrderDetailItemDto> Items { get; set; } = [];
}

public class OrderDetailItemDto
{
    public long ProductCode { get; set; }
    public string ProductTitle { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int? AvailableQuantity { get; set; }
}