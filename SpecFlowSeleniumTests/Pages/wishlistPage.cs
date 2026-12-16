using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

// PRAC-30 - Wishlist. Verified by the 2026-12-08 runner pass (TestRuns/PRAC-30/20261208-174905):
// - product page: button[aria-label='Add to Wish List']; the result is a toast in
//   "#notification-box-top" ("Success: You have added iMac to your wish list!" + a "Wish List (N)" link);
// - header: a[title='Wish List'] heart icon with no count (Open question 4); for a signed-in shopper
//   it logs them out with "Invalid token session" (PRAC-111);
// - the account links carry customer_token: a[href*='route=account/wishlist'][href*='customer_token'];
// - Wishlist page: h1 "My Wishlist", rows in "#wishlist" with an "Add to Cart" button and a "Remove"
//   link per row; "Remove" currently logs the shopper out (PRAC-112); empty state "Your wish list is empty.";
// - category tiles have no "Add to Wish List" control (PRAC-105);
// - a guest's "Add to Wish List" shows "You must login or create an account to save iMac to your wish list!"
//   (SpecFlow run 2026-12-14).
// Verified live 2026-12-16 with a Selenium probe on a throwaway qa.wishlist.*@example.com account (TC-17-TC-22):
// - on a product page the only customer_token links are the toast's; the Wishlist page's right column
//   has a token "My Account" link, and the My Account page's right column a token "Wish List" link;
// - a Wishlist row's product name is a link to the SEO product URL ("/imac?route=product/product"),
//   which carries no product_id; the product page shows the id in "#form-product input[name='product_id']"
//   and the name in "#content h1";
// - "Add to Cart" on a Wishlist row put one iMac (quantity 1) in the cart and left it in the wishlist.
public class WishlistPage : BasePage
{
    private readonly By ProductAddToWishlistButton = By.CssSelector("button[aria-label='Add to Wish List']");
    private readonly By Notification = By.XPath("//*[@id='notification-box-top' or @id='notification-box-bottom' or @id='alert'][normalize-space(.)!='']");
    private readonly By HeaderWishlistLink = By.CssSelector("header a[title='Wish List']");
    private readonly By TokenWishlistLink = By.CssSelector("a[href*='route=account/wishlist'][href*='customer_token']");
    private readonly By WishlistHeading = By.XPath("//div[@id='content']//h1[normalize-space()='My Wishlist']");
    private readonly By Content = By.Id("content");
    private readonly By WishlistList = By.Id("wishlist");
    private readonly By AccountColumnWishlistLink = By.CssSelector("#column-right a[href*='route=account/wishlist'][href*='customer_token']");
    private readonly By AccountColumnMyAccountLink = By.CssSelector("#column-right a[href*='route=account/account'][href*='customer_token']");
    private readonly By ProductPageIdInput = By.CssSelector("#form-product input[name='product_id']");
    private readonly By ProductPageHeading = By.CssSelector("#content h1");

    private const string _loginRoute = "route=account/login";
    private const string _accountRoute = "route=account/account";
    private const string _productRoute = "route=product/product";
    private readonly WebDriverWait ajaxWait;
    private string _lastNotificationText = string.Empty;

    public WishlistPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public void AddToWishlistFromProductPage(int productId)
    {
        GoTo($"index.php?route=product/product&product_id={productId}");
        var button = wait.Until(d => d.FindElements(ProductAddToWishlistButton).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The product page has no visible \"Add to Wish List\" button.");
        ScrollIntoViewInstantly(button);
        button.Click();
        WaitForNotification("wish list");
    }

    public void AddToWishlistFromListingPage(string categoryPath, string productName)
    {
        GoTo($"index.php?route=product/category&path={categoryPath}");
        var tile = wait.Until(d => d.FindElements(By.XPath(
                $"//div[contains(@class,'product-thumb')][.//h4/a[normalize-space()={XPathLiteral(productName)}]]")).FirstOrDefault())
            ?? throw new NoSuchElementException($"The category page has no \"{productName}\" tile.");
        var button = tile.FindElements(By.XPath(
                ".//*[@aria-label='Add to Wish List' or @title='Add to Wish List' or @data-bs-original-title='Add to Wish List']"))
            .FirstOrDefault()
            ?? throw new BlockedByBugException(
                $"The \"{productName}\" tile has no \"Add to Wish List\" control (PRAC-105: listing tiles lost their action buttons).");
        // Tile actions are revealed on hover, so hover the tile and click only a displayed control.
        ScrollIntoViewInstantly(tile);
        new Actions(driver).MoveToElement(tile).Perform();
        try
        {
            wait.Until(_ => button.Displayed);
        }
        catch (WebDriverTimeoutException)
        {
            throw new ElementNotInteractableException(
                $"The \"{productName}\" tile's \"Add to Wish List\" control stayed hidden after hovering the tile.");
        }

        button.Click();
        WaitForNotification("wish list");
    }

