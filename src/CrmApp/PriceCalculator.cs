namespace CrmApp;

public interface IPricingRule
{
    string CustomerType { get; }
    double Apply(double price);
}

public class StandardPricing : IPricingRule
{
    public string CustomerType => throw new NotImplementedException();

    public double Apply(double price) => throw new NotImplementedException();
}

public class PremiumPricing : IPricingRule
{
    public string CustomerType => throw new NotImplementedException();

    public double Apply(double price) => throw new NotImplementedException();
}

public class VipPricing : IPricingRule
{
    public string CustomerType => throw new NotImplementedException();

    public double Apply(double price) => throw new NotImplementedException();
}

public class PriceCalculator
{
    public PriceCalculator(IEnumerable<IPricingRule> rules)
    {
    }

    public double Calc(Customer customer, double price) => throw new NotImplementedException();
}
