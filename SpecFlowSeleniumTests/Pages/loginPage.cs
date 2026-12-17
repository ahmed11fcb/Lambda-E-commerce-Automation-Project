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
    // Verified live 2026-12-16 (TestCaseRunner inspect): the account column's "Order History" link
    // opens account/order with the customer_token, and that page's only <h1> reads "Orders" - it
    // stays signed in after a refresh. The Login page's "Returning Customer" heading is
    // "#form-login > h2"; its E-Mail Address input is type "text", Password is type "password".
    // The forgotten-password E-Mail Address input is type "text" too (no browser validation).
    private readonly By OrderHistoryLink = By.CssSelector("#column-right a[href*='route=account/order']");
    private readonly By PageHeading = By.TagName("h1");
    private readonly By ReturningCustomerHeading = By.CssSelector("#form-login > h2");
    // E2E TC-01, confirmed live 2026-12-16 (TestCaseRunner run of e2e-inspect-verify.json, case V3): the
    // "Orders" page lists one "#content table tbody tr" per order; its cells read Order ID ("#45374"),
    // No. of Products, Status ("Pending"), Total ("$348.00"), Date Added, then a "View" link (aria-label).
    private readonly By OrderHistoryRows = By.CssSelector("#content table tbody tr");
    private readonly By OrderHistoryRowTotal = By.XPath("./td[4]");

    private const string _accountRoute = "route=account/account";
    private const string _loginRoute = "route=account/login";
    private const string _orderRoute = "route=account/order";
    private const string _forgottenRoute = "route=account/forgotten";
    private readonly WebDriverWait ajaxWait;
    private string _lastErrorText = string.Empty;
    private string _lastSuccessText = string.Empty;
    private bool _javaScriptAlertOpened;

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

    // Clears both fields before typing, so it can be repeated on the same page (Login() appends).
    // Waits for the account page or a new error alert; the alert of an earlier attempt can still
    // be on screen, so only an alert that was not there before the click counts. A JavaScript
    // alert or no outcome at all is left for the step's assertions.
    public void AttemptLogin(string email, string password)
    {
        _lastErrorText = string.Empty;
        var earlierAlerts = driver.FindElements(ErrorMessage).ToList();
        TypeInto(EmailField, email);
        TypeInto(PasswordField, password);
        ClickLoginButton();
        try
        {
            ajaxWait.Until(d => d.Url.Contains(_accountRoute) || CaptureNewErrorMessage(earlierAlerts));
        }
        catch (UnhandledAlertException)
        {
            _javaScriptAlertOpened = true;
        }
        catch (WebDriverTimeoutException)
        {
            // Neither the account page nor an error: the assertions report what is on screen.
        }
    }

    // True when a JavaScript alert opened after AttemptLogin() or is open now. An open alert is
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

    // The error captured by the last submission, without waiting ("" when none was shown).
    public string GetLastErrorText()
    {
        return _lastErrorText;
    }

    public void TypePassword(string password)
    {
        TypeInto(PasswordField, password);
    }

    public string GetPasswordFieldValue()
    {
        return driver.FindElement(PasswordField).GetDomProperty("value") ?? string.Empty;
    }

    public string GetPasswordFieldType()
    {
        return driver.FindElement(PasswordField).GetDomAttribute("type") ?? string.Empty;
    }

    public void OpenOrderHistory()
    {
        var link = wait.Until(d => d.FindElement(OrderHistoryLink));
        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url.Contains(_orderRoute) && d.FindElements(PageHeading).Count > 0);
    }

    // The Total cell of every order on the Orders page, top to bottom (empty when there are none).
    public IList<string> GetOrderHistoryTotals()
    {
        wait.Until(d => d.Url.Contains(_orderRoute) && d.FindElements(PageHeading).Count > 0);
        return driver.FindElements(OrderHistoryRows)
            .Select(row => row.FindElements(OrderHistoryRowTotal).FirstOrDefault()?.Text.Trim() ?? "")
            .ToList();
    }

    public bool IsOnOrderHistoryPageWithSessionToken()
    {
        return driver.Url.Contains(_orderRoute) && driver.Url.Contains("customer_token");
    }

    public void RefreshPage()
    {
        var oldHeading = driver.FindElement(PageHeading);
        driver.Navigate().Refresh();
        wait.Until(d =>
        {
            try
            {
                _ = oldHeading.TagName;
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
        wait.Until(d => d.FindElement(PageHeading));
    }

    public string GetPageHeadingText()
    {
        return wait.Until(d => d.FindElement(PageHeading)).Text.Trim();
    }

    public void LogOutByRoute()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=account/logout");
        wait.Until(d => d.Url.Contains("route=account/logout") && d.FindElements(By.Id("content")).Count > 0);
    }

    public void GoBack()
    {
        string before = driver.Url;
        driver.Navigate().Back();
        wait.Until(d => d.Url != before);
    }

    // Signed out, the store answers the account route with the Login page.
    public void OpenAccountPageByRoute()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?{_accountRoute}");
        wait.Until(d => d.FindElements(LoginForm).Count > 0 || d.FindElements(MyAccountHeading).Count > 0);
    }

    // Does not wait, so it can return false.
    public bool IsReturningCustomerSectionShown()
    {
        bool heading = driver.FindElements(ReturningCustomerHeading).Any(e => e.Displayed && e.Text.Contains("Returning Customer"));
        bool email = driver.FindElements(EmailField).Any(e => e.Displayed);
        bool password = driver.FindElements(PasswordField).Any(e => e.Displayed);
        return heading && email && password;
    }

    // Does not wait, so it can return false.
    public bool IsMyAccountHeadingShown()
    {
        return driver.FindElements(MyAccountHeading).Any(e => e.Displayed);
    }

    // For requests whose response is not agreed (PRAC-29 TC-20, TC-21): waits for the redirect to
    // the Login page or an error alert, and records nothing when neither comes.
    public void TrySubmitForgottenPassword(string email)
    {
        _lastErrorText = string.Empty;
        _lastSuccessText = string.Empty;
        TypeInto(EmailField, email);
        var submit = driver.FindElement(ForgottenSubmitButton);
        ScrollIntoViewInstantly(submit);
        submit.Click();
        try
        {
            ajaxWait.Until(d => d.Url.Contains(_loginRoute) || CaptureErrorMessage());
        }
        catch (WebDriverTimeoutException)
        {
            return;
        }

        if (driver.Url.Contains(_loginRoute))
        {
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d => CaptureSuccessMessage());
            }
            catch (WebDriverTimeoutException)
            {
                // No confirmation shown.
            }
        }
    }

    public bool IsOnForgottenPasswordPage()
    {
        return driver.Url.Contains(_forgottenRoute);
    }

    // Does not wait, so it can return false.
    public bool IsSuccessAlertShown()
    {
        return driver.FindElements(SuccessMessage).Any(e => e.Displayed && e.Text.Trim().Length > 0);
    }

    private void ClickLoginButton()
    {
        var button = driver.FindElement(LoginButton);
        ScrollIntoViewInstantly(button);
        try
        {
            button.Click();
        }
        catch (ElementClickInterceptedException)
        {
            // The alert of an earlier attempt can cover the button until the theme removes it.
            wait.Until(d =>
            {
                try
                {
                    d.FindElement(LoginButton).Click();
                    return true;
                }
                catch (ElementClickInterceptedException)
                {
                    return false;
                }
            });
        }
    }

    private bool CaptureNewErrorMessage(IList<IWebElement> earlierAlerts)
    {
        IWebElement? alert = driver.FindElements(ErrorMessage).FirstOrDefault(a => !earlierAlerts.Contains(a));
        if (alert == null)
        {
            return false;
        }

        _lastErrorText = alert.Text.Trim();
        return _lastErrorText.Length > 0;
    }

    private void TypeInto(By locator, string text)
    {
        var field = wait.Until(d => d.FindElement(locator));
        field.Clear();
        field.SendKeys(text);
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
