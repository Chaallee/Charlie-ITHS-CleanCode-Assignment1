namespace CrmApp;

public static class Pagination
{
    public const int PageSize = 10;

    public static List<T> GetPage<T>(IEnumerable<T> items, int page) => throw new NotImplementedException();

    public static bool HasNextPage(int itemCount, int page) => throw new NotImplementedException();
}
