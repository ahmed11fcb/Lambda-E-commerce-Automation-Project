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
    private const string SearchInSubcategoriesLabel = "Search in subcategories";

    public SearchResultsPage(IWebDriver driver) : base(driver)
    {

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
        try
        {
            driver.SwitchTo().Alert();

            return true;
        }
        catch (NoAlertPresentException)
        {
            return false;
        }
    }

    public void RefreshPage()
    {
        driver.Navigate().Refresh();
    }
}