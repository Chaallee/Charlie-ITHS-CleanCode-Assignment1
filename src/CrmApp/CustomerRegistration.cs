namespace CrmApp;

public record RegistrationResult(bool Success, string Message);

public class CustomerRegistration
{
    private readonly ICrmService _crm;

    public CustomerRegistration(ICrmService crm)
    {
        _crm = crm;
    }

    public RegistrationResult Register(string name, string email, string company, string type, double dealValue)
    {
        if (name == "") return Failed("Namn saknas");
        if (email == "") return Failed("E-post saknas");
        if (!Helpers.IsValidEmail(email)) return Failed("Ogiltig e-post");
        if (dealValue < 0) return Failed("Dealvärdet kan inte vara negativt");

        Customer customer = type == "Premium" ? new PremiumCustomer() : new Customer();
        customer.Name = name;
        customer.Email = email;
        customer.Company = company;
        customer.Type = type;
        customer.Status = "Lead";
        customer.DealValue = dealValue;

        try
        {
            _crm.Add(customer);
        }
        catch (InvalidOperationException ex)
        {
            return Failed(ex.Message);
        }

        _crm.SendWelcomeMail(customer);
        return new RegistrationResult(true, "Sparat!");
    }

    private static RegistrationResult Failed(string message) => new(false, message);
}
