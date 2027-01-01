using BuildingBlocks.Application.Pagination;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Pagination;

public static class QueryablePaginationExtensions
{
    public static async Task<PagedResult<T>> ToPageResultAsync<T>(this IQueryable<T> query,
        PageFilter filter,
        CancellationToken ct)
    {
        var totalCount = await query.CountAsync(ct);

        var items = filter.Skip < totalCount
            ? await query.Skip(filter.Skip).Take(filter.PageSize).ToListAsync(ct)
            : [];

        return new PagedResult<T>(items, filter.Page, filter.PageSize, totalCount);
    }
}
