namespace CrmApp;

public class PartnerPricing : IPricingRule
{
    public string CustomerType => throw new NotImplementedException();

    public double Apply(double price) => throw new NotImplementedException();
}
