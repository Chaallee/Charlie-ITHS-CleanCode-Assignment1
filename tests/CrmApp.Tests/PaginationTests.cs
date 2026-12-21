using CrmApp;

namespace CrmApp.Tests;

public class PaginationTests
{
    private static List<int> Items(int count) => Enumerable.Range(1, count).ToList();

    [Fact]
    public void First_page_shows_ten_items()
    {
        Assert.Equal(Items(10), Pagination.GetPage(Items(11), 0));
    }

    [Fact]
    public void Second_page_starts_with_the_eleventh_item()
    {
        Assert.Equal(new[] { 11 }, Pagination.GetPage(Items(11), 1));
    }

    [Fact]
    public void Every_item_is_shown_on_exactly_one_page()
    {
        var items = Items(25);

        var shown = Enumerable.Range(0, 3).SelectMany(page => Pagination.GetPage(items, page));

        Assert.Equal(items, shown);
    }

    [Theory]
    [InlineData(11, 0, true)]
    [InlineData(10, 0, false)]
    [InlineData(11, 1, false)]
    [InlineData(0, 0, false)]
    public void HasNextPage_only_when_items_remain(int itemCount, int page, bool expected)
    {
        Assert.Equal(expected, Pagination.HasNextPage(itemCount, page));
    }
}
