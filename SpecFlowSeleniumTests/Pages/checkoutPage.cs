using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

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
// E2E journeys (TestCases/E2E-test-cases.md), placing orders checked live 2026-12-16 with TestCaseRunner
// inspect/run (plans e2e-inspect-*.json; orders placed with made-up @example.com data, iMac product 41):
// - guest: "#input-register" (default) / "#input-guest" radios; "#input-firstname", "#input-lastname",
//   "#input-email"; shipping address "#input-shipping-address-1", "-city", "-postcode", "#input-shipping-country",
//   "#input-shipping-zone"; "#button-register" (label "Continue") answers
//   "Success: Your guest account information has been saved!" in a "div.alert.alert-success".
// - signed in, no saved address: the shipping address form adds "#input-shipping-firstname" /
//   "#input-shipping-lastname"; "#button-shipping-address" answers "Success: You have changed shipping address!".
// - "#button-shipping-methods" opens a modal with "#input-shipping-method-flat-flat" ("Flat Shipping Rate - $8.00")
//   and "#button-shipping-method"; then "#input-shipping-method" reads "Flat Shipping Rate - $8.00".
// - "#button-payment-methods" opens a modal with "#input-payment-method-cod-cod" ("Cash On Delivery") and
//   "#button-payment-method"; then "#input-payment-method" reads "Cash On Delivery" and the summary's
//   "Confirm Order" button gets the id "#button-confirm".
// - "Confirm Order" lands on route=checkout/success, h1 "Your order has been placed!"; for a signed-in
//   shopper its text has a "my account" link to the account page (which keeps the customer_token).
// - MacBook (43) is offered no payment method at all ("No Payment options are available. Please contact
//   us for assistance!", E2E Open question 3), so the journeys buy iMac.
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
    // E2E journeys - each locator below was confirmed live 2026-12-16 (see the comment above the class).
    private readonly By LastNameField = By.Id("input-lastname");
    private readonly By EmailField = By.Id("input-email");
    private readonly By ShippingFirstNameField = By.Id("input-shipping-firstname");
    private readonly By ShippingLastNameField = By.Id("input-shipping-lastname");
    private readonly By ShippingAddress1Field = By.Id("input-shipping-address-1");
    private readonly By ShippingCityField = By.Id("input-shipping-city");
    private readonly By ShippingPostcodeField = By.Id("input-shipping-postcode");
    private readonly By ShippingCountrySelect = By.Id("input-shipping-country");
    private readonly By ShippingZoneSelect = By.Id("input-shipping-zone");
    private readonly By GuestDetailsContinueButton = By.Id("button-register");
    private readonly By ShippingAddressContinueButton = By.Id("button-shipping-address");
    private readonly By ChooseShippingMethodButton = By.Id("button-shipping-methods");
    private readonly By FlatRateShippingRadio = By.Id("input-shipping-method-flat-flat");
    private readonly By ShippingMethodContinueButton = By.Id("button-shipping-method");
    private readonly By ChosenShippingMethod = By.Id("input-shipping-method");
    private readonly By ChoosePaymentMethodButton = By.Id("button-payment-methods");
    private readonly By CashOnDeliveryRadio = By.Id("input-payment-method-cod-cod");
    private readonly By PaymentMethodContinueButton = By.Id("button-payment-method");
    private readonly By ChosenPaymentMethod = By.Id("input-payment-method");
    private readonly By ConfirmOrderButton = By.Id("button-confirm");
    private readonly By SuccessAlert = By.CssSelector("div.alert.alert-success");
    private readonly By PageHeading = By.CssSelector("#content h1");
    private readonly By ConfirmationMyAccountLink = By.XPath("//div[@id='content']//a[normalize-space()='my account']");

    private const string _checkoutRoute = "route=checkout/checkout";
    private const string _homeRoute = "route=common/home";
    private const string _successRoute = "route=checkout/success";
    private const string _accountRoute = "route=account/account";

    // Checkout sections post over AJAX and the store can take more than ten seconds to answer.
    private readonly WebDriverWait ajaxWait;

    public CheckoutPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    // Chooses the "Guest Checkout" radio and waits until it is selected.
    public void SelectGuestCheckout()
    {
        IWebElement radio = wait.Until(d => d.FindElements(GuestCheckoutRadio).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The checkout page has no visible \"Guest Checkout\" radio.");
        ScrollIntoViewInstantly(radio);
        radio.Click();
        ajaxWait.Until(d => d.FindElement(GuestCheckoutRadio).Selected);
    }

    public void FillPersonalDetails(string firstName, string lastName, string email)
    {
        TypeInto(FirstNameField, firstName);
        TypeInto(LastNameField, lastName);
        TypeInto(EmailField, email);
    }

    // Fills the shipping address. A signed-in shopper's form also asks for the recipient's name;
    // the guest form takes the name from the personal details, so those two fields are optional.
    public void FillShippingAddress(string firstName, string lastName, string address, string city, string postcode, string country, string region)
    {
        if (driver.FindElements(ShippingFirstNameField).Any(e => e.Displayed))
        {
            TypeInto(ShippingFirstNameField, firstName);
            TypeInto(ShippingLastNameField, lastName);
        }

        TypeInto(ShippingAddress1Field, address);
        TypeInto(ShippingCityField, city);
        TypeInto(ShippingPostcodeField, postcode);

        var countrySelect = new SelectElement(wait.Until(d => d.FindElement(ShippingCountrySelect)));
        if (countrySelect.SelectedOption.Text.Trim() != country)
        {
            countrySelect.SelectByText(country);
        }

        // The region list is reloaded for the chosen country, so the choice is retried until it sticks.
        ajaxWait.Until(d =>
        {
            var zoneSelect = new SelectElement(d.FindElement(ShippingZoneSelect));
            if (!zoneSelect.Options.Any(option => option.Text.Trim() == region))
            {
                return false;
            }

            zoneSelect.SelectByText(region);
            return new SelectElement(d.FindElement(ShippingZoneSelect)).SelectedOption.Text.Trim() == region;
        });
    }

    // Clicks the guest form's "Continue" and returns the success alert, or the field errors when
    // the store rejects the details ("" if neither shows).
    public string SubmitGuestDetails()
    {
        return SubmitSectionAndCaptureAnswer(GuestDetailsContinueButton);
    }

    // Clicks the signed-in shipping address form's "Continue" and returns the answer, as above.
    public string SubmitShippingAddress()
    {
        return SubmitSectionAndCaptureAnswer(ShippingAddressContinueButton);
    }

    // Opens the shipping method modal, chooses "Flat Shipping Rate" and waits for the choice to show.
    public void ChooseFlatRateShipping()
    {
        ChooseMethodInModal(ChooseShippingMethodButton, FlatRateShippingRadio, ShippingMethodContinueButton, ChosenShippingMethod);
    }

    // Opens the payment method modal, chooses "Cash On Delivery" and waits for "Confirm Order".
    public void ChooseCashOnDeliveryPayment()
    {
        ChooseMethodInModal(ChoosePaymentMethodButton, CashOnDeliveryRadio, PaymentMethodContinueButton, ChosenPaymentMethod);
        wait.Until(d => d.FindElements(ConfirmOrderButton).Any(e => e.Displayed));
    }

    public string GetChosenShippingMethod()
    {
        return driver.FindElements(ChosenShippingMethod).FirstOrDefault()?.GetDomProperty("value") ?? "";
    }

    public string GetChosenPaymentMethod()
    {
        return driver.FindElements(ChosenPaymentMethod).FirstOrDefault()?.GetDomProperty("value") ?? "";
    }

    // Clicks "Confirm Order" and waits for the order confirmation page.
    public void ConfirmOrder()
    {
        IWebElement button = wait.Until(d => d.FindElements(ConfirmOrderButton).FirstOrDefault(e => e.Displayed && e.Enabled))
            ?? throw new NoSuchElementException("The checkout page has no enabled \"Confirm Order\" button.");
        ScrollIntoViewInstantly(button);
        ClickRetryingWhenIntercepted(button);
        ajaxWait.Until(d => d.Url.Contains(_successRoute) && d.FindElements(PageHeading).Count > 0);
    }

    // The confirmation page's "my account" link keeps the customer_token, unlike the header (PRAC-111).
    public void OpenAccountFromOrderConfirmation()
    {
        IWebElement link = wait.Until(d => d.FindElements(ConfirmationMyAccountLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The order confirmation page has no \"my account\" link.");
        ScrollIntoViewInstantly(link);
        link.Click();
        ajaxWait.Until(d => d.Url.Contains(_accountRoute));
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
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

    private void TypeInto(By locator, string text)
    {
        IWebElement field = wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException($"The checkout page has no visible field {locator}.");
        ScrollIntoViewInstantly(field);
        field.Clear();
        field.SendKeys(text);
    }

    // Clicks a section's "Continue" and captures the success alert the moment it shows: the theme
    // removes alerts after about three seconds. Returns "" when no success alert appeared.
    private string SubmitSectionAndCaptureAnswer(By continueButton)
    {
        IList<IWebElement> earlierAlerts = driver.FindElements(SuccessAlert);
        IWebElement button = wait.Until(d => d.FindElements(continueButton).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException($"The checkout page has no visible \"Continue\" button {continueButton}.");
        ScrollIntoViewInstantly(button);
        ClickRetryingWhenIntercepted(button);

        string answer = "";
        try
        {
            ajaxWait.Until(d =>
            {
                IWebElement? alert = d.FindElements(SuccessAlert).FirstOrDefault(a => !earlierAlerts.Contains(a) && a.Displayed);
                answer = alert == null ? "" : string.Join(" ", alert.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                return answer.Length > 0;
            });
        }
        catch (WebDriverTimeoutException)
        {
            // Rejected or unanswered - the step's assertion reports the empty answer.
        }

        return answer;
    }

    // Opens a method modal, picks the radio, confirms it and waits until the chosen method shows in the page.
    private void ChooseMethodInModal(By openButton, By radio, By continueButton, By chosenMethod)
    {
        IWebElement opener = wait.Until(d => d.FindElements(openButton).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException($"The checkout page has no visible \"Choose\" button {openButton}.");
        ScrollIntoViewInstantly(opener);
        ClickRetryingWhenIntercepted(opener);

        IWebElement option;
        try
        {
            option = ajaxWait.Until(d => d.FindElements(radio).FirstOrDefault(e => e.Displayed));
        }
        catch (WebDriverTimeoutException)
        {
            throw new NoSuchElementException($"The method dialog did not offer {radio} - the page reads: {GetContentText()}");
        }

        ClickRetryingWhenIntercepted(option);
        IWebElement confirm = wait.Until(d => d.FindElements(continueButton).FirstOrDefault(e => e.Displayed));
        ClickRetryingWhenIntercepted(confirm);
        ajaxWait.Until(d => !string.IsNullOrEmpty(d.FindElement(chosenMethod).GetDomProperty("value"))
            && !d.FindElements(continueButton).Any(e => e.Displayed));
    }

    // A toast or the closing modal can cover the control for a moment, so the click is retried.
    private void ClickRetryingWhenIntercepted(IWebElement element)
    {
        var clickWait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        clickWait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException));
        clickWait.Until(_ =>
        {
            element.Click();
            return true;
        });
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
