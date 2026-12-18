using CrmApp;

namespace CrmApp.Tests;

public class InMemoryCustomerRepositoryTests
{
    private static InMemoryCustomerRepository CreateRepository() => new(new[]
    {
        new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" },
        new Customer { Id = 2, Name = "Bo", Email = "bo@example.test" },
    });

    [Fact]
    public void GetAll_returns_customers_given_in_constructor()
    {
        var repository = CreateRepository();

        Assert.Equal(new[] { 1, 2 }, repository.GetAll().Select(c => c.Id));
    }

    [Fact]
    public void GetById_returns_matching_customer()
    {
        var repository = CreateRepository();

        Assert.Equal("Bo", repository.GetById(2)?.Name);
    }

    [Fact]
    public void GetById_returns_null_for_unknown_id()
    {
        var repository = CreateRepository();

        Assert.Null(repository.GetById(99));
    }

    [Fact]
    public void Add_stores_customer()
    {
        var repository = CreateRepository();
        var customer = new Customer { Id = 3, Name = "Cecilia", Email = "cecilia@example.test" };

        repository.Add(customer);

        Assert.Same(customer, repository.GetById(3));
    }

    [Fact]
    public void Delete_removes_customer()
    {
        var repository = CreateRepository();

        repository.Delete(1);

        Assert.Null(repository.GetById(1));
    }

    [Fact]
    public void Two_repositories_do_not_share_customers()
    {
        var first = CreateRepository();
        var second = CreateRepository();

        first.Delete(1);

        Assert.NotNull(second.GetById(1));
    }
}
