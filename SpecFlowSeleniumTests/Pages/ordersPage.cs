using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

// Draft stories DRAFT-ORDERS-1 (order history) and DRAFT-ORDERS-2 (order details). Every locator below was
// read from the live pages on 2026-12-21 with a throwaway Selenium probe (made-up qa.orders.*@example.com
// accounts, iMac orders #45932-#45936) and matches the 2026-12-21 TestCaseRunner run
// (TestRuns/DRAFT-ORDERS/20261221-run/ORDERS-1, ORDERS-2):
// - My Account's "View your order history" link keeps the customer_token: "#content a[href*='route=account/order']".
// - Orders page (route=account/order): "#content table tbody tr" per order with cells Order ID ("#45932"),
//   No. of Products, Status, Total, Date Added (DD/MM/YYYY) and a "View" button (a[href*='route=account/order.info'],
//   aria-label "View"); below it "div.row.mb-3" holds an empty "div.col-sm-6.text-start" (page links) and
//   "div.col-sm-6.text-end" ("Showing 1 to 1 of 1 (1 Pages)"). With no orders the page reads
//   "You have not made any previous orders!" and a "Continue" button ("#content a.btn.btn-primary"), no table.
// - Order details (route=account/order.info): boxes "div.form-control" headed "strong.lead" (Invoice No., Order ID,
//   Shipping Address, Shipping Method, Payment Method); product rows "tr[id^='product-row-']" with the name link,
//   "small" (" - Model: Product 14"), Quantity, Price, Total and the "Buy Again" button / "Return Item" link;
//   totals rows have "td > strong" labels; status history is "#history table" (Date Added, Comment, Status).
//   Breadcrumb items are "li.breadcrumb-item" (checked on the Login page with TestCaseRunner inspect).
// - Another customer's order, opened with one's own customer_token, reads "The page you requested cannot be found!";
//   signed out, order.info redirects to the Login page.
// - The footer "My Account" column links ("Order History": index.php?route=account/order) and the header
//   "My account" menu's "My Orders" (index.php?route=account/order, shown on hover inside "div.pg-nav-account")
//   carry no customer_token: a signed-in customer is signed out with "Warning: Invalid token session. Please login
//   again!" (PRAC-111; draft comment BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md).
public class OrdersPage : BasePage
{
    private readonly By Content = By.Id("content");
    private readonly By AccountOrderHistoryLink = By.CssSelector("#content a[href*='route=account/order'][href*='customer_token']");
    private readonly By OrderRows = By.CssSelector("#content table tbody tr");
    private readonly By OrderTable = By.CssSelector("#content table");
    private readonly By RowViewButton = By.CssSelector("a[href*='route=account/order.info']");
    private readonly By PageLinksCell = By.CssSelector("#content div.row.mb-3 > div.col-sm-6.text-start");
    private readonly By SummaryCell = By.CssSelector("#content div.row.mb-3 > div.col-sm-6.text-end");
    private readonly By ContinueButton = By.CssSelector("#content a.btn.btn-primary");
    private readonly By BreadcrumbItems = By.CssSelector("li.breadcrumb-item");
    private readonly By ProductRows = By.CssSelector("#content tr[id^='product-row-']");
    private readonly By HistoryHeaderCells = By.CssSelector("#history table thead th");
    private readonly By HistoryRows = By.CssSelector("#history table tbody tr");
    private readonly By AccountMenu = By.CssSelector("div.pg-nav-account > a.pg-nav-link");
    private readonly By HeaderMyOrdersLink = By.XPath("//div[contains(@class,'pg-nav-account')]//a[normalize-space()='My Orders']");
    private readonly By Notifications = By.CssSelector("#alert .alert, #notification-box-top .toast, #notification-box-bottom .toast");

    private const string _orderListRoute = "route=account/order";
    private const string _orderInfoRoute = "route=account/order.info";
    private const string _homeRoute = "route=common/home";

    private readonly WebDriverWait ajaxWait;

    public OrdersPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    // The customer_token of the current address ("" when it has none).
    public string GetSessionToken()
    {
        return Regex.Match(driver.Url, "customer_token=([^&]+)").Groups[1].Value;
    }

    public void OpenUrl(string url)
    {
        driver.Navigate().GoToUrl(url);
        wait.Until(d => d.FindElements(Content).Count > 0);
    }

    public void OpenRoute(string routeAndQuery)
    {
        OpenUrl($"{BaseUrl()}/index.php?route={routeAndQuery}");
    }

