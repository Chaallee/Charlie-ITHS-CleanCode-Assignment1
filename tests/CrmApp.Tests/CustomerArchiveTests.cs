using CrmApp;

namespace CrmApp.Tests;

public class CustomerArchiveTests
{
    public static TheoryData<Customer> EveryKindOfCustomer => new()
    {
        new Customer { Type = "Standard" },
        new Customer { Type = "Premium" },
        new PremiumCustomer { Type = "Premium" },
    };

    // LSP: koden ska kunna anropa Archive() på vilken kund som helst utan att veta vilken subklass det är.
    [Theory]
    [MemberData(nameof(EveryKindOfCustomer))]
    public void Archive_never_throws_for_any_kind_of_customer(Customer customer)
    {
        var exception = Record.Exception(customer.Archive);

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("Standard", true)]
    [InlineData("VIP", true)]
    [InlineData("Partner", true)]
    [InlineData("Premium", false)]
    public void Only_premium_customers_cannot_be_archived(string type, bool expected)
    {
        var customer = new Customer { Type = type };

        Assert.Equal(expected, customer.CanArchive);
    }

    [Fact]
    public void Premium_customer_class_cannot_be_archived()
    {
        Assert.False(new PremiumCustomer { Type = "Premium" }.CanArchive);
    }
}
