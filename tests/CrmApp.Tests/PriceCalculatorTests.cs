using CrmApp;

namespace CrmApp.Tests;

public class PriceCalculatorTests
{
    private static PriceCalculator CreateCalculator(params IPricingRule[] extraRules) =>
        new(new IPricingRule[] { new StandardPricing(), new PremiumPricing(), new VipPricing() }.Concat(extraRules));

    [Theory]
    [InlineData("Standard", 125)]
    [InlineData("Premium", 112.5)]
    [InlineData("VIP", 105)]
    public void Price_of_100_per_customer_type_is_same_as_before(string type, double expected)
    {
        var calculator = CreateCalculator();

        Assert.Equal(expected, calculator.Calc(new Customer { Type = type }, 100), precision: 3);
    }

    [Theory]
    [InlineData("Gold")]
    [InlineData("")]
    [InlineData("vip")]
    public void Unknown_or_wrongly_cased_type_is_priced_as_standard(string type)
    {
        var calculator = CreateCalculator();

        Assert.Equal(125, calculator.Calc(new Customer { Type = type }, 100), precision: 3);
    }

    [Fact]
    public void Price_depends_on_type_string_not_on_subclass()
    {
        var calculator = CreateCalculator();

        Assert.Equal(125, calculator.Calc(new PremiumCustomer(), 100), precision: 3);
    }

    [Fact]
    public void New_rule_is_used_without_changing_the_calculator()
    {
        var calculator = CreateCalculator(new HalfPricePricing());

        Assert.Equal(50, calculator.Calc(new Customer { Type = "Halva" }, 100), precision: 3);
    }

    private class HalfPricePricing : IPricingRule
    {
        public string CustomerType => "Halva";

        public double Apply(double price) => price / 2;
    }
}