    // My Account's "View your order history" link, which keeps the customer_token.
    public void OpenOrderHistoryFromMyAccount()
    {
        IWebElement link = wait.Until(d => d.FindElements(AccountOrderHistoryLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("My Account has no \"View your order history\" link with a customer_token.");
        ScrollIntoViewInstantly(link);
        link.Click();
        WaitForOrderList();
    }

    // A footer link by its visible text, for example "Order History" or "Returns".
    public void OpenFooterLink(string linkText)
    {
        string before = driver.Url;
        IWebElement link = wait.Until(d => d.FindElements(FooterLink(linkText)).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException($"The footer has no \"{linkText}\" link.");
        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url != before && d.FindElements(Content).Count > 0);
    }

    // The header "My account" menu shows its links on hover. Starts from the home page, as the cases do.
    public void OpenHeaderMyOrders()
    {
        if (!driver.Url.Contains(_homeRoute))
        {
            // The home page has no "#content", so wait for the header menu instead.
            driver.Navigate().GoToUrl($"{BaseUrl()}/index.php?route=common/home");
            wait.Until(d => d.FindElements(AccountMenu).Any(e => e.Displayed));
        }

        new Actions(driver).MoveToElement(wait.Until(d => d.FindElement(AccountMenu))).Perform();
        IWebElement link = wait.Until(d => d.FindElements(HeaderMyOrdersLink).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The header \"My account\" menu shows no \"My Orders\" link.");
        string before = driver.Url;
        link.Click();
        wait.Until(d => d.Url != before && d.FindElements(Content).Count > 0);
    }

    public bool IsOnOrderList()
    {
        return driver.Url.Contains(_orderListRoute) && !driver.Url.Contains(_orderInfoRoute);
    }

    public string GetContentText()
    {
        return Normalise(wait.Until(d => d.FindElement(Content)).Text);
    }

    // Each order row's cells: Order ID, No. of Products, Status, Total, Date Added.
    public IList<IList<string>> GetOrderRows()
    {
        return driver.FindElements(OrderRows)
            .Select(row => (IList<string>)row.FindElements(By.TagName("td")).Take(5).Select(td => td.Text.Trim()).ToList())
            .ToList();
    }

    // Order IDs as the list shows them, with "#" in front.
    public IList<string> GetOrderIds()
    {
        WaitForOrderList();
        return GetOrderRows().Select(cells => cells.FirstOrDefault() ?? "").ToList();
    }

    public bool IsOrderTableShown()
    {
        return driver.FindElements(OrderTable).Any(e => e.Displayed);
    }

    public bool IsContinueButtonShown()
    {
        return driver.FindElements(ContinueButton).Any(e => e.Displayed && e.Text.Trim() == "Continue");
    }

    public string GetSummaryText()
    {
        return driver.FindElements(SummaryCell).FirstOrDefault()?.Text.Trim() ?? "";
    }

    // Links or text in the page-links cell next to the summary (none on a single page).
    public int GetPageLinkCount()
    {
        return driver.FindElements(PageLinksCell).Sum(cell => cell.FindElements(By.TagName("a")).Count);
    }

    // Clicks the "View" button on the row of the given Order ID ("45932", without "#").
    public void OpenOrderFromList(string orderId)
    {
        IWebElement row = WaitForOrderRow(orderId);
        IWebElement view = row.FindElement(RowViewButton);
        ScrollIntoViewInstantly(view);
        view.Click();
        wait.Until(d => d.Url.Contains(_orderInfoRoute) && d.FindElements(ProductRows).Count > 0);
    }

    public string GetBreadcrumbText()
    {
        return string.Join(" / ", driver.FindElements(BreadcrumbItems).Select(e => e.Text.Trim()).Where(t => t.Length > 0));
    }

    // The text of an order details box below its heading, its lines joined with " / ".
    public string GetDetailsBoxText(string heading)
    {
        IWebElement box = wait.Until(d => d.FindElements(DetailsBox(heading)).FirstOrDefault())
            ?? throw new NoSuchElementException($"The order details have no \"{heading}\" box.");
        IEnumerable<string> lines = box.Text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).Skip(1);
        return string.Join(" / ", lines);
    }

    // The product line's cells: name, quantity, price, total ("" when the product is not listed).
    public IList<string> GetProductLine(string productName)
    {
        IWebElement? row = driver.FindElements(ProductRows).FirstOrDefault(r => ProductNameOf(r) == productName);
        if (row == null)
        {
            return new List<string>();
        }

        var cells = row.FindElements(By.TagName("td"));
        return new List<string> { ProductNameOf(row), cells[1].Text.Trim(), cells[2].Text.Trim(), cells[3].Text.Trim() };
    }

    public string GetProductModelLine(string productName)
    {
        IWebElement row = ProductRow(productName);
        return row.FindElements(By.TagName("small")).FirstOrDefault()?.Text.Trim().TrimStart('-').Trim() ?? "";
    }

    // The amount next to a totals label such as "Sub-Total" ("" when the label is missing).
    public string GetTotal(string label)
    {
        return driver.FindElements(TotalAmount(label)).FirstOrDefault()?.Text.Trim() ?? "";
    }

    public IList<string> GetHistoryColumns()
    {
        return driver.FindElements(HistoryHeaderCells).Select(e => e.Text.Trim()).ToList();
    }

    // Each status history row's cells: Date Added, Comment, Status.
    public IList<IList<string>> GetHistoryRows()
    {
        return driver.FindElements(HistoryRows)
            .Select(row => (IList<string>)row.FindElements(By.TagName("td")).Select(td => td.Text.Trim()).ToList())
            .ToList();
    }

    // Clicks "Buy Again" on the product line and returns the notification it shows ("" if none showed).
    // The theme removes notifications after about three seconds, so the text is captured as it appears.
    public string ClickBuyAgain(string productName)
    {
        IList<IWebElement> earlier = driver.FindElements(Notifications);
        IWebElement button = ProductRow(productName).FindElement(By.XPath(".//button[normalize-space()='Buy Again']"));
        ScrollIntoViewInstantly(button);
        button.Click();

        string text = "";
        try
        {
            ajaxWait.Until(d =>
            {
                IWebElement? note = d.FindElements(Notifications).FirstOrDefault(n => !earlier.Contains(n) && n.Text.Trim().Length > 0);
                text = note == null ? "" : Normalise(note.Text);
                return text.Length > 0;
            });
        }
        catch (WebDriverTimeoutException)
        {
            // No notification: the step's assertion reports the empty text.
        }

        return text;
    }

    // Clicks "Return Item" on the product line and waits for the return form.
    public void ClickReturnItem(string productName)
    {
        IWebElement link = ProductRow(productName).FindElement(By.CssSelector("a[href*='route=account/returns.add']"));
        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url.Contains("route=account/returns.add") && d.FindElements(By.Id("form-return")).Count > 0);
    }

