using OpenQA.Selenium;

public class HomePage : BasePage
{
    private readonly By HorizontalNavigationBarElements = By.CssSelector("ul.pg-nav-list > li");
    // The search results page renders a second name="search" input (its own Search Criteria
    // box), so the header box is located by its class.
    private readonly By SearchField = By.CssSelector("input.pg-search-input");
    // The header button's label is an icon + "Search", so a text() match no longer finds it.
    private readonly By SearchButton = By.CssSelector("button.pg-search-btn");
    private readonly By Compare = By.CssSelector("[aria-label='Compare']");

    private readonly By AllCategoriesElementsLocator = By.CssSelector(".pg-search-cat .dropdown-menu a.dropdown-item");
    private readonly By AllCategoriesButton = By.CssSelector("button.pg-cat-btn");

    public HomePage(IWebDriver driver) : base(driver)
    {

    }

    public void ClickOnHomeButton()
    {
        GetRequiredElement("Home").Click();
    }

    public void ClickOnSpecialHotButton()
    {
        GetRequiredElement("Special").Click();
    }

    public void ClickOnBlogButton()
    {
        GetRequiredElement("Blog").Click();
    }

    public void SearchForProduct(string productName)
    {
        EnterTextInElement(SearchField, productName);
        driver.FindElement(SearchButton).Click();
    }

    public void SearchForProductWithEnterKey(string productName)
    {
        EnterTextInElement(SearchField, productName);
        driver.FindElement(SearchField).SendKeys(Keys.Enter);
    }

    public string GetSearchBoxValue()
    {
        return driver.FindElement(SearchField).GetDomProperty("value") ?? string.Empty;
    }

    public void SelectSpecificCategory(string categoriesOption)
    {
        GetSpecificOptionFromAllCategoriesDropDown(categoriesOption).Click();
    }

    public void ClickOnCompareButton()
    {
        if (driver.FindElements(Compare).Count == 0)
        {
            throw new BlockedByBugException("The header has no Compare icon linking to the comparison page (PRAC-104).");
        }

        ClickOnElement(Compare);
    }

    public void NavigateToHomePage()
    {
        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=common/home");
        wait.Until(d => d.FindElements(SearchField).Count > 0);
    }

    private IWebElement GetSpecificOptionFromAllCategoriesDropDown(string categoriesOption)
    {
        // A click that lands before the page's dropdown script is ready does nothing, so retry -
        // but only while the menu is still closed: a second click on an open menu closes it.
        var shortWait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(3));
        bool opened = false;
        for (int attempt = 0; attempt < 3 && !opened; attempt++)
        {
            driver.FindElement(AllCategoriesButton).Click();
            try
            {
                opened = shortWait.Until(d => d.FindElement(AllCategoriesButton).GetAttribute("aria-expanded") == "true");
            }
            catch (WebDriverTimeoutException)
            {
            }
        }

        if (!opened)
        {
            throw new NoSuchElementException("The category dropdown did not open after 3 clicks.");
        }

        List<IWebElement> options;
        try
        {
            // The menu animates open, so its items take a moment to become visible.
            options = shortWait.Until(d =>
            {
                var visible = d.FindElements(AllCategoriesElementsLocator).Where(element => element.Displayed).ToList();
                return visible.Count > 0 ? visible : null;
            });
        }
        catch (WebDriverTimeoutException)
        {
            // Seen on the live site 2026-12-08: the menu opens behind the navigation bar and hero
            // banner, so a user sees nothing and cannot pick a category. A real defect - report it,
            // do not JS-click around it.
            throw new BlockedByBugException(
                $"Category dropdown opened (aria-expanded=true) but its options are not visible - they render behind the page content, so \"{categoriesOption}\" cannot be selected (PRAC-94).");
        }

        return options.FirstOrDefault(element => element.Text.Contains(categoriesOption))
            ?? throw new NoSuchElementException(
                $"Category \"{categoriesOption}\" is not in the dropdown. Options: {string.Join(" | ", options.Select(o => o.Text.Trim()))}");
    }

    private IWebElement GetRequiredElement(string elementName)
    {
        return driver.FindElements(HorizontalNavigationBarElements).FirstOrDefault(element => element.Text.Contains(elementName))
            ?? throw new NoSuchElementException($"No \"{elementName}\" item in the navigation bar.");
    }

}