using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

public class ComparePage : BasePage
{
    // Verified live 2026-09-11, re-verified 2026-12-09 after the redesign (bugs: PRAC-104 no header
    // Compare icon, PRAC-105 no compare button on listing tiles) - see
    // TestCases/PRAC-22-test-cases.md. The compare page renders either one comparison table or
    // the empty-list message, never both. In the table the
    // first cell of every row is the attribute label and the remaining cells are the compared
    // products, left to right in the order they were added.
    private readonly By ComparisonTable = By.CssSelector("#content table");
    // Verified by the 2026-12-08 run of TC-05: the table's <thead> reads "Product Details".
    private readonly By TableHeader = By.CssSelector("#content table thead");
    private readonly By TableRows = By.CssSelector("#content table tbody tr");
    private readonly By RowCells = By.CssSelector("td");
    private readonly By EmptyListMessage = By.XPath("//div[@id='content']//p[contains(text(),'You have not chosen any products to compare.')]");
    // The redesign dropped the ".buttons" wrapper; the button now sits in a ".text-end" div and
    // links to "?route=common/home&language=en-gb".
    private readonly By ContinueButton = By.CssSelector("#content a.btn-primary[href*='route=common/home']");
    // One "Remove" link per compared product, in the same left-to-right order as the columns.
    private readonly By RemoveLinks = By.CssSelector("#content table a.btn-danger");
    // The "Rating" row shows a star strip of Font Awesome stars in each product cell (2026-12-08 run, TC-05).
    private readonly By StarIcons = By.XPath(".//i[contains(@class,'fa-star')]");
    // Warning/error alerts, as checked by the TC-07 plan (TestRuns/PRAC-22/20261209-revised/plan.json).
    private readonly By WarningAlerts = By.CssSelector(".alert-warning, .alert-danger");

    // Verified live 2026-12-16 (TestCaseRunner inspect of index.php?route=product/compare): the
    // compare page's only h1 reads "Product Comparison".
    private readonly By PageHeading = By.CssSelector("h1");
    // Verified live 2026-12-16 (TestCaseRunner inspect after adding MacBook on product_id=43): the
    // add-to-compare toast in "#notification-box-top" carries an "a.btn.btn-secondary" reading
    // "Product Compare (1)". Matched by its visible text; the toast hides itself after about 3 s.
    private readonly By CompareNotificationButton = By.XPath("//div[@id='notification-box-top']//a[contains(normalize-space(),'Product Compare (')]");
    // Verified live 2026-12-16 (TestCaseRunner inspect of the homepage, then a hover over it): the
    // Mega-nav item "a.pg-nav-link" reads "AddOns FEATURED" (a badge follows the label), and the
    // hover reveals "Compare Products" linking to index.php?route=product/compare.
    private const string _megaNavItemXPath = "//a[contains(@class,'pg-nav-link')][contains(normalize-space(),{0})]";
    private readonly By MegaNavCompareProductsLink = By.XPath("//a[normalize-space()='Compare Products'][contains(@href,'route=product/compare')]");
    // Product pages of the products TC-14 and TC-15 add from (PRAC-22 revision 2026-12-16). Each id
    // was verified live 2026-12-16 with TestCaseRunner inspect: the page's h1 reads the name below
    // and it carries the "Compare this Product" button. ProductOptionsPage.ProductIds maps only 43
    // and 44, so the compare area keeps its own map rather than editing that page object.
    private static readonly IDictionary<string, string> ProductIds = new Dictionary<string, string>
    {
        // E2E TC-03: product_id=41 verified live 2026-12-16 (TestCaseRunner run of e2e-inspect-verify5.json):
        // h1 "iMac", "Compare this Product" button, and the comparison table then lists "iMac".
        { "iMac", "41" },
        { "MacBook", "43" },
        { "MacBook Air", "44" },
        { "MacBook Pro", "45" },
        { "Sony VAIO", "46" },
        { "Canon EOS 5D", "30" }
    };
    private readonly By ProductPageHeading = By.CssSelector("h1");
    // Same locator as ProductOptionsPage.CompareButton, confirmed on all five product pages above.
    private readonly By ProductPageCompareButton = By.CssSelector("button[aria-label='Compare this Product'], button[title='Compare this Product']");

