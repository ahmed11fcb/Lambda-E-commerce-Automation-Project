using OpenQA.Selenium;

public class CartPage : BasePage
{
    // Re-verified live 2026-12-09: the line items sit in "#shopping-cart", which the cart
    // page's own scripts reload in place; the totals are in the same table's <tfoot>.
    private readonly By CartLineItems = By.CssSelector("#shopping-cart table.table-bordered tbody tr");

    // PRAC-26 (verified by the 2026-12-09 runner pass): each line is a row of "#output-cart" with
    // its own quantity form - td[2] product name (+ "***" when over stock), td[4] unit price,
    // td[5] line total; "Update" posts to cart.edit for that line only, "Remove" links to cart.remove.
    // 2026-12-16: opening index.php?route=common/home directly was checked live (TC-15). How the
    // cart treats "-1", "1.5" and " 2 " is not recorded (Open question 6, TC-13/TC-17/TC-18).
    private readonly By CartContent = By.Id("content");
    private readonly By CartRows = By.XPath("//div[@id='output-cart']//tbody/tr");
    private readonly By LineTable = By.CssSelector("#output-cart table");
    private readonly By RowQuantityInput = By.XPath(".//input[@name='quantity']");
    private readonly By RowUpdateButton = By.XPath(".//button[contains(@formaction,'cart.edit')]");
    private readonly By RowRemoveControl = By.XPath(".//a[contains(@href,'cart.remove')] | .//button[contains(@formaction,'cart.remove')]");
    // Validation alerts/messages, excluding the over-stock warning and its "***" marker - the
    // locator the PRAC-26 TC-07/TC-08 plans used (TestRuns/PRAC-26/20261209-revised/plan.json).
    private readonly By ValidationMessages = By.XPath(
        "//div[contains(@class,'alert-danger') or contains(@class,'alert-warning') or contains(@class,'invalid-feedback') or contains(@class,'text-danger')]"
        + "[not(contains(.,'Products marked with ***'))][not(normalize-space()='***')]");
    private readonly By HeaderBar = By.CssSelector("header.pg-header");
    private readonly By ProductAddToCartButton = By.CssSelector("#button-cart");
    private readonly By AddToCartSuccess = By.CssSelector("#alert .alert-success");
    // The store's alert and toast containers (CLAUDE.md "Live-site facts", 2026-12-09); their
    // messages vanish after about three seconds, so they are read while the update is pending.
    private readonly By AlertAreas = By.CssSelector("#alert, #notification-box-top, #notification-box-bottom");

    private const string _cartRoute = "route=checkout/cart";
    // Opening "index.php?route=common/home" directly lands on that URL with the "Your Store"
    // title - checked live 2026-12-16 with TestCaseRunner (PRAC-26 TC-15).
    private const string _homeRoute = "route=common/home";

    public CartPage(IWebDriver driver) : base(driver)
    {

    }

