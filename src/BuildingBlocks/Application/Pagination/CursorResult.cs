namespace BuildingBlocks.Application.Pagination;

public record CursorResult<T, TCursor>(IReadOnlyList<T> Items, TCursor? NextCursor)
    where TCursor : struct
{
    public static CursorResult<T, TCursor> FromOverfetch(
        IReadOnlyList<T> rows,
        int pageSize,
        Func<T, TCursor> cursorSelector)
    {
        var (items, hasMore) = Overfetch.Trim(rows, pageSize);
        TCursor? next = hasMore ? cursorSelector(items[^1]) : null;

        return new CursorResult<T, TCursor>(items, next);
    }
}