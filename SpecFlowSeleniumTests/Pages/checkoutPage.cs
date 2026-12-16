using OpenQA.Selenium;

// PRAC-27 - Proceed from the cart to checkout. Re-verified live 2026-12-09 (redesigned store, runs
// TestRuns/PRAC-27/20261208-174905 and 20261209-revised): checkout is a single page
// (route=checkout/checkout) with "Register Account" / "Guest Checkout" radios (#input-guest), the
// personal-details form (#input-firstname), shipping/payment method selectors and the confirm button.
// With an empty cart the same route shows only "Your shopping cart is empty!" and a "Continue" button.
// No filed bug affects this page.
public class CheckoutPage : BasePage
{
    private readonly By Content = By.Id("content");
    private readonly By CheckoutLink = By.CssSelector("#content a[href*='route=checkout/checkout']");
    private readonly By GuestCheckoutRadio = By.Id("input-guest");
    private readonly By CheckoutStepControls = By.CssSelector(
        "#input-guest, #input-firstname, #input-shipping-method, #input-payment-method, #button-shipping-methods, #button-payment-methods, #button-confirm");
    private readonly By FirstNameField = By.Id("input-firstname");

    private const string _checkoutRoute = "route=checkout/checkout";
    private const string _homeRoute = "route=common/home";

    public CheckoutPage(IWebDriver driver) : base(driver)
    {

    }

    public void NavigateToCheckoutPage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?{_checkoutRoute}");
        wait.Until(d => d.FindElement(Content).Displayed);
    }

    public bool HasCheckoutControlOnCartPage()
    {
        return driver.FindElements(CheckoutLink).Any(e => e.Displayed);
    }

    // Clicks a button-styled link in the cart page's content area by its visible label, then waits
    // for the browser to leave the cart page - readyState alone can still be "complete" on the old page.
    public void ClickCartActionButton(string buttonLabel)
    {
        By locator = buttonLabel == "Checkout"
            ? CheckoutLink
            : By.XPath($"//div[@id='content']//a[normalize-space()={XPathLiteral(buttonLabel)}]");
        IWebElement button;

        try
        {
            button = wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed))
                ?? throw new NoSuchElementException($"The cart page has no visible \"{buttonLabel}\" control.");
        }
        catch (WebDriverTimeoutException)
        {
            throw new NoSuchElementException($"The cart page has no visible \"{buttonLabel}\" control.");
        }

        string urlBefore = driver.Url;
        ScrollIntoViewInstantly(button);
        button.Click();
        wait.Until(d => d.Url != urlBefore);
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }

    public string GetContentText()
    {
        return wait.Until(d => d.FindElement(Content)).Text;
    }

    // Waits for the content area to show the text; returns false instead of throwing on timeout.
    public bool WaitForContentToShow(string text)
    {
        try
        {
            return wait.Until(d => d.FindElement(Content).Text.Contains(text));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool AreCheckoutStepsShown()
    {
        return driver.FindElements(CheckoutStepControls).Any(e => e.Displayed);
    }

    public bool IsOnCheckoutRoute()
    {
        return driver.Url.Contains(_checkoutRoute);
    }

    public bool IsCheckoutFormShown()
    {
        return WaitUntilTrue(d => d.FindElements(FirstNameField).Any(e => e.Displayed));
    }

    public bool IsHomepageLoaded()
    {
        return WaitUntilTrue(d => d.Url.Contains(_homeRoute));
    }

    public bool IsGuestCheckoutOptionAvailable()
    {
        return WaitUntilTrue(d => d.FindElements(GuestCheckoutRadio).Any(e => e.Displayed));
    }

    public bool IsGuestCheckoutSelected()
    {
        return driver.FindElement(GuestCheckoutRadio).Selected;
    }

    // "Register Account" is the other radio in "#input-guest"'s group. Its own id was not recorded
    // by the PRAC-27 runs, so it is found through the confirmed guest radio rather than guessed.
    // TODO(PRAC-27): replace with the register radio's own locator once confirmed on the live page.
    public bool IsRegisterAccountSelected()
    {
        IWebElement guestRadio = driver.FindElement(GuestCheckoutRadio);
        string group = guestRadio.GetAttribute("name") ?? "";

        if (group.Length == 0)
        {
            throw new NoSuchElementException("The \"Guest Checkout\" radio has no name, so its \"Register Account\" partner cannot be found.");
        }

        IList<IWebElement> otherRadios = driver.FindElements(By.XPath($"//input[@type='radio'][@name={XPathLiteral(group)}]"))
            .Where(radio => radio.GetAttribute("id") != "input-guest")
            .ToList();

        if (otherRadios.Count == 0)
        {
            throw new NoSuchElementException($"The checkout page has no other radio in the \"{group}\" group besides \"Guest Checkout\".");
        }

        return otherRadios.Any(radio => radio.Selected);
    }

    // A bool query must be able to return false: wait.Until throws on timeout instead.
    private bool WaitUntilTrue(Func<IWebDriver, bool> condition)
    {
        try
        {
            return wait.Until(condition);
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    // Quotes a value for use in an XPath expression, including values that contain an apostrophe.
    private static string XPathLiteral(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        if (!value.Contains('"'))
        {
            return $"\"{value}\"";
        }

        return "concat('" + value.Replace("'", "', \"'\", '") + "')";
    }
}
