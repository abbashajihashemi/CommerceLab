using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Application.Exceptions;
using Microsoft.Extensions.Logging;
using Orders.Application.Inventories;

namespace Orders.Infrastructure.Clients.Inventories;

public class InventoryClient(
    HttpClient httpClient,
    ILogger<InventoryClient> logger
) : IInventoryClient
{
    public async Task<IReadOnlyList<ProductStockResponse>> GetStockAsync(
        int vendorCode,
        IEnumerable<long> productCodes,
        CancellationToken ct = default)
    {
        var codes = productCodes.Distinct().ToArray();
        if (codes.Length == 0)
        {
            logger.LogWarning("Stock inquiry with invalid empty productCodes for vendorCode {vendorCode}", vendorCode);
            return [];
        }

        logger.LogInformation("Stock inquiry sending filter for vendor with code {VendorCode}", vendorCode);
        var response = await TryExecuteQueryAsync(vendorCode, codes, ct);

        return response?.Data ?? [];
    }

    private async Task<StockQueryResponse?> TryExecuteQueryAsync(
        int vendorCode,
        long[] productCodes,
        CancellationToken ct = default)
    {
        var body = new StockQueryRequest(productCodes);
        var route = $"api/v1/vendors/{vendorCode}/stock/products";

        try
        {
            using var response = await httpClient.PostAsJsonAsync(route, body, ct);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<StockQueryResponse>(JsonOptions, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException e)
        {
            logger.LogError(e, "Inventory connection failed, please check your configuration. VendorCode {vendorCode}", vendorCode);
            throw new InfrastructureException("Inventory service connection failed.", e);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unexpected error. VendorCode {vendorCode}", vendorCode);
            throw new InfrastructureException("Unexpected inventory service error.", e);
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private sealed record StockQueryRequest(IReadOnlyCollection<long> ProductCodes);

    private sealed record StockQueryResponse(IReadOnlyList<ProductStockResponse> Data);
}