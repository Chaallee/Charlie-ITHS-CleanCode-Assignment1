namespace CrmApp;

public interface IPricingRule
{
    string CustomerType { get; }
    double Apply(double price);
}

public static class Vat
{
    public const double Factor = 1.25;
}

public class StandardPricing : IPricingRule
{
    public string CustomerType => "Standard";

    public double Apply(double price) => price * Vat.Factor;
}

public class PremiumPricing : IPricingRule
{
    private const double Discount = 0.10;

    public string CustomerType => "Premium";

    public double Apply(double price) => (price - price * Discount) * Vat.Factor;
}

public class VipPricing : IPricingRule
{
    private const double Discount = 0.20;

    public string CustomerType => "VIP";

    public double Apply(double price) => price * Vat.Factor - price * Discount;
}

public class PriceCalculator
{
    private const string FallbackType = "Standard";

    private readonly Dictionary<string, IPricingRule> _rules;

    public PriceCalculator(IEnumerable<IPricingRule> rules)
    {
        _rules = rules.ToDictionary(r => r.CustomerType);
    }

    public double Calc(Customer customer, double price)
    {
        var rule = _rules.GetValueOrDefault(customer.Type) ?? _rules[FallbackType];
        return rule.Apply(price);
    }
}
