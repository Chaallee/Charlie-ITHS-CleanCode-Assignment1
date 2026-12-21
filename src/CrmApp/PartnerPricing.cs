namespace CrmApp;

public class PartnerPricing : IPricingRule
{
    private const double Discount = 0.15;

    public string CustomerType => "Partner";

    public double Apply(double price) => (price - price * Discount) * Vat.Factor;
}