    // The Order ID box of the open order details (without "#").
    public string GetOrderIdFromDetails()
    {
        return GetDetailsBoxText("Order ID");
    }

    private void WaitForOrderList()
    {
        wait.Until(d => d.Url.Contains(_orderListRoute) && d.FindElements(Content).Count > 0);
    }

    private IWebElement WaitForOrderRow(string orderId)
    {
        return wait.Until(d => d.FindElements(OrderRows)
                .FirstOrDefault(r => r.FindElements(By.TagName("td")).FirstOrDefault()?.Text.Trim() == $"#{orderId}"))
            ?? throw new NoSuchElementException($"The order history has no row for order #{orderId}.");
    }

    private IWebElement ProductRow(string productName)
    {
        return wait.Until(d => d.FindElements(ProductRows).FirstOrDefault(r => ProductNameOf(r) == productName))
            ?? throw new NoSuchElementException($"The order details have no \"{productName}\" line.");
    }

    private static string ProductNameOf(IWebElement row)
    {
        return row.FindElements(By.CssSelector("td:first-child > a")).FirstOrDefault()?.Text.Trim() ?? "";
    }

    private static By FooterLink(string linkText)
    {
        return By.XPath($"//footer//a[normalize-space()={XPathLiteral(linkText)}]");
    }

    private static By DetailsBox(string heading)
    {
        return By.XPath($"//div[@id='content']//div[contains(@class,'form-control')][strong[normalize-space()={XPathLiteral(heading)}]]");
    }

    private static By TotalAmount(string label)
    {
        // Totals rows: an empty colspan-2 cell, the label cell, then the amount cell.
        return By.XPath($"//div[@id='content']//tr/td[strong[normalize-space()={XPathLiteral(label)}]]/following-sibling::td[1]");
    }

    private static string XPathLiteral(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        return "concat('" + value.Replace("'", "', \"'\", '") + "')";
    }

    // Notification text spans lines around its links ("shopping cart\n!"), so whitespace is collapsed and
    // a space left before closing punctuation is dropped.
    private static string Normalise(string text)
    {
        string collapsed = string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return Regex.Replace(collapsed, @" ([!.,?])", "$1");
    }

    private static string BaseUrl()
    {
        return ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
    }
}