    // Tries to add as a guest; returns without failing when the site shows nothing (Open question 1).
    public void TryAddToWishlistAsGuest(int productId)
    {
        _lastNotificationText = string.Empty;
        GoTo($"index.php?route=product/product&product_id={productId}");
        var button = wait.Until(d => d.FindElements(ProductAddToWishlistButton).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The product page has no visible \"Add to Wish List\" button.");
        ScrollIntoViewInstantly(button);
        button.Click();
        // The toast can be replaced while it is read, so stale elements are ignored while polling.
        var guestWait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        guestWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        try
        {
            guestWait.Until(d => d.Url.Contains(_loginRoute) || CaptureNotification("wish list"));
        }
        catch (WebDriverTimeoutException)
        {
            // No prompt and no redirect - the Then step reports it.
        }
    }

    // The way a shopper opens it: the header heart icon.
    public void OpenWishlistFromHeader()
    {
        var link = wait.Until(d => d.FindElements(HeaderWishlistLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The header has no visible \"Wish List\" link.");
        // After a product page the window is scrolled down and the header is off-screen.
        ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo({top: 0, behavior: 'instant'});");
        string oldUrl = driver.Url;
        var oldPage = driver.FindElement(By.TagName("html"));
        // The add-to-wishlist toast sits over the header icons for a few seconds; retry until it has gone.
        var clickWait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        clickWait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException));
        clickWait.Until(_ =>
        {
            link.Click();
            return true;
        });
        // readyState is still "complete" on the old page right after the click, so wait for the
        // navigation itself (new URL or the old document gone) before waiting for the load.
        ajaxWait.Until(d => d.Url != oldUrl || IsStale(oldPage));
        WaitForPageLoad();
    }

    // Opens it through the account link that carries the session token (the header link drops
    // it, PRAC-111), for steps whose subject is the Wishlist page itself rather than how to reach it.
    public void OpenWishlistWithSessionToken()
    {
        string href = wait.Until(d => d.FindElements(TokenWishlistLink).Select(e => e.GetAttribute("href")).FirstOrDefault(h => !string.IsNullOrEmpty(h)))
            ?? throw new NoSuchElementException("No account link to the Wishlist page with a customer_token was found.");
        driver.Navigate().GoToUrl(href);
        wait.Until(d => d.FindElements(WishlistHeading).Count > 0 || d.Url.Contains(_loginRoute));
    }

    // From a page whose toast still carries the token: Wishlist page, then its right-column "My Account".
    public void OpenMyAccountWithSessionToken()
    {
        OpenWishlistWithSessionToken();
        var link = wait.Until(d => d.FindElements(AccountColumnMyAccountLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The Wishlist page has no \"My Account\" link with a customer_token.");
        ClickAndWaitForNavigation(link, d => d.Url.Contains(_accountRoute) || d.Url.Contains(_loginRoute));
    }

    // The My Account page's right-column "Wish List" link, which keeps the customer_token.
    public void OpenWishlistFromMyAccount()
    {
        var link = wait.Until(d => d.FindElements(AccountColumnWishlistLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The My Account page has no \"Wish List\" link with a customer_token.");
        ClickAndWaitForNavigation(link, d => d.FindElements(WishlistHeading).Count > 0 || d.Url.Contains(_loginRoute));
    }

    public void OpenProductFromWishlistRow(string productName)
    {
        var link = GetRow(productName).FindElement(By.XPath($".//td/a[normalize-space()={XPathLiteral(productName)}]"));
        ClickAndWaitForNavigation(link, d => d.Url.Contains(_productRoute) && d.FindElements(ProductPageIdInput).Count > 0);
    }

    public string GetProductPageId()
    {
        return driver.FindElements(ProductPageIdInput).FirstOrDefault()?.GetAttribute("value") ?? string.Empty;
    }

    public string GetProductPageHeading()
    {
        return driver.FindElements(ProductPageHeading).FirstOrDefault()?.Text.Trim() ?? string.Empty;
    }

    public bool IsOnProductPage()
    {
        return driver.Url.Contains(_productRoute);
    }

    public void RefreshPage()
    {
        driver.Navigate().Refresh();
        WaitForPageLoad();
    }

    public void AddToCartFromWishlist(string productName)
    {
        var button = GetRow(productName).FindElement(By.XPath(".//button[normalize-space()='Add to Cart']"));
        ScrollIntoViewInstantly(button);
        button.Click();
        WaitForNotification("shopping cart");
    }

    public void RemoveFromWishlist(string productName)
    {
        var row = GetRow(productName);
        var remove = row.FindElement(By.XPath(".//a[normalize-space()='Remove'] | .//button[normalize-space()='Remove']"));
        ScrollIntoViewInstantly(remove);
        remove.Click();
        ajaxWait.Until(_ => IsStale(row));
        WaitForPageLoad();
    }

    public string GetLastNotificationText()
    {
        return _lastNotificationText;
    }

    // Digits shown on the header heart icon, or null when it shows no count (Open question 4).
    public int? GetHeaderWishlistCount()
    {
        var link = driver.FindElements(HeaderWishlistLink).FirstOrDefault();
        string digits = new string((link?.Text ?? string.Empty).Where(char.IsDigit).ToArray());
        return digits.Length > 0 ? int.Parse(digits) : null;
    }

    public bool IsWishlistPageShown()
    {
        return driver.FindElements(WishlistHeading).Count > 0;
    }

    public int CountEntries(string productName)
    {
        return driver.FindElements(RowLocator(productName)).Count;
    }

    public bool HasWishlistList()
    {
        return driver.FindElements(WishlistList).Count > 0;
    }

    public bool IsOnLoginPage()
    {
        return driver.Url.Contains(_loginRoute);
    }

    public string GetContentText()
    {
        return wait.Until(d => d.FindElement(Content)).Text;
    }

    private IWebElement GetRow(string productName)
    {
        return wait.Until(d => d.FindElements(RowLocator(productName)).FirstOrDefault())
            ?? throw new NoSuchElementException($"The Wishlist page has no row for \"{productName}\".");
    }

    private static By RowLocator(string productName)
    {
        return By.XPath($"//div[@id='wishlist']//tr[.//td/a[normalize-space()={XPathLiteral(productName)}]]");
    }

    // An XPath string literal for any text, including one with an apostrophe.
    private static string XPathLiteral(string text)
    {
        if (!text.Contains("'"))
        {
            return $"'{text}'";
        }

        return "concat('" + text.Replace("'", "', \"'\", '") + "')";
    }

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.TagName;
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    // The theme removes the toast after a few seconds, so its text is kept when it shows.
    private void WaitForNotification(string mustContain)
    {
        _lastNotificationText = string.Empty;
        ajaxWait.Until(d => CaptureNotification(mustContain));
    }

    private bool CaptureNotification(string? mustContain)
    {
        foreach (var box in driver.FindElements(Notification))
        {
            // The product name is a link on its own line ("You have added\niMac\nto your wish list").
            // Links are on their own lines too ("…save iMac to your\nwish list\n!"), so drop the space
            // that joining leaves before punctuation.
            string text = string.Join(" ", box.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+([!.,?])", "$1");
            if (text.Length > 0 && (mustContain == null || text.Contains(mustContain, StringComparison.OrdinalIgnoreCase)))
            {
                _lastNotificationText = text;
                return true;
            }
        }

        return false;
    }

    // Clicks a link (retrying while a toast covers it) and waits for the new page, not just readyState.
    private void ClickAndWaitForNavigation(IWebElement link, Func<IWebDriver, bool> arrived)
    {
        ScrollIntoViewInstantly(link);
        var clickWait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        clickWait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException));
        clickWait.Until(_ =>
        {
            link.Click();
            return true;
        });
        ajaxWait.Until(d => IsStale(link) && arrived(d));
        WaitForPageLoad();
    }

    private void GoTo(string relativeUrl)
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/{relativeUrl}");
    }

    private void WaitForPageLoad()
    {
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }
}
