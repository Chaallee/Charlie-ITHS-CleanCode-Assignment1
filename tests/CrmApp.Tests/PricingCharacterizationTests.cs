using CrmApp;

namespace CrmApp.Tests;

public class PricingCharacterizationTests
{
    [Theory]
    [InlineData("Standard", 125)]
    [InlineData("Premium", 112.5)]
    [InlineData("VIP", 105)]
    public void Price_of_100_per_customer_type(string type, double expected)
    {
        var customer = new Customer { Type = type };

        Assert.Equal(expected, Pricing.Calc(customer, 100), precision: 3);
    }

    [Theory]
    [InlineData("Gold")]
    [InlineData("")]
    [InlineData("vip")]
    public void Unknown_or_wrongly_cased_type_is_priced_as_standard(string type)
    {
        var customer = new Customer { Type = type };

        Assert.Equal(125, Pricing.Calc(customer, 100), precision: 3);
    }

    [Fact]
    public void Price_depends_on_type_string_not_on_subclass()
    {
        var customer = new PremiumCustomer();

        Assert.Equal(125, Pricing.Calc(customer, 100), precision: 3);
    }
}
