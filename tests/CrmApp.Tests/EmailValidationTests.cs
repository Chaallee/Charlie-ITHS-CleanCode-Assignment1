using CrmApp;

namespace CrmApp.Tests;

public class EmailValidationTests
{
    [Theory]
    [InlineData("anna@example.test")]
    [InlineData("anna.exempel@sub.example.se")]
    public void Email_with_name_at_sign_and_domain_with_dot_is_valid(string email)
    {
        Assert.True(Helpers.IsValidEmail(email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("anna")]
    [InlineData("anna.example.test")]
    public void Text_without_at_sign_is_invalid(string email)
    {
        Assert.False(Helpers.IsValidEmail(email));
    }

    [Theory]
    [InlineData("@")]
    [InlineData("anna@")]
    [InlineData("@example.test")]
    [InlineData(" @ ")]
    [InlineData("a@b")]
    [InlineData("anna@@example.test")]
    [InlineData("an na@example.test")]
    [InlineData("anna@example.")]
    [InlineData("anna@.test")]
    public void Email_missing_name_domain_or_dot_is_invalid(string email)
    {
        Assert.False(Helpers.IsValidEmail(email));
    }
}
