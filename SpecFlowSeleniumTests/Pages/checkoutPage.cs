using OpenQA.Selenium;

// PRAC-27 - Proceed from the cart to checkout. Re-verified live 2026-12-09 (redesigned store, runs
// TestRuns/PRAC-27/20261208-174905 and 20261209-revised): checkout is a single page
// (route=checkout/checkout) with "Register Account" / "Guest Checkout" radios (#input-guest), the
// personal-details form (#input-firstname), shipping/payment method selectors and the confirm button.
// With an empty cart the same route shows only "Your shopping cart is empty!" and a "Continue" button.
// No filed bug affects this page.
// Checked live 2026-12-16 with TestCaseRunner (inspect/run, PRAC-26 TC-16 and PRAC-27 TC-08 to TC-10):
// - the order summary "#checkout-confirm" lists each product as "div.d-flex.align-items-center" with
//   a quantity badge link "a.me-4.flex-shrink-0" (text "2") and the name link "div.flex-fill > a";
//   its totals are table rows whose first cell reads "Sub-Total:", "Eco Tax (-2.00):", "VAT (20%):", "Total:".
// - a signed-in shopper's checkout has no "#input-guest" radio, and the header "My account" menu
//   (div.pg-nav-account) lists Login / Register / My Orders / Wishlist - no Logout link.
public class CheckoutPage : BasePage
{
    private readonly By Content = By.Id("content");
    private readonly By CheckoutLink = By.CssSelector("#content a[href*='route=checkout/checkout']");
    private readonly By GuestCheckoutRadio = By.Id("input-guest");
    private readonly By CheckoutStepControls = By.CssSelector(
        "#input-guest, #input-firstname, #input-shipping-method, #input-payment-method, #button-shipping-methods, #button-payment-methods, #button-confirm");
    private readonly By FirstNameField = By.Id("input-firstname");
    private readonly By OrderSummary = By.Id("checkout-confirm");
    private readonly By SummaryLineQuantity = By.XPath("./a[contains(@class,'flex-shrink-0')]");
    private readonly By AccountMenu = By.CssSelector("div.pg-nav-account > a.pg-nav-link");
    // Verified on the account page by the PRAC-29 runs (2026-12-08/09, loginPage.cs LogoutLink).
    private readonly By LogoutLink = By.CssSelector("a[href*='route=account/logout']");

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

    // Reloads the checkout page and waits for the new document, not the old one.
    public void RefreshCheckoutPage()
    {
        IWebElement oldContent = driver.FindElement(Content);
        driver.Navigate().Refresh();
        wait.Until(d => IsStale(oldContent));
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
        wait.Until(d => d.FindElement(Content).Displayed);
    }

    // True when the order summary lists the product; false (not an exception) when it does not.
    public bool HasOrderSummaryLine(string productName)
    {
        return WaitUntilTrue(d => d.FindElements(SummaryLineLocator(productName)).Any(e => e.Displayed));
    }

    public string GetOrderSummaryQuantity(string productName)
    {
        IWebElement line = wait.Until(d => d.FindElements(SummaryLineLocator(productName)).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException($"The checkout order summary has no line for \"{productName}\".");
        return line.FindElement(SummaryLineQuantity).Text.Trim();
    }

    // The value of an order-summary totals row by its label without the colon ("Sub-Total",
    // "Total"), or null when the summary has no such row.
    public string? GetOrderSummaryTotal(string label)
    {
        By cell = By.XPath($"//div[@id='checkout-confirm']//tr[td[1][normalize-space()={XPathLiteral(label + ":")}]]/td[2]");
        WaitUntilTrue(d => d.FindElements(cell).Count > 0);
        IList<IWebElement> cells = driver.FindElements(cell);
        return cells.Count > 0 ? cells[0].Text.Trim() : null;
    }

    public string GetOrderSummaryText()
    {
        return driver.FindElements(OrderSummary).FirstOrDefault()?.Text ?? "";
    }

    // Opens the header "My account" menu and reports whether it offers a Logout link.
    public bool IsLogoutShownInAccountMenu()
    {
        IWebElement menu = wait.Until(d => d.FindElement(AccountMenu));
        new OpenQA.Selenium.Interactions.Actions(driver).MoveToElement(menu).Perform();
        return WaitUntilTrue(d => d.FindElements(LogoutLink).Any(e => e.Displayed));
    }

    // Waits for the checkout page to finish rendering its order summary, then reports whether the
    // "Guest Checkout" radio is shown. Does not wait for the radio itself, so it can return false.
    public bool IsGuestCheckoutRadioShownOnLoadedPage()
    {
        WaitUntilTrue(d => d.FindElements(OrderSummary).Any(e => e.Displayed));
        return driver.FindElements(GuestCheckoutRadio).Any(e => e.Displayed);
    }

    private static By SummaryLineLocator(string productName)
    {
        return By.XPath("//div[@id='checkout-confirm']//div[contains(@class,'d-flex') and contains(@class,'align-items-center')]"
            + $"[div[contains(@class,'flex-fill')]/a[normalize-space()={XPathLiteral(productName)}]]");
    }

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.TagName; // throws once the element has been replaced
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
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
