namespace CrmApp;

public record RegistrationResult(bool Success, string Message);

public class CustomerRegistration
{
    public CustomerRegistration(ICrmService crm)
    {
    }

    public RegistrationResult Register(string name, string email, string company, string type, double dealValue)
        => throw new NotImplementedException();
}
