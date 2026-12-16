using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-28 - Register a customer account (TestCases/PRAC-28-test-cases.md).
// The story requires Telephone and Password Confirm; the live form has neither (PRAC-108,
// PRAC-109). The team kept those expectations, so every scenario that fills one of them stops
// with an error naming the bug until the site adds the fields - including the boundary cases
// TC-17 to TC-21 (password 5/6/40/41 characters, 33-character First Name; limits and messages
// confirmed live 2026-12-09), by the team's decision of 2026-12-14.
[Binding]
public class RegistrationSteps
{
    private const string _firstName = "John";
    private const string _lastName = "Smith";
    private const string _telephone = "+12025550123";
    private const string _telephoneWithoutCountryCode = "07911123456";
    private const string _password = "SecurePass123!";
    private const string _mismatchedPasswordConfirm = "DifferentPass456!";
    private const string _singleCharacterPassword = "a";
    private const string _malformedEmail = "testuser.example.com";
    private const string _privacyPolicyMessage = "Warning: You must agree to the Privacy Policy!";
    private const string _alreadyRegisteredMessage = "Warning: E-Mail Address is already registered!";
    private const string _passwordLengthMessage = "Password must be between 6 and 40 characters!";
    // Made-up address, unique per scenario: an address can be registered only once.
    private readonly string _email = $"testuser.{Guid.NewGuid():N}@example.com";

    private readonly RegisterPage registerPage;

    public RegistrationSteps()
    {
        registerPage = new RegisterPage(Hooks.driver);
    }

    [When("user navigates to the register account page")]
    public void UserNavigatesToTheRegisterAccountPage()
    {
        registerPage.NavigateToRegisterPage();
    }