    private const string _productRowLabel = "Product";
    private const string _compareRoute = "route=product/compare";

    public ComparePage(IWebDriver driver) : base(driver)
    {

    }

    // Since the 2026-12 redesign the header has no Compare icon (PRAC-104), so the test cases open
    // the compare page by its URL (verified by the 2026-12-08 and 2026-12-09 runs).
    public void NavigateToComparePage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/compare");
        WaitUntilLoaded();
    }

    // Opens a product page by its product_id and waits until its h1 names the product and its
    // "Compare this Product" button is shown.
    public void NavigateToProductPage(string productName)
    {
        if (!ProductIds.TryGetValue(productName, out string? productId))
        {
            throw new NotSupportedException($"No product id is mapped for \"{productName}\" - add it to ComparePage.ProductIds.");
        }

        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/product&product_id={productId}");

        try
        {
            wait.Until(d => d.FindElements(ProductPageHeading).Any(heading => heading.Text.Trim() == productName)
                && d.FindElements(ProductPageCompareButton).Any(button => button.Displayed));
        }
        catch (WebDriverTimeoutException exception)
        {
            throw new NoSuchElementException(
                $"product_id={productId} did not show \"{productName}\" with a \"Compare this Product\" button.", exception);
        }
    }

    // TC-17: clicks the "Product Compare (N)" button of the add-to-compare toast. The toast hides
    // itself after about 3 s, so this has to run straight after the addition.
    public void OpenFromCompareNotification()
    {
        IWebElement button = wait.Until(d => d.FindElements(CompareNotificationButton).FirstOrDefault(link => link.Displayed));

        ClickRetryingWhenIntercepted(button);
        WaitForComparePage();
    }

    // TC-18: opens the Mega-nav menu by hovering over it, then clicks its "Compare Products" link.
    public void OpenFromMegaNav(string menuName)
    {
        // A name holding an apostrophe is quoted with double quotes so the XPath literal stays closed.
        string menuLiteral = menuName.Contains('\'') ? $"\"{menuName}\"" : $"'{menuName}'";
        By menuItem = By.XPath(string.Format(_megaNavItemXPath, menuLiteral));
        IWebElement menu = wait.Until(d => d.FindElements(menuItem).FirstOrDefault(item => item.Displayed));

        new Actions(driver).MoveToElement(menu).Perform();
        IWebElement link = wait.Until(d => d.FindElements(MegaNavCompareProductsLink).FirstOrDefault(candidate => candidate.Displayed));
        ClickRetryingWhenIntercepted(link);
        WaitForComparePage();
    }

    public string GetPageHeadingText()
    {
        return wait.Until(d => d.FindElement(PageHeading)).Text.Trim();
    }

    public bool IsComparisonTableShown()
    {
        return driver.FindElements(ComparisonTable).Any(table => table.Displayed);
    }

    public void WaitUntilLoaded()
    {
        wait.Until(d => d.FindElements(ComparisonTable).Count > 0 || d.FindElements(EmptyListMessage).Count > 0);
    }

    public void RefreshPage()
    {
        driver.Navigate().Refresh();
        WaitUntilLoaded();
    }

    public bool IsEmptyListMessageShown()
    {
        return driver.FindElements(EmptyListMessage).Any(message => message.Displayed);
    }

    public string GetEmptyListMessageText()
    {
        return wait.Until(d => d.FindElement(EmptyListMessage)).Text;
    }

    public bool IsContinueButtonShown()
    {
        return driver.FindElements(ContinueButton).Any(button => button.Displayed);
    }

    public void ClickContinueButton()
    {
        string urlBefore = driver.Url;

        wait.Until(d => d.FindElement(ContinueButton)).Click();
        // readyState can still be "complete" on the compare page, so wait for the URL to change.
        wait.Until(d => d.Url != urlBefore);
    }

    public string GetTableHeaderText()
    {
        return wait.Until(d => d.FindElement(TableHeader)).Text;
    }

    public bool IsWarningShown()
    {
        return driver.FindElements(WarningAlerts).Any(alert => alert.Displayed);
    }

    public IList<string> GetComparedProductNames()
    {
        wait.Until(d => ReadRowValues(_productRowLabel).Count > 0);

        return ReadRowValues(_productRowLabel);
    }

    public IList<string> GetAttributeRowLabels()
    {
        // The last row of the table holds the "Add to Cart" and "Remove" buttons and carries an
        // empty label cell, so it is not an attribute row.
        return driver.FindElements(TableRows)
            .Select(GetRowLabel)
            .Where(label => label.Length > 0)
            .ToList();
    }

    public string GetAttributeValue(string rowLabel, string productName)
    {
        return GetAttributeValues(rowLabel)[IndexOfProduct(productName)];
    }

    public IList<string> GetAttributeValues(string rowLabel)
    {
        IList<string> rowValues = ReadRowValues(rowLabel);

        if (rowValues.Count == 0)
        {
            throw new NoSuchElementException($"The comparison table has no \"{rowLabel}\" row.");
        }

        return rowValues;
    }

    // One flag per compared product, left to right: whether that product's cell in the row holds
    // a star strip.
    public IList<bool> GetRowStarStripFlags(string rowLabel)
    {
        IWebElement row = FindRow(rowLabel)
            ?? throw new NoSuchElementException($"The comparison table has no \"{rowLabel}\" row.");

        return row.FindElements(RowCells).Skip(1).Select(cell => cell.FindElements(StarIcons).Count > 0).ToList();
    }

    public void RemoveProduct(string productName)
    {
        IWebElement removeLink = driver.FindElements(RemoveLinks)[IndexOfProduct(productName)];

        // The links sit in the last row of a tall table, below the fold, where a plain Click()
        // is intercepted. The theme sets smooth scrolling, so the jump is made instant - an
        // animated scroll is still under way when the click lands at the old coordinates.
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", removeLink);
        removeLink.Click();
        WaitUntilLoaded();
        // The removal reloads the page, so a row read mid-reload can go stale; that poll is retried.
        wait.Until(d =>
        {
            try
            {
                return !ReadRowValues(_productRowLabel).Contains(productName);
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });
    }

    private void WaitForComparePage()
    {
        // readyState can still be "complete" on the page just left, so wait for the URL first.
        wait.Until(d => d.Url.Contains(_compareRoute));
        WaitUntilLoaded();
    }

    private void ClickRetryingWhenIntercepted(IWebElement element)
    {
        ScrollIntoViewInstantly(element);
        // A toast can sit over the header for a moment, so an intercepted click is retried.
        wait.Until(d =>
        {
            try
            {
                element.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
        });
    }

    private int IndexOfProduct(string productName)
    {
        int productIndex = GetComparedProductNames().IndexOf(productName);

        if (productIndex < 0)
        {
            throw new NoSuchElementException($"\"{productName}\" is not one of the compared products.");
        }

        return productIndex;
    }

    private IList<string> ReadRowValues(string rowLabel)
    {
        // Deliberately does not wait - it is called from inside wait predicates, and a nested
        // wait would turn a missing row into a ten second stall on every poll.
        IWebElement? row = FindRow(rowLabel);

        return row == null
            ? new List<string>()
            : row.FindElements(RowCells).Skip(1).Select(cell => cell.Text.Trim()).ToList();
    }

    private IWebElement? FindRow(string rowLabel)
    {
        return driver.FindElements(TableRows).FirstOrDefault(candidate => GetRowLabel(candidate) == rowLabel);
    }

    private string GetRowLabel(IWebElement row)
    {
        IList<IWebElement> cells = row.FindElements(RowCells);

        return cells.Count == 0 ? string.Empty : cells[0].Text.Trim();
    }
}
