using CrmApp;

namespace CrmApp.Tests;

public class PartnerPricingTests
{
    private readonly PriceCalculator _calculator = new(new IPricingRule[]
    {
        new StandardPricing(), new PremiumPricing(), new VipPricing(), new PartnerPricing(),
    });

    [Theory]
    [InlineData(100, 106.25)]
    [InlineData(200, 212.5)]
    [InlineData(0, 0)]
    public void Partner_gets_15_percent_off_before_vat(double price, double expected)
    {
        var partner = new Customer { Type = "Partner" };

        Assert.Equal(expected, _calculator.Calc(partner, price), precision: 3);
    }

    [Fact]
    public void Adding_partner_does_not_change_standard_price()
    {
        var standard = new Customer { Type = "Standard" };

        Assert.Equal(125, _calculator.Calc(standard, 100), precision: 3);
    }
}
