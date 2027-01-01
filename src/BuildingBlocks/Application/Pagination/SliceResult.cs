namespace BuildingBlocks.Application.Pagination;

public sealed record SliceResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, bool HasNextPage)
{
    public static SliceResult<T> FromOverfetch(IReadOnlyList<T> rows, PageFilter filter)
    {
        var (items, hasMore) = Overfetch.Trim(rows, filter.PageSize);
        return new SliceResult<T>(items, filter.Page, filter.PageSize, hasMore);
    }
}
