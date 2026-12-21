using CrmApp;

namespace CrmApp.Tests;

public class CustomerRegistrationTests
{
    private readonly CrmService _crm;
    private readonly CustomerRegistration _registration;

    public CustomerRegistrationTests()
    {
        _crm = new CrmService(
            new InMemoryCustomerRepository(new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test" },
            }),
            new InMemoryNoteRepository(new List<Note>()));
        _registration = new CustomerRegistration(_crm);
    }

    [Fact]
    public void Valid_customer_is_saved_as_lead_and_reports_success()
    {
        var result = _registration.Register("Bo", "bo@example.test", "Testbolaget", "Standard", 500);

        Assert.Equal(new RegistrationResult(true, "Sparat!"), result);
        var saved = Assert.Single(_crm.GetAll(), c => c.Email == "bo@example.test");
        Assert.Equal("Lead", saved.Status);
        Assert.Equal(500, saved.DealValue);
    }

    [Fact]
    public void Duplicate_email_reports_failure_instead_of_saved()
    {
        var result = _registration.Register("Annan Anna", "anna@example.test", "", "Standard", 0);

        Assert.Equal(new RegistrationResult(false, "E-post finns redan"), result);
        Assert.Single(_crm.GetAll());
    }

    [Theory]
    [InlineData("", "bo@example.test", "Namn saknas")]
    [InlineData("Bo", "", "E-post saknas")]
    [InlineData("Bo", "bo@", "Ogiltig e-post")]
    public void Invalid_input_is_not_saved_and_reports_why(string name, string email, string message)
    {
        var result = _registration.Register(name, email, "", "Standard", 0);

        Assert.Equal(new RegistrationResult(false, message), result);
        Assert.Single(_crm.GetAll());
    }

    [Fact]
    public void Negative_deal_value_is_not_saved()
    {
        var result = _registration.Register("Bo", "bo@example.test", "", "Standard", -500);

        Assert.Equal(new RegistrationResult(false, "Dealvärdet kan inte vara negativt"), result);
        Assert.Single(_crm.GetAll());
    }

    [Fact]
    public void Zero_deal_value_is_allowed()
    {
        var result = _registration.Register("Bo", "bo@example.test", "", "Standard", 0);

        Assert.True(result.Success);
    }

    [Fact]
    public void Premium_type_creates_a_premium_customer()
    {
        _registration.Register("Bo", "bo@example.test", "", "Premium", 0);

        Assert.IsType<PremiumCustomer>(_crm.GetAll().Single(c => c.Email == "bo@example.test"));
    }
}
