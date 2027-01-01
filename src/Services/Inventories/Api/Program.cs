using BuildingBlocks.AspNet.Extensions;
using Inventories.Api.Applications;

return await ApiHost.RunAsync(args, "Inventories.Api", builder =>
    builder.Services.AddSingleton<IVendorStockService, InMemoryVendorStockService>());

