using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

[Binding]
public class LoginSteps
{
    // PRAC-29 Open question 5: the store has no known-good test account, so scenarios that need one
    // register a fresh made-up account first ("a registered customer account exists") and log out
    // again. The address is unique per scenario because the store locks an address out for an hour
    // after five failed logins, and TC-07/TC-09 each fail one login on purpose.
    private readonly string _registeredEmail = $"qa.specflow.{Guid.NewGuid():N}@example.com";
    private const string _registeredPassword = "QaSpecflow#2026";
    private const string _firstName = "QA";
    private const string _lastName = "SpecFlow";
    // TC-02, TC-06, TC-08 (revision 2026-12-14): a fresh never-registered address per scenario, so
    // repeated runs never trip the five-failed-logins lockout on one address.
    private readonly string _unregisteredEmail = $"notregistered.{Guid.NewGuid():N}@example.com";
    // TC-02, TC-05, TC-07, TC-09 all use this password (revision 2026-12-14).
    private const string _incorrectPassword = "WrongPassword123!";
    private const string _emptyValue = "";
    // Confirmed live on the site (curl against index.php?route=account/login) - resolves
    // Open question 1 and Open question 3: an empty email, an empty password, and an
    // unregistered email all produce this exact same generic message; there is no separate
    // client- or server-side "field is required" validation message. Re-confirmed 2026-12-09
    // on the redesigned store (index.php?route=account/login.login answers with it as JSON).
    private const string _loginErrorMessage = "Warning: No match for E-Mail Address and/or Password.";
    // Confirmed live on the site (curl against index.php?route=account/forgotten) - resolves
    // Open question 4: an unregistered email gets this specific "not found" message, not a
    // generic non-committal one. Re-verified 2026-12-09: since the redesign the sentence ends
    // at "records!" - the old ", please try again!" tail is gone.
    private const string _forgottenNotRegisteredMessage = "Warning: The E-Mail Address was not found in our records!";
    // PRAC-110: an accepted reset request currently confirms with the raw language key.
    private const string _untranslatedSuccessKey = "text_success";
    LoginPage loginPage;

    [Given("a registered customer account exists")]
    public void ARegisteredCustomerAccountExists()
    {
        var registerPage = new RegisterPage(Hooks.driver);
        registerPage.NavigateToRegisterPage();
        registerPage.Register(_firstName, _lastName, _registeredEmail, _registeredPassword);
        // Registering signs the new customer in; the scenarios start from a signed-out visitor.
        registerPage.LogOut();
    }

    [When("user attempts to log in with a valid email address and password")]
    public void UserAttemptsToLogInWithAValidEmailAddressAndPassword()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_registeredEmail, _registeredPassword);
    }

    [Then("the customer should be signed in and taken to the account page")]
    public void TheCustomerShouldBeSignedInAndTakenToTheAccountPage()
    {
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/account"));
        // The heading lookup waits for the account page, so the Logout check runs after it.
        Assert.That(loginPage.GetMyAccountHeadingText(), Does.Contain("My Account"));
        Assert.That(loginPage.IsSignedIn(), Is.True, "The account menu should offer Logout once the customer is signed in");
    }

    [When("user attempts to log in with an email address that is not registered")]
    public void UserAttemptsToLogInWithAnEmailAddressThatIsNotRegistered()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_unregisteredEmail, _incorrectPassword);
    }

    [Then("the login page should show an error and keep the customer signed out")]
    public void TheLoginPageShouldShowAnErrorAndKeepTheCustomerSignedOut()
    {
        // TODO(PRAC-29 Open question 1): for TC-07 (registered email, wrong password) the message is
        // the expected one but was not recorded live for that variant.
        Assert.That(loginPage.GetErrorMessageText(), Does.Contain(_loginErrorMessage));
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/login"));
        Assert.That(loginPage.IsSignedIn(), Is.False, "The customer should not be signed in");
    }

    [When("user submits the forgotten password form with a registered email address")]
    public void UserSubmitsTheForgottenPasswordFormWithARegisteredEmailAddress()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.ClickForgottenPasswordLink();
        loginPage.SubmitForgottenPassword(_registeredEmail);
    }

    [Then("the system should start the password reset process for that email address")]
    public void TheSystemShouldStartThePasswordResetProcessForThatEmailAddress()
    {
        // Open question 2 (reset email vs. security question) is still open, so this checks only what
        // the live store does for every accepted request: it returns to the login page with a
        // confirmation. That confirmation must be a real message - PRAC-110 (it currently shows the
        // raw key "text_success"), so this fails until PRAC-110 is fixed.
        string confirmation = loginPage.GetSuccessMessageText();
        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsOnLoginPage(), Is.True, "An accepted reset request returns to the login page");
            Assert.That(confirmation, Is.Not.Empty, "A confirmation message is shown");
            Assert.That(confirmation, Does.Not.Contain(_untranslatedSuccessKey),
                "The confirmation is a real message, not the language key (PRAC-110 while it fails)");
        });
    }

    [When("user clicks continue in the new customer section on the login page")]
    public void UserClicksContinueInTheNewCustomerSectionOnTheLoginPage()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.ClickContinueInNewCustomerSection();
    }

    [Then("the visitor should be taken to the account registration page")]
    public void TheVisitorShouldBeTakenToTheAccountRegistrationPage()
    {
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/register"));
        Assert.That(loginPage.GetRegisterHeadingText(), Does.Contain("Register Account"));
    }

    [When("user attempts to log in with an empty email address")]
    public void UserAttemptsToLogInWithAnEmptyEmailAddress()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_emptyValue, _incorrectPassword);
    }

    [When("user attempts to log in with an empty password")]
    public void UserAttemptsToLogInWithAnEmptyPassword()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        // TC-06 only needs the customer on the Login page; an unregistered email keeps it from
        // registering an account. The live site returns the same generic error for an empty
        // password whether or not the email is registered.
        loginPage.Login(_unregisteredEmail, _emptyValue);
    }

    [When("user attempts to log in with a registered email address and an incorrect password")]
    public void UserAttemptsToLogInWithARegisteredEmailAddressAndAnIncorrectPassword()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_registeredEmail, _incorrectPassword);
    }

    [When("user submits the forgotten password form with an email address that is not registered")]
    public void UserSubmitsTheForgottenPasswordFormWithAnEmailAddressThatIsNotRegistered()
    {
        loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.ClickForgottenPasswordLink();
        loginPage.SubmitForgottenPassword(_unregisteredEmail);
    }

    [Then("the forgotten password page should show that no account matches that email address")]
    public void TheForgottenPasswordPageShouldShowThatNoAccountMatchesThatEmailAddress()
    {
        Assert.That(loginPage.GetErrorMessageText(), Does.Contain(_forgottenNotRegisteredMessage));
    }

    [Then("the email address field should still contain the value that was entered")]
    public void TheEmailAddressFieldShouldStillContainTheValueThatWasEntered()
    {
        Assert.That(loginPage.GetEmailFieldValue(), Does.Contain(_registeredEmail));
    }
}
