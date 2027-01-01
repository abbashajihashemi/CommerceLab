namespace BuildingBlocks.Application.Pagination;

public static class EnumerablePaginationExtensions
{
    public static PagedResult<T> ToPagedResult<T>(this IEnumerable<T> rows, PageFilter page)
    {
        var list  = rows.ToList();
        var items = list.Skip(page.Skip).Take(page.PageSize).ToList();
        return new PagedResult<T>(items, page.Page, page.PageSize, list.Count);
    }
}