    [When("user registers with valid account details and accepts the privacy policy")]
    public void UserRegistersWithValidAccountDetailsAndAcceptsThePrivacyPolicy()
    {
        FillAllFields();
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with valid account details without accepting the privacy policy")]
    public void UserRegistersWithValidAccountDetailsWithoutAcceptingThePrivacyPolicy()
    {
        FillAllFields();
        registerPage.SetPrivacyPolicy(false);
        registerPage.Submit();
    }

    [When("user registers with a telephone number that has no country code")]
    public void UserRegistersWithATelephoneNumberThatHasNoCountryCode()
    {
        FillAllFields(telephone: _telephoneWithoutCountryCode);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers leaving \"(.*)\" empty")]
    public void UserRegistersLeavingEmpty(string field)
    {
        FillAllFields(skipField: field);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with mismatched password and password confirm values")]
    public void UserRegistersWithMismatchedPasswordAndPasswordConfirmValues()
    {
        FillAllFields(passwordConfirm: _mismatchedPasswordConfirm);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with an invalid e-mail format")]
    public void UserRegistersWithAnInvalidEMailFormat()
    {
        FillAllFields(email: _malformedEmail);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with an e-mail address that is already registered")]
    public void UserRegistersWithAnEMailAddressThatIsAlreadyRegistered()
    {
        // Set-up: put the address on file with the fields the live form has, then sign out.
        registerPage.Register(_firstName, _lastName, _email, _password);
        registerPage.LogOut();

        registerPage.NavigateToRegisterPage();
        FillAllFields();
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with valid account details and selects \"(.*)\" for the newsletter subscription")]
    public void UserRegistersWithValidAccountDetailsAndSelectsForTheNewsletterSubscription(string newsletterChoice)
    {
        FillAllFields();
        if (!registerPage.HasNewsletterRadios())
        {
            // TODO(PRAC-28 Open question 1): the form has a single "Subscribe" toggle (off by
            // default) instead of the Yes/No radio AC-04 describes.
            Assert.Ignore("Open question 1: the form has a \"Subscribe\" toggle, not a Yes/No newsletter radio - confirm with the team whether the toggle meets AC-04.");
        }

        registerPage.SelectNewsletterRadio(newsletterChoice);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    // TC-17 to TC-21: one field gets the boundary value; Password Confirm always repeats Password.
    [When("user registers with \"(.*)\" in \"(.*)\"")]
    public void UserRegistersWithIn(string value, string field)
    {
        switch (field)
        {
            case "First Name":
                FillAllFields(firstName: value);
                break;
            case "Password":
                FillAllFields(password: value, passwordConfirm: value);
                break;
            default:
                throw new ArgumentException($"No boundary case fills \"{field}\"; expected \"First Name\" or \"Password\".");
        }

        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with a single-character password")]
    public void UserRegistersWithASingleCharacterPassword()
    {
        FillAllFields(password: _singleCharacterPassword, passwordConfirm: _singleCharacterPassword);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [Then("the account should be created and the visitor should be taken to the account success page")]
    public void TheAccountShouldBeCreatedAndTheVisitorShouldBeTakenToTheAccountSuccessPage()
    {
        Assert.That(registerPage.IsAccountCreated(), Is.True,
            $"Expected \"Your Account Has Been Created!\" on account/success, got {Hooks.driver.Url} (alert: \"{registerPage.GetLastAlertText()}\")");
    }

    [Then("registration should be blocked and the visitor should be prompted to accept the privacy policy")]
    public void RegistrationShouldBeBlockedAndTheVisitorShouldBePromptedToAcceptThePrivacyPolicy()
    {
        AssertRegistrationBlocked();
        Assert.That(registerPage.GetLastAlertText(), Does.Contain(_privacyPolicyMessage));
    }

    [Then("the registration form should show the validation message \"(.*)\"")]
    public void TheRegistrationFormShouldShowTheValidationMessage(string message)
    {
        AssertRegistrationBlocked();
        Assert.That(registerPage.GetFieldErrorText("Telephone"), Does.Contain(message));
    }

    [Then("registration should be blocked and \"(.*)\" should be flagged as required")]
    public void RegistrationShouldBeBlockedAndShouldBeFlaggedAsRequired(string field)
    {
        AssertRegistrationBlocked();
        // TODO(PRAC-28 Open questions 7 and 8): the Telephone and Password Confirm required-field
        // messages are not known, so only the presence of a flag is checked for every field.
        string flag = registerPage.GetFieldErrorText(field);
        if (flag.Length == 0)
        {
            flag = registerPage.GetNativeValidationMessage(field);
        }

        Assert.That(flag, Is.Not.Empty, $"\"{field}\" should be flagged as required");
    }

    [Then("registration should be blocked and the passwords should be flagged as not matching")]
    public void RegistrationShouldBeBlockedAndThePasswordsShouldBeFlaggedAsNotMatching()
    {
        AssertRegistrationBlocked();
        // TODO(PRAC-28 Open question 4): the mismatch message is not specified, so only its presence is checked.
        Assert.That(registerPage.GetFieldErrorText("Password Confirm"), Is.Not.Empty,
            "Password Confirm should be flagged as not matching Password");
    }

    [Then("registration should be blocked and the e-mail address should be flagged as invalid")]
    public void RegistrationShouldBeBlockedAndTheEMailAddressShouldBeFlaggedAsInvalid()
    {
        AssertRegistrationBlocked();
        // Open question 5 (live 2026-12-09): the browser's native validation blocks the form.
        string flag = registerPage.GetNativeValidationMessage("E-Mail");
        if (flag.Length == 0)
        {
            flag = registerPage.GetFieldErrorText("E-Mail");
        }

        Assert.That(flag, Is.Not.Empty, "The e-mail address should be flagged as invalid");
    }

    [Then("registration should be blocked and the visitor should be told the e-mail address is already registered")]
    public void RegistrationShouldBeBlockedAndTheVisitorShouldBeToldTheEMailAddressIsAlreadyRegistered()
    {
        AssertRegistrationBlocked();
        Assert.That(registerPage.GetLastAlertText(), Does.Contain(_alreadyRegisteredMessage));
    }

    [Then("the account should be created \"(.*)\" a newsletter subscription")]
    public void TheAccountShouldBeCreatedANewsletterSubscription(string subscriptionState)
    {
        Assert.That(registerPage.IsAccountCreated(), Is.True,
            $"Expected the account success page, got {Hooks.driver.Url} (alert: \"{registerPage.GetLastAlertText()}\")");
        // TODO(PRAC-28 Open question 6): where to check the subscription afterwards is not agreed.
        Assert.Ignore($"Open question 6: the account was created; where to verify it is \"{subscriptionState}\" a newsletter subscription is not agreed yet.");
    }

    [Then("registration should be blocked and the password should be flagged as too short")]
    public void RegistrationShouldBeBlockedAndThePasswordShouldBeFlaggedAsTooShort()
    {
        AssertRegistrationBlocked();
        Assert.That(registerPage.GetFieldErrorText("Password"), Does.Contain(_passwordLengthMessage));
    }

    [Then("registration should be blocked and \"(.*)\" should show the message \"(.*)\"")]
    public void RegistrationShouldBeBlockedAndShouldShowTheMessage(string field, string message)
    {
        AssertRegistrationBlocked();
        Assert.That(registerPage.GetFieldErrorText(field), Does.Contain(message), $"\"{field}\" should show its length message");
    }

    [Then("the registration form should not flag \"(.*)\" with the message \"(.*)\"")]
    public void TheRegistrationFormShouldNotFlagWithTheMessage(string field, string message)
    {
        Assert.That(registerPage.GetFieldErrorText(field), Does.Not.Contain(message), $"\"{field}\" should be accepted at this length");
    }

    [Then("no newsletter subscription option should be selected by default")]
    public void NoNewsletterSubscriptionOptionShouldBeSelectedByDefault()
    {
        if (!registerPage.HasNewsletterRadios())
        {
            // TODO(PRAC-28 Open question 1): live form has a "Subscribe" toggle, off by default.
            Assert.Ignore("Open question 1: the form has a \"Subscribe\" toggle (off by default), not a Yes/No newsletter radio - confirm with the team.");
        }

        Assert.That(registerPage.IsAnyNewsletterRadioSelected(), Is.False, "No newsletter option should be pre-selected");
    }

    // Fills every field the story requires, in form order. skipField leaves one empty.
    private void FillAllFields(string? skipField = null, string firstName = _firstName, string? email = null,
        string telephone = _telephone, string password = _password, string? passwordConfirm = null)
    {
        var values = new (string Field, string Value)[]
        {
            ("First Name", firstName),
            ("Last Name", _lastName),
            ("E-Mail", email ?? _email),
            ("Password", password),
            ("Telephone", telephone),
            ("Password Confirm", passwordConfirm ?? password),
        };

        foreach (var (field, value) in values.Where(v => v.Field != skipField))
        {
            registerPage.FillField(field, value);
        }
    }

    private void AssertRegistrationBlocked()
    {
        Assert.That(registerPage.IsAccountCreated(), Is.False, "The account should not have been created");
        Assert.That(registerPage.IsOnRegisterPage(), Is.True, $"The visitor should stay on Register Account, got {Hooks.driver.Url}");
    }
}
