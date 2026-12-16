using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class LoginPage : BasePage
{
    // Re-verified live 2026-12-09 after the redesign (OpenCart 4 markup). The login and the
    // forgotten-password forms are submitted over AJAX: a rejected submission never reloads the
    // page, it prepends an alert to the global "#alert" box instead - and the theme removes that
    // alert again three seconds later. The server can take well over ten seconds to answer, so
    // the outcome is waited for with ajaxWait and the alert text is captured the moment it shows.
    private readonly By EmailField = By.Id("input-email");
    private readonly By PasswordField = By.Id("input-password");
    private readonly By LoginForm = By.Id("form-login");
    private readonly By LoginButton = By.CssSelector("#form-login button[type='submit']");
    private readonly By ErrorMessage = By.CssSelector("#alert .alert-danger");
    private readonly By SuccessMessage = By.CssSelector(".alert-success");
    private readonly By ForgottenPasswordLink = By.CssSelector("#form-login a[href*='route=account/forgotten']");
    private readonly By ContinueRegisterButton = By.CssSelector("a.btn.btn-primary[href*='route=account/register']");
    private readonly By ForgottenForm = By.Id("form-forgotten");
    private readonly By ForgottenSubmitButton = By.CssSelector("#form-forgotten button[type='submit']");
    private readonly By RegisterHeading = By.XPath("//h1[contains(text(),'Register Account')]");
    // The redesigned account page has no <h1> - "My Account" is the header of its first card.
    // Verified 2026-12-09 against a throwaway qa.specflow.*@example.com account.
    private readonly By MyAccountHeading = By.XPath("//div[@id='content']//h2[contains(text(),'My Account')]");
    // The account column's Logout link, shown only to a signed-in customer. Verified by the PRAC-29
    // runs of 2026-12-08 and 2026-12-09 (TestRuns/PRAC-29/*/plan.json): visible after login,
    // not visible after a failed one.
    private readonly By LogoutLink = By.CssSelector("#column-right a[href*='route=account/logout']");

    private const string _accountRoute = "route=account/account";
    private const string _loginRoute = "route=account/login";
    private readonly WebDriverWait ajaxWait;
    private string _lastErrorText = string.Empty;
    private string _lastSuccessText = string.Empty;

    public LoginPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public void NavigateToLoginPage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?{_loginRoute}");
        wait.Until(d => d.FindElement(LoginForm));
    }

    public void Login(string email, string password)
    {
        EnterTextInElement(EmailField, email);
        EnterTextInElement(PasswordField, password);
        ClickOnElement(LoginButton);
        ajaxWait.Until(d => d.Url.Contains(_accountRoute) || CaptureErrorMessage());
    }

    public void ClickForgottenPasswordLink()
    {
        ClickOnElement(ForgottenPasswordLink);
        // The login page has an "#input-email" too, so wait for the forgotten form itself.
        wait.Until(d => d.FindElement(ForgottenForm));
    }

    public void SubmitForgottenPassword(string email)
    {
        EnterTextInElement(EmailField, email);
        ClickOnElement(ForgottenSubmitButton);
        // An accepted request redirects to the login page; a rejected one raises an AJAX alert.
        ajaxWait.Until(d => d.Url.Contains(_loginRoute) || CaptureErrorMessage());
        if (driver.Url.Contains(_loginRoute))
        {
            // The confirmation is an alert that the theme removes again, so keep its text as soon as it shows.
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d => CaptureSuccessMessage());
            }
            catch (WebDriverTimeoutException)
            {
                // No confirmation shown - GetSuccessMessageText() returns "" and the step's assertion reports it.
            }
        }
    }

    public bool IsOnLoginPage()
    {
        return driver.Url.Contains(_loginRoute);
    }

    // Does not wait, so it can return false: a signed-out page has no Logout link at all.
    public bool IsSignedIn()
    {
        return driver.FindElements(LogoutLink).Any(e => e.Displayed);
    }

    public string GetSuccessMessageText()
    {
        return _lastSuccessText;
    }

    public void ClickContinueInNewCustomerSection()
    {
        ClickOnElement(ContinueRegisterButton);
        wait.Until(d => d.FindElement(RegisterHeading));
    }

    public string GetErrorMessageText()
    {
        if (_lastErrorText.Length == 0)
        {
            ajaxWait.Until(d => CaptureErrorMessage());
        }

        return _lastErrorText;
    }

    public string GetEmailFieldValue()
    {
        return driver.FindElement(EmailField).GetDomProperty("value") ?? string.Empty;
    }

    public string GetRegisterHeadingText()
    {
        return wait.Until(d => d.FindElement(RegisterHeading)).Text;
    }

    public string GetMyAccountHeadingText()
    {
        return wait.Until(d => d.FindElement(MyAccountHeading)).Text;
    }

    private bool CaptureSuccessMessage()
    {
        IWebElement? alert = driver.FindElements(SuccessMessage).FirstOrDefault();
        _lastSuccessText = alert?.Text.Trim() ?? string.Empty;
        return _lastSuccessText.Length > 0;
    }

    private bool CaptureErrorMessage()
    {
        // Deliberately does not wait - it is polled from inside ajaxWait, and the alert is
        // removed three seconds after it appears, so its text is kept as soon as it is seen.
        IWebElement? alert = driver.FindElements(ErrorMessage).FirstOrDefault();

        if (alert == null)
        {
            return false;
        }

        _lastErrorText = alert.Text.Trim();

        return _lastErrorText.Length > 0;
    }
}
