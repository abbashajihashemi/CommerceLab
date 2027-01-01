using BuildingBlocks.Application.DependencyInjection;
using Orders.Application.Orders.Queries;
using Orders.Infrastructure.DependencyInjection;

return await ApiHost.RunAsync(args, "Orders.Api", builder =>
{
    builder.Services.AddApplicationServices(typeof(OrderDetailHandler).Assembly);
    builder.Services.AddInfrastructure(builder.Configuration);
});
