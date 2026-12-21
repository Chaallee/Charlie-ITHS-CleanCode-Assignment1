using CrmApp;

namespace CrmApp.Tests;

public class EmailValidationCharacterizationTests
{
    [Theory]
    [InlineData("anna@example.test")]
    [InlineData("a@b")]
    [InlineData("@")]
    [InlineData("anna@")]
    [InlineData("@example.test")]
    [InlineData(" @ ")]
    public void Any_text_containing_at_sign_is_valid(string email)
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
}
