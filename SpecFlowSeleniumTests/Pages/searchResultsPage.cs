using OpenQA.Selenium;

public class SearchResultsPage : BasePage
{
    private readonly By SeachHeader = By.XPath("//h1[contains(text(),'Search')]");
    private readonly By NoResultsMessage = By.XPath("//*[contains(text(),'There is no product that matches the search criteria.')]");
    private readonly By ResultProductTitles = By.CssSelector("#product-list .product-thumb h4.title a");
    // "Search Criteria" panel of the results page, confirmed in run TestRuns/PRAC-1/20261208-174905/
    // (TC-05): "#input-sub-category" is the "Search in subcategories" checkbox, disabled while the
    // category is "All Categories" (PRAC-1 Open question 2).
    private readonly By SearchInSubcategoriesCheckbox = By.CssSelector("#input-sub-category");
    private readonly By Content = By.CssSelector("#content");
    // Confirmed live 2026-12-16 with TestCaseRunner inspect on route=product/search (scope
    // "#content"): the "Search Criteria" panel's own Search button is "#button-search", and the
    // pagination below the results is "ul.pagination li.page-item a.page-link" (search "a" lists
    // pages 2-5, ">" and ">|"; each page link's href carries "&page=N").
    private readonly By SearchCriteriaSearchButton = By.CssSelector("#button-search");
    private readonly By PaginationPageLinks = By.CssSelector("#content ul.pagination li.page-item a.page-link");
    private readonly By PageBody = By.TagName("body");
    // Text a PHP or framework error page prints; none of it appears on a normal results page.
    private static readonly string[] ServerErrorMarkers = { "Fatal error", "Parse error", "Stack trace", "Uncaught", "Warning: ", "Notice: " };
    private const string SearchInSubcategoriesLabel = "Search in subcategories";

    // E2E TC-01, confirmed live 2026-12-16 (TestCaseRunner inspect, plan e2e-inspect-reg1.json): searching
    // "iMac" lists a tile whose title link "#product-list h4.title > a" reads "iMac" and opens its product page.
    private readonly By ProductPageAddToCartButton = By.CssSelector("#button-cart");

    public SearchResultsPage(IWebDriver driver) : base(driver)
    {

    }

    // Clicks a result's title link and waits for that product's page.
    public void OpenResult(string productName)
    {
        wait.Until(d => d.FindElement(SeachHeader));
        IWebElement link = wait.Until(d => d.FindElements(ResultProductTitles).FirstOrDefault(e => e.Text.Trim() == productName))
            ?? throw new NoSuchElementException($"The search results have no \"{productName}\" title link.");
        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url.Contains("route=product/product") && d.FindElements(ProductPageAddToCartButton).Any(e => e.Displayed));
    }

    public string GetSearchHeaderText()
    {
        return wait.Until(d => d.FindElement(SeachHeader)).Text;
    }

    public string GetNoResultsMessageText()
    {
        return wait.Until(d => d.FindElement(NoResultsMessage)).Text;
    }

    public IList<string> GetResultTitles()
    {
        wait.Until(d => d.FindElement(SeachHeader));

        return driver.FindElements(ResultProductTitles).Select(element => element.Text).ToList();
    }

    public bool IsSearchInSubcategoriesOptionShown()
    {
        wait.Until(d => d.FindElement(SeachHeader));

        return driver.FindElements(SearchInSubcategoriesCheckbox).Count > 0
            && driver.FindElement(Content).Text.Contains(SearchInSubcategoriesLabel);
    }

    public bool IsSearchInSubcategoriesCheckboxEnabled()
    {
        return wait.Until(d => d.FindElement(SearchInSubcategoriesCheckbox)).Enabled;
    }

    public void CheckSearchInSubcategories()
    {
        IWebElement checkbox = wait.Until(d => d.FindElement(SearchInSubcategoriesCheckbox));

        if (!checkbox.Selected)
        {
            ScrollIntoViewInstantly(checkbox);
            checkbox.Click();
        }
    }

    public bool IsSearchInSubcategoriesChecked()
    {
        return wait.Until(d => d.FindElement(SearchInSubcategoriesCheckbox)).Selected;
    }

    public bool IsBrowserDialogShown()
    {
        // Wait for the results page first, so a dialog the keyword would open has had the chance
        // to appear. ChromeDriver dismisses an unexpected alert and throws UnhandledAlertException
        // on the next command, so that exception means a dialog was shown.
        try
        {
            wait.Until(d => d.FindElement(SeachHeader));
        }
        catch (UnhandledAlertException)
        {
            return true;
        }

        try
        {
            driver.SwitchTo().Alert().Dismiss();

            return true;
        }
        catch (NoAlertPresentException)
        {
            return false;
        }
    }

    public void SearchAgainFromSearchCriteria()
    {
        IWebElement oldHeader = wait.Until(d => d.FindElement(SeachHeader));
        IWebElement button = wait.Until(d => d.FindElement(SearchCriteriaSearchButton));

        ScrollIntoViewInstantly(button);
        button.Click();
        WaitForReload(oldHeader);
    }

    public void OpenResultsPage(string pageNumber)
    {
        IWebElement oldHeader = wait.Until(d => d.FindElement(SeachHeader));
        IWebElement link;
        try
        {
            link = wait.Until(d => d.FindElements(PaginationPageLinks).FirstOrDefault(element => element.Text.Trim() == pageNumber));
        }
        catch (WebDriverTimeoutException)
        {
            throw new NoSuchElementException($"The search results pagination has no link for page \"{pageNumber}\".");
        }

        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url.Contains($"page={pageNumber}"));
        WaitForReload(oldHeader);
    }

    public bool IsServerErrorShown()
    {
        wait.Until(d => d.FindElement(SeachHeader));
        string bodyText = driver.FindElement(PageBody).Text;

        return ServerErrorMarkers.Any(marker => bodyText.Contains(marker, StringComparison.Ordinal));
    }

    public void RefreshPage()
    {
        driver.Navigate().Refresh();
    }

    private void WaitForReload(IWebElement oldHeader)
    {
        wait.Until(d =>
        {
            try
            {
                _ = oldHeader.TagName;

                return false;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
        wait.Until(d => d.FindElement(SeachHeader));
    }
}