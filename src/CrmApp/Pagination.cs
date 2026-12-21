namespace CrmApp;

public static class Pagination
{
    public const int PageSize = 10;

    public static List<T> GetPage<T>(IEnumerable<T> items, int page) =>
        items.Skip(page * PageSize).Take(PageSize).ToList();

    public static bool HasNextPage(int itemCount, int page) => (page + 1) * PageSize < itemCount;
}