    public void NavigateToCart()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=checkout/cart");
        wait.Until(d => d.FindElements(CartLineItems).Count > 0);
    }

    public string GetCartContentsText()
    {
        // Each line item renders the product name as a link with the chosen options listed
        // beneath it as "<option name>: <chosen value>" lines, so one row's text carries both.
        return string.Join(" | ", wait.Until(d => d.FindElements(CartLineItems)).Select(row => row.Text));
    }

    // Opens the cart page whether or not it has items (NavigateToCart waits for at least one line).
    public void OpenCartPage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=checkout/cart");
        wait.Until(d => d.FindElement(CartContent).Displayed);
    }

    public void AddProductToCart(int productId)
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/product&product_id={productId}");
        var button = wait.Until(d => d.FindElement(ProductAddToCartButton));
        ScrollIntoViewInstantly(button);
        button.Click();
        wait.Until(d => d.FindElements(AddToCartSuccess).Count > 0);
    }

    public void RefreshCartPage()
    {
        driver.Navigate().Refresh();
        wait.Until(d => d.FindElement(CartContent).Displayed);
    }

    public void ChangeQuantity(string productName, string quantity)
    {
        EnterQuantity(productName, quantity);
        ClickUpdate(productName);
    }

    // Clears the line's quantity field and types the new value, without applying it.
    public void EnterQuantity(string productName, string quantity)
    {
        var input = GetRow(productName).FindElement(RowQuantityInput);
        ScrollIntoViewInstantly(input);
        input.Clear();
        input.SendKeys(quantity);
    }

    // Clicks the line's own "Update" control (each line is its own form since 2026-12-09).
    public void ClickUpdate(string productName)
    {
        var row = GetRow(productName);
        var update = row.FindElement(RowUpdateButton);
        ScrollIntoViewInstantly(update);
        update.Click();
        WaitForCartReload(row);
    }

    // Types a quantity and clicks the line's "Update" without assuming the outcome (PRAC-26 Open
    // question 6: "-1", "1.5" and " 2 " are not agreed yet). Waits for the line to reload, but a
    // rejected value may leave it in place, so a timeout is not an error. Returns any alert or
    // toast text seen meanwhile ("" when none).
    public string SubmitQuantity(string productName, string quantity)
    {
        EnterQuantity(productName, quantity);
        var row = GetRow(productName);
        var update = row.FindElement(RowUpdateButton);
        ScrollIntoViewInstantly(update);
        update.Click();

        string alertText = "";
        try
        {
            wait.Until(d =>
            {
                string text = GetAlertText();
                if (text.Length > 0)
                {
                    alertText = text;
                }

                return IsStale(row);
            });
        }
        catch (WebDriverTimeoutException)
        {
            // The line was not reloaded: the value may have been rejected in place.
        }

        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
        string after = GetAlertText();
        return after.Length > 0 ? after : alertText;
    }

    // Opens the home page by its route, to navigate away from the cart.
    public void OpenHomePage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?{_homeRoute}");
        wait.Until(d => d.Url.Contains(_homeRoute)
            && ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }

    // Browser Back from the checkout page to the cart page.
    public void GoBackToCartPage()
    {
        driver.Navigate().Back();
        wait.Until(d => d.Url.Contains(_cartRoute)
            && ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
        wait.Until(d => d.FindElement(CartContent).Displayed);
    }

    // Opens the cart page in a new tab of the same browser session and returns the handle of
    // the tab that was active before, so the caller can switch back to it.
    public string OpenCartPageInNewTab()
    {
        string originalTab = driver.CurrentWindowHandle;
        driver.SwitchTo().NewWindow(WindowType.Tab);
        OpenCartPage();
        return originalTab;
    }

    public void SwitchToTab(string windowHandle)
    {
        driver.SwitchTo().Window(windowHandle);
        wait.Until(d => d.FindElement(CartContent).Displayed);
    }

    public void RemoveProduct(string productName)
    {
        var row = GetRow(productName);
        var remove = row.FindElement(RowRemoveControl);
        ScrollIntoViewInstantly(remove);
        remove.Click();
        WaitForCartReload(row);
    }

    public bool HasLine(string productName)
    {
        return driver.FindElements(RowLocator(productName)).Count > 0;
    }

    public string GetQuantity(string productName)
    {
        return GetRow(productName).FindElement(RowQuantityInput).GetAttribute("value") ?? "";
    }

    public string GetQuantityInputType(string productName)
    {
        return GetRow(productName).FindElement(RowQuantityInput).GetAttribute("type") ?? "";
    }

    public string GetUnitPrice(string productName)
    {
        return GetRow(productName).FindElement(By.XPath("./td[4]")).Text.Trim();
    }

    public string GetLineTotal(string productName)
    {
        return GetRow(productName).FindElement(By.XPath("./td[5]")).Text.Trim();
    }

    public string GetProductCellText(string productName)
    {
        return GetRow(productName).FindElement(By.XPath("./td[2]")).Text;
    }

    public int GetLineCount()
    {
        return driver.FindElements(CartRows).Count;
    }

    // Returns null when the cart has no totals table (the empty cart page renders none).
    public string? GetTotal(string label)
    {
        var cells = driver.FindElements(By.XPath(
            $"//tfoot[@id='checkout-total']/tr[td[1][normalize-space()={XPathLiteral(label)}]]/td[2]"));
        return cells.Count > 0 ? cells[0].Text.Trim() : null;
    }

    public bool IsLineTableShown()
    {
        return driver.FindElements(LineTable).Count > 0;
    }

    public IList<string> GetValidationMessages()
    {
        return driver.FindElements(ValidationMessages).Where(m => m.Displayed).Select(m => m.Text.Trim()).ToList();
    }

    // Waits for the cart content to show the text; returns false instead of throwing on timeout.
    public bool WaitForContentToShow(string text)
    {
        try
        {
            return wait.Until(d => d.FindElement(CartContent).Text.Contains(text));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string GetContentText()
    {
        return driver.FindElement(CartContent).Text;
    }

    public string GetPageText()
    {
        return driver.FindElement(By.TagName("body")).Text;
    }

    public bool IsContinueLinkToHomeShown(string label)
    {
        return driver.FindElements(By.XPath(
                $"//div[@id='content']//a[normalize-space()={XPathLiteral(label)}][contains(@href,'route=common/home')]"))
            .Any(link => link.Displayed);
    }

    public string GetHeaderText()
    {
        return driver.FindElement(HeaderBar).Text;
    }

    private IWebElement GetRow(string productName)
    {
        try
        {
            return wait.Until(d => d.FindElements(RowLocator(productName)).FirstOrDefault())
                ?? throw new NoSuchElementException($"The cart has no line for \"{productName}\".");
        }
        catch (WebDriverTimeoutException)
        {
            throw new NoSuchElementException($"The cart has no line for \"{productName}\".");
        }
    }

    private static By RowLocator(string productName)
    {
        return By.XPath($"//div[@id='output-cart']//tbody/tr[td[2]/a[normalize-space()={XPathLiteral(productName)}]]");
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

    // Visible alert and toast text, whitespace-normalised (toast text spans lines).
    // Returns "" when an alert is replaced while it is being read.
    private string GetAlertText()
    {
        try
        {
            string text = string.Join(" | ", driver.FindElements(AlertAreas)
                .Where(area => area.Displayed)
                .Select(area => area.Text.Trim())
                .Where(t => t.Length > 0));
            return string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
        catch (StaleElementReferenceException)
        {
            return "";
        }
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

    // The cart re-renders after an update/remove; wait for the old row to go stale, then for the
    // page to settle (the remaining content is replaced in place).
    private void WaitForCartReload(IWebElement oldRow)
    {
        wait.Until(d => IsStale(oldRow));
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }
}
