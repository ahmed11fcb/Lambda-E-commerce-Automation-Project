using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

// Verified live 2026-12-09 (redesigned store): the Register Account form has First Name, Last Name,
// E-Mail, Password, a "Subscribe" newsletter switch and a Privacy Policy switch (input[name='agree']).
// It has no Telephone or Password Confirm field (PRAC-108, PRAC-109). The form posts over AJAX and,
// on success, redirects to the "Your Account Has Been Created!" page with the new customer signed in.
// Verified live 2026-12-16 (TestCaseRunner inspect): the success page's "Continue" button
// (#content a.btn.btn-primary) opens "My Account"; its "Edit your account information" link opens
// "My Account Information" (account/edit) with #input-firstname / #input-lastname.
public class RegisterPage : BasePage
{
    private readonly By RegisterForm = By.Id("form-register");
    private readonly By FirstNameField = By.Id("input-firstname");
    private readonly By LastNameField = By.Id("input-lastname");
    private readonly By EmailField = By.Id("input-email");
    private readonly By PasswordField = By.Id("input-password");
    private readonly By PrivacyPolicySwitch = By.CssSelector("#form-register input[name='agree']");
    private readonly By ContinueButton = By.CssSelector("#form-register button[type='submit']");
    private readonly By AccountCreatedHeading = By.XPath("//div[@id='content']//h1[contains(normalize-space(),'Your Account Has Been Created!')]");
    private readonly By ErrorMessages = By.CssSelector("#alert .alert-danger, #form-register .invalid-feedback.d-block");

    // PRAC-108 / PRAC-109: the story requires Telephone and Password Confirm, the live form has
    // neither. The OpenCart ids are used so the steps start working if the fields come back.
    private readonly By TelephoneField = By.Id("input-telephone");
    private readonly By PasswordConfirmField = By.Id("input-confirm");
    private readonly By NewsletterRadios = By.CssSelector("#form-register input[type='radio'][name='newsletter']");
    private readonly By AlertBox = By.Id("alert");
    private readonly By RegisterHeading = By.XPath("//div[@id='content']//h1[contains(normalize-space(),'Register Account')]");
    private readonly By SuccessContinueButton = By.CssSelector("#content a.btn.btn-primary");
    private readonly By EditAccountLink = By.XPath("//div[@id='content']//a[normalize-space()='Edit your account information']");
    private readonly By EditAccountHeading = By.XPath("//h1[normalize-space()='My Account Information']");

    private const string _successRoute = "route=account/success";
    private readonly WebDriverWait ajaxWait;
    private string _lastAlertText = string.Empty;
    private bool _javaScriptAlertOpened;

    public RegisterPage(IWebDriver driver) : base(driver)
    {
        // The store can take well over ten seconds to answer a form post.
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public void NavigateToRegisterPage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=account/register");
        wait.Until(d => d.FindElement(RegisterForm));
    }

    public void Register(string firstName, string lastName, string email, string password)
    {
        TypeInto(FirstNameField, firstName);
        TypeInto(LastNameField, lastName);
        TypeInto(EmailField, email);
        TypeInto(PasswordField, password);

        var agree = driver.FindElement(PrivacyPolicySwitch);
        if (!agree.Selected)
        {
            ScrollIntoViewInstantly(agree);
            agree.Click();
        }

        var submit = driver.FindElement(ContinueButton);
        ScrollIntoViewInstantly(submit);
        submit.Click();

        ajaxWait.Until(d => d.FindElements(AccountCreatedHeading).Count > 0
            || d.FindElements(ErrorMessages).Any(e => e.Displayed && e.Text.Length > 0));
        var errors = driver.FindElements(ErrorMessages).Where(e => e.Displayed && e.Text.Length > 0).Select(e => e.Text).ToList();
        if (driver.FindElements(AccountCreatedHeading).Count == 0)
        {
            throw new InvalidOperationException($"Registering {email} failed: {string.Join(" | ", errors)}");
        }
    }

    // Fills one form field by its label. A field the story requires but the live form lacks fails
    // fast with the bug that covers it, so the scenario stops on the real cause.
    public void FillField(string fieldLabel, string value)
    {
        By locator = GetFieldLocator(fieldLabel);
        if (driver.FindElements(locator).Count == 0)
        {
            string? bug = fieldLabel == "Telephone" ? "PRAC-108" : fieldLabel == "Password Confirm" ? "PRAC-109" : null;
            if (bug == null)
            {
                throw new NoSuchElementException($"The Register Account form has no \"{fieldLabel}\" field.");
            }

            throw new BlockedByBugException(
                $"The Register Account form has no \"{fieldLabel}\" field ({bug}: the story requires it, the live form lacks it).");
        }

        TypeInto(locator, value);
    }

    public void SetPrivacyPolicy(bool accepted)
    {
        var agree = driver.FindElement(PrivacyPolicySwitch);
        if (agree.Selected != accepted)
        {
            ScrollIntoViewInstantly(agree);
            agree.Click();
        }
    }

    public bool HasNewsletterRadios()
    {
        return driver.FindElements(NewsletterRadios).Count > 0;
    }

    public bool IsAnyNewsletterRadioSelected()
    {
        return driver.FindElements(NewsletterRadios).Any(r => r.Selected);
    }

    // choice is the radio's label, "Yes" or "No".
    public void SelectNewsletterRadio(string choice)
    {
        string value = choice == "Yes" ? "1" : "0";
        var radio = driver.FindElements(NewsletterRadios).First(r => r.GetAttribute("value") == value);
        ScrollIntoViewInstantly(radio);
        radio.Click();
    }

