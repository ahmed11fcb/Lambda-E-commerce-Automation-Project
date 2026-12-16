using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-28 - Register a customer account (TestCases/PRAC-28-test-cases.md).
// The story requires Telephone and Password Confirm; the live form has neither (PRAC-108,
// PRAC-109). The team kept those expectations, so every scenario that fills one of them stops
// with an error naming the bug until the site adds the fields - including the boundary cases
// TC-17 to TC-21 (password 5/6/40/41 characters, 33-character First Name; limits and messages
// confirmed live 2026-12-09), by the team's decision of 2026-12-14.
// TC-22 to TC-37 (revision 2026-12-16) keep both fields too, so they stop on PRAC-108 as well.
// Their data: "qa.reg.<guid>@example.com" (TC-22, TC-23, TC-27, TC-34, TC-35 without the ".com",
// TC-37), 32/33-character names, "José", "Ünal-Zoë", 32 "é", "<script>alert(1)</script>",
// "<b>Jo</b>" and three spaces. Open questions 9-12 and 15 are reported as skipped.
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
    private const string _threeSpaces = "   ";
    private readonly string _qaRegId = Guid.NewGuid().ToString("N");
    // Made-up address, unique per scenario: an address can be registered only once.
    private readonly string _email = $"testuser.{Guid.NewGuid():N}@example.com";

    private readonly RegisterPage registerPage;
    private readonly LoginPage loginPage;

    // PRAC-28 open questions whose outcome a scenario records instead of asserting.
    private static readonly Dictionary<string, string> _openQuestions = new()
    {
        ["9"] = "is a registered e-mail address written in upper case treated as already registered?",
        ["10"] = "is a First Name or Last Name of only spaces accepted?",
        ["11"] = "is an e-mail address with spaces around it accepted?",
        ["12"] = "is an e-mail address without a top-level domain accepted?",
    };

    public RegistrationSteps()
    {
        registerPage = new RegisterPage(Hooks.driver);
        loginPage = new LoginPage(Hooks.driver);
    }

    private string QaRegEmail => $"qa.reg.{_qaRegId}@example.com";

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

    // TC-17 to TC-21, TC-26, TC-28 to TC-33, TC-36: one field gets the value under test;
    // Password Confirm always repeats Password.
    [When("user registers with \"(.*)\" in \"(.*)\"")]
    public void UserRegistersWithIn(string value, string field)
    {
        RegisterWithValueIn(field, value);
    }

    [When("user registers with three spaces in \"(.*)\"")]
    public void UserRegistersWithThreeSpacesIn(string field)
    {
        RegisterWithValueIn(field, _threeSpaces);
    }

    [When("user registers with \"(.*)\" in \"(.*)\" and opens the account edit page from the account success page")]
    public void UserRegistersWithInAndOpensTheAccountEditPageFromTheAccountSuccessPage(string value, string field)
    {
        RegisterWithValueIn(field, value, QaRegEmail);
        if (!registerPage.IsAccountCreated())
        {
            // TODO(PRAC-28 Open question 15): whether the store accepts a name with a tag is not agreed.
            Assert.Ignore($"Open question 15: the store did not accept \"{value}\" in {field} (alert: \"{registerPage.GetLastAlertText()}\", "
                + $"field error: \"{registerPage.GetFieldErrorText(field)}\"); whether it should is not agreed yet.");
        }

        registerPage.OpenEditAccountFromSuccessPage();
    }

    [When("user registers a new account and logs in with its e-mail and password")]
    public void UserRegistersANewAccountAndLogsInWithItsEMailAndPassword()
    {
        // Precondition of TC-22: the full form, including Telephone and Password Confirm.
        FillAllFields(email: QaRegEmail);
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
        Assert.That(registerPage.IsAccountCreated(), Is.True,
            $"Precondition: the account should be created first, got {Hooks.driver.Url} (alert: \"{registerPage.GetLastAlertText()}\")");
        registerPage.LogOut();

        loginPage.NavigateToLoginPage();
        loginPage.Login(QaRegEmail, _password);
    }

    [When("user registers with the e-mail address of an existing account written in upper case")]
    public void UserRegistersWithTheEMailAddressOfAnExistingAccountWrittenInUpperCase()
    {
        // Set-up: put the address on file with the fields the live form has, then sign out.
        registerPage.Register(_firstName, _lastName, QaRegEmail, _password);
        registerPage.LogOut();

        registerPage.NavigateToRegisterPage();
        FillAllFields(email: QaRegEmail.ToUpperInvariant());
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with spaces around the e-mail address")]
    public void UserRegistersWithSpacesAroundTheEMailAddress()
    {
        FillAllFields(email: $"  {QaRegEmail}  ");
        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    [When("user registers with an e-mail address without a top-level domain")]
    public void UserRegistersWithAnEMailAddressWithoutATopLevelDomain()
    {
        FillAllFields(email: $"qa.reg.{_qaRegId}@example");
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

    [Then("the account page should open with the heading \"(.*)\"")]
    public void TheAccountPageShouldOpenWithTheHeading(string heading)
    {
        // TODO(PRAC-28 Open question 14): the heading is the check TC-22 names; whether it is the
        // agreed proof of "signed in" is still open.
        Assert.That(loginPage.GetMyAccountHeadingText(), Does.Contain(heading), "The account page should open after logging in");
    }

    [Then("no JavaScript alert should open on the registration page")]
    public void NoJavaScriptAlertShouldOpenOnTheRegistrationPage()
    {
        Assert.That(registerPage.WasJavaScriptAlertOpened(), Is.False, "A JavaScript alert opened: the entered value was run as script");
    }

    [Then("the \"(.*)\" field on the account edit page should hold the literal text \"(.*)\"")]
    public void TheFieldOnTheAccountEditPageShouldHoldTheLiteralText(string field, string expected)
    {
        string actual = registerPage.GetEditAccountFieldValue(field);
        // TODO(PRAC-28 Open question 15): an input field cannot show unescaped rendering, and where
        // the name is shown as page text is not agreed, so the read-back is recorded, not asserted.
        Assert.Ignore($"Open question 15: \"{field}\" on the account edit page holds \"{actual}\" (entered \"{expected}\"); "
            + "which page should prove it is shown as plain text is not agreed yet.");
    }

    [Then("the registration outcome should be recorded for open question \"(.*)\"")]
    public void TheRegistrationOutcomeShouldBeRecordedForOpenQuestion(string question)
    {
        if (!_openQuestions.TryGetValue(question, out string? topic))
        {
            throw new ArgumentException($"No PRAC-28 open question \"{question}\" is recorded by this step.");
        }

        string outcome = registerPage.IsAccountCreated()
            ? "the account was created"
            : $"registration was blocked (alert: \"{registerPage.GetLastAlertText()}\"; First Name: \"{registerPage.GetFieldErrorText("First Name")}\"; "
                + $"Last Name: \"{registerPage.GetFieldErrorText("Last Name")}\"; E-Mail: \"{registerPage.GetFieldErrorText("E-Mail")}\" "
                + $"/ browser: \"{registerPage.GetNativeValidationMessage("E-Mail")}\")";
        // TODO(PRAC-28 Open questions 9 to 12): assert the agreed outcome once the team answers.
        Assert.Ignore($"Open question {question}: {topic} Observed: {outcome}.");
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
        string telephone = _telephone, string password = _password, string? passwordConfirm = null, string lastName = _lastName)
    {
        var values = new (string Field, string Value)[]
        {
            ("First Name", firstName),
            ("Last Name", lastName),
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

    // Fills every field with one field set to value, accepts the Privacy Policy and submits.
    private void RegisterWithValueIn(string field, string value, string? email = null)
    {
        switch (field)
        {
            case "First Name":
                FillAllFields(firstName: value, email: email);
                break;
            case "Last Name":
                FillAllFields(lastName: value, email: email);
                break;
            case "Telephone":
                FillAllFields(telephone: value, email: email);
                break;
            case "Password":
                FillAllFields(password: value, passwordConfirm: value, email: email);
                break;
            default:
                throw new ArgumentException($"No case fills \"{field}\"; expected \"First Name\", \"Last Name\", \"Telephone\" or \"Password\".");
        }

        registerPage.SetPrivacyPolicy(true);
        registerPage.Submit();
    }

    private void AssertRegistrationBlocked()
    {
        Assert.That(registerPage.IsAccountCreated(), Is.False, "The account should not have been created");
        Assert.That(registerPage.IsOnRegisterPage(), Is.True, $"The visitor should stay on Register Account, got {Hooks.driver.Url}");
    }
}
