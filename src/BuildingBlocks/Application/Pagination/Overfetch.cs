namespace BuildingBlocks.Application.Pagination;

internal static class Overfetch
{
    public static (IReadOnlyList<T> Items, bool HasMore) Trim<T>(IReadOnlyList<T> rows, int size)
        => rows.Count > size ? ([.. rows.Take(size)], true) : (rows, false);
}