    // Clicks Continue and waits for the outcome: the success page, an alert, or a field error.
    // A form the browser's own validation rejects is never sent, so there is nothing to wait for.
    // The theme removes "#alert" messages after about three seconds, so the text is kept here.
    public void Submit()
    {
        _lastAlertText = string.Empty;
        var submit = driver.FindElement(ContinueButton);
        ScrollIntoViewInstantly(submit);
        bool formIsValid = (bool)((IJavaScriptExecutor)driver).ExecuteScript(
            "return document.getElementById('form-register').checkValidity();")!;
        submit.Click();
        if (!formIsValid)
        {
            return;
        }

        try
        {
            ajaxWait.Until(d => d.FindElements(AccountCreatedHeading).Count > 0 || CaptureAlert()
                || d.FindElements(ErrorMessages).Any(e => e.Displayed && e.Text.Length > 0));
        }
        catch (UnhandledAlertException)
        {
            // A value was run as script (PRAC-28 TC-26); WasJavaScriptAlertOpened() reports it.
            _javaScriptAlertOpened = true;
        }
    }

    // True when a JavaScript alert opened after Submit() or is open now. An open alert is
    // dismissed so the scenario's screenshot can still be taken.
    public bool WasJavaScriptAlertOpened()
    {
        try
        {
            driver.SwitchTo().Alert().Dismiss();
            _javaScriptAlertOpened = true;
        }
        catch (NoAlertPresentException)
        {
            // No alert open now.
        }

        return _javaScriptAlertOpened;
    }

    // From the account success page: "Continue" to My Account, whose address carries the customer_token
    // (verified 2026-12-21, DRAFT-ORDERS runs).
    public void ContinueToMyAccount()
    {
        var continueButton = wait.Until(d => d.FindElement(SuccessContinueButton));
        ScrollIntoViewInstantly(continueButton);
        continueButton.Click();
        wait.Until(d => d.Url.Contains("route=account/account") && d.Url.Contains("customer_token"));
    }

    // From the account success page: "Continue" to My Account, then "Edit your account information".
    public void OpenEditAccountFromSuccessPage()
    {
        var continueButton = wait.Until(d => d.FindElement(SuccessContinueButton));
        ScrollIntoViewInstantly(continueButton);
        continueButton.Click();
        var editLink = wait.Until(d => d.FindElement(EditAccountLink));
        ScrollIntoViewInstantly(editLink);
        editLink.Click();
        wait.Until(d => d.FindElement(EditAccountHeading));
    }

    // The value of "First Name" or "Last Name" on the account edit page.
    public string GetEditAccountFieldValue(string fieldLabel)
    {
        By locator = fieldLabel switch
        {
            "First Name" => FirstNameField,
            "Last Name" => LastNameField,
            _ => throw new ArgumentException($"The account edit page check covers \"First Name\" and \"Last Name\", not \"{fieldLabel}\"."),
        };
        return wait.Until(d => d.FindElement(locator)).GetDomProperty("value") ?? string.Empty;
    }

    public string GetLastAlertText()
    {
        return _lastAlertText;
    }

    public bool IsAccountCreated()
    {
        return driver.Url.Contains(_successRoute) && driver.FindElements(AccountCreatedHeading).Count > 0;
    }

    public bool IsOnRegisterPage()
    {
        return driver.FindElements(RegisterHeading).Count > 0 && driver.FindElements(RegisterForm).Count > 0;
    }

    // The field's own error line under the input ("#error-<field>"), or "" when none is shown.
    public string GetFieldErrorText(string fieldLabel)
    {
        string id = fieldLabel switch
        {
            "First Name" => "firstname",
            "Last Name" => "lastname",
            "E-Mail" => "email",
            "Telephone" => "telephone",
            "Password" => "password",
            "Password Confirm" => "confirm",
            _ => throw new ArgumentException($"Unknown Register Account field \"{fieldLabel}\"."),
        };
        var error = driver.FindElements(By.Id($"error-{id}")).FirstOrDefault(e => e.Displayed);
        return error?.Text.Trim() ?? string.Empty;
    }

    // The browser's native validation message for a field ("" when the field is valid).
    public string GetNativeValidationMessage(string fieldLabel)
    {
        var field = driver.FindElement(GetFieldLocator(fieldLabel));
        return ((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].validationMessage;", field)?.ToString() ?? string.Empty;
    }

    public string GetPageText()
    {
        return driver.FindElement(By.TagName("body")).Text;
    }

    public void LogOut()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=account/logout");
        wait.Until(d => d.FindElement(By.Id("content")));
    }

    private bool CaptureAlert()
    {
        var alert = driver.FindElements(AlertBox).FirstOrDefault();
        string text = alert?.Text.Trim() ?? string.Empty;
        if (text.Length > 0)
        {
            _lastAlertText = text;
        }

        return text.Length > 0;
    }

    private By GetFieldLocator(string fieldLabel)
    {
        return fieldLabel switch
        {
            "First Name" => FirstNameField,
            "Last Name" => LastNameField,
            "E-Mail" => EmailField,
            "Telephone" => TelephoneField,
            "Password" => PasswordField,
            "Password Confirm" => PasswordConfirmField,
            _ => throw new ArgumentException($"Unknown Register Account field \"{fieldLabel}\"."),
        };
    }

    private void TypeInto(By locator, string text)
    {
        var field = wait.Until(d => d.FindElement(locator));
        field.Clear();
        field.SendKeys(text);
    }
}
