using System.Globalization;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

public class ProductListingPage : BasePage
{
    // Category listing pages are reached by path id. Verified live 2026-12-09: path=18 is the
    // category the redesigned store labels "Laptops" (formerly "Laptops & Notebooks" - the old
    // name stays mapped for features not yet renamed), 75 products. Add a mapping here before
    // using another category rather than guessing its path.
    private static readonly IDictionary<string, string> CategoryPaths = new Dictionary<string, string>
    {
        { "Laptops", "18" },
        { "Laptops & Notebooks", "18" }
    };

    // PRAC-97: the redesigned category page has no filter sidebar at all (no price range, no
    // availability, no manufacturer). The locators below are the pre-redesign Mega Filter ones
    // ("#mz-filter-0" was the desktop copy) and are unverified until the sidebar is restored -
    // every filter action checks for the sidebar first and fails fast naming the bug.
    private const string FilterSidebar = "#mz-filter-0";
    private const string MissingFilterSidebarBug = "PRAC-97";

    // Since the 2026-12 redesign the grid is OpenCart 4 markup: tiles are ".product-thumb"
    // inside "#product-list", and the pagination and "Showing ..." summary share the row that
    // follows it. The sort and page-size dropdowns are rendered once, with stable ids.
    private readonly By ProductTiles = By.CssSelector("#product-list .product-thumb");
    private readonly By ProductTitles = By.CssSelector("#product-list .product-thumb .caption h4.title a");
    private readonly By ResultCountText = By.CssSelector("#product-list ~ .row .text-end");
    private readonly By NoProductsMessage = By.XPath("//*[contains(text(),'There are no products to list in this category.')]");
    private readonly By FilterSidebarPanel = By.CssSelector(FilterSidebar);
    private readonly By PriceMinimumInput = By.CssSelector(FilterSidebar + " input[name='mz_fp[min]']");
    private readonly By PriceMaximumInput = By.CssSelector(FilterSidebar + " input[name='mz_fp[max]']");
    // AC-03 calls this control "Clear Filters". Before the redesign it was the X icon in the
    // Filter card header, tooltipped "Clear all", hidden until a filter was active.
    private readonly By ClearAllFiltersControl = By.CssSelector(FilterSidebar + " [data-mz-reset='all']");
    private readonly By TilePrice = By.CssSelector(".price");
    private readonly By TileNewPrice = By.CssSelector(".price-new");
    private readonly By SortByDropdown = By.Id("input-sort");
    private readonly By ShowDropdown = By.Id("input-limit");
    private readonly By PaginationList = By.CssSelector("#product-list ~ .row ul.pagination");
    private readonly By PaginationPageLinks = By.CssSelector("#product-list ~ .row ul.pagination li.page-item a.page-link");
    private readonly By PaginationPageLabels = By.CssSelector("#product-list ~ .row ul.pagination li.page-item .page-link");
    private readonly By CurrentPageLabel = By.CssSelector("#product-list ~ .row ul.pagination li.active .page-link");
    // PRAC-22: before the redesign every tile carried a "Compare this Product" icon button in a
    // hover-revealed ".product-action" bar. The redesigned tiles have no action buttons at all
    // (PRAC-105), so AddProductToCompare fails fast when the button is missing.
    private readonly By TileCompareButton = By.CssSelector(".btn-compare");
    private readonly By TileTitle = By.CssSelector(".caption h4.title a");
    // The store raised one global toast per addition, in the header's notification box. It was
    // the only place the compared-product count is reported. Unverified since the redesign - no
    // tile can add to compare (PRAC-105). See Open question 1 in TestCases/PRAC-22-test-cases.md.
    private readonly By CompareNotificationToast = By.CssSelector("#notification-box-top .toast");
    // Product page: "#button-cart" is the Add to Cart button (confirmed in ProductOptionsPage), so it
    // marks the page as loaded. Its "Availability: ..." and "Brand: ..." lines were read from the
    // page text in run TestRuns/PRAC-3/20261209-revised/ - no narrower locator is confirmed for Brand.
    private readonly By ProductPageAddToCartButton = By.CssSelector("#button-cart");
    private readonly By PageBody = By.TagName("body");
    // Verified live 2026-12-16 (TestCaseRunner inspect of path=18): the page's only h1 reads "Laptops".
    private readonly By PageHeading = By.CssSelector("h1");
    // TODO(PRAC-2): same pre-redesign Mega Filter markup as FilterLabelLocator; re-verify once PRAC-97
    // restores the sidebar.
    private readonly By FilterValueLabels = By.CssSelector(FilterSidebar + " .mz-filter-value label");

    // Set when a JavaScript alert opened while a URL was loading (PRAC-2 TC-29, PRAC-21 TC-21).
    // Chrome dismisses an unhandled alert on the next command, so it is recorded the moment it shows.
    private bool _javaScriptAlertShown;

    public ProductListingPage(IWebDriver driver) : base(driver)
    {

    }

    // Clicks a tile's title link and waits for that product's page. E2E TC-02, confirmed live 2026-12-16
    // (TestCaseRunner run of e2e-inspect-verify.json, case V4): "Laptops" (path=18) lists an "iMac" tile on
    // its first page, and the tile's title link opens the product page.
    public void OpenProduct(string productName)
    {
        IWebElement link = wait.Until(d => d.FindElements(ProductTitles).FirstOrDefault(e => e.Text.Trim() == productName))
            ?? throw new NoSuchElementException($"The category page has no \"{productName}\" tile on its first page.");
        ScrollIntoViewInstantly(link);
        link.Click();
        wait.Until(d => d.Url.Contains("route=product/product") && d.FindElements(ProductPageAddToCartButton).Any(e => e.Displayed));
    }

    public void NavigateToCategory(string categoryName)
    {
        driver.Navigate().GoToUrl(CategoryUrl(categoryName));
        wait.Until(d => d.FindElements(ProductTiles).Count > 0);
    }

    public void OpenCategoryWithUrlParameters(string categoryName, string urlParameters)
    {
        // Typed into the address bar as the test case gives it: the store's answer to an
        // out-of-range or tampered value may be an empty grid or an error page, so this waits
        // for the document to load, not for product tiles.
        try
        {
            driver.Navigate().GoToUrl($"{CategoryUrl(categoryName)}&{urlParameters}");
        }
        catch (UnhandledAlertException)
        {
            _javaScriptAlertShown = true;
        }

        _javaScriptAlertShown |= DismissJavaScriptAlert();
        WaitForDocumentToLoad();
    }

    public bool WasJavaScriptAlertShown()
    {
        return _javaScriptAlertShown || DismissJavaScriptAlert();
    }

    public void GoBack()
    {
        IWebElement bodyBefore = driver.FindElement(PageBody);

        driver.Navigate().Back();

        try
        {
            wait.Until(_ => IsStale(bodyBefore));
        }
        catch (WebDriverTimeoutException)
        {
            // A filter applied in place may have pushed a history entry without leaving the
            // document, so Back can legitimately keep the same page. The step records the result.
        }

        WaitForDocumentToLoad();
    }

    public string GetPageHeadingText()
    {
        return driver.FindElements(PageHeading).Select(element => element.Text.Trim()).FirstOrDefault() ?? string.Empty;
    }

    public IList<string> FindTextsShownOnPage(IEnumerable<string> texts)
    {
        string pageText = driver.FindElement(PageBody).Text;

        return texts.Where(text => pageText.Contains(text)).ToList();
    }

    public bool IsNoProductsMessageShown()
    {
        return driver.FindElements(NoProductsMessage).Any(element => element.Displayed);
    }

    public bool IsProductListed(string productName)
    {
        return GetProductTitles().Any(title => title.Trim() == productName);
    }

    public void SetPriceBound(string bound, string price)
    {
        EnsureFilterSidebarIsShown("price range");
        string signatureBefore = GetListingSignature();

        EnterPrice(bound == "minimum" ? PriceMinimumInput : PriceMaximumInput, price);
        WaitForListingToChange(signatureBefore);
    }

    public (string Minimum, string Maximum) GetPriceFilterValues()
    {
        EnsureFilterSidebarIsShown("price range");

        return (wait.Until(d => d.FindElement(PriceMinimumInput)).GetDomProperty("value") ?? string.Empty,
            wait.Until(d => d.FindElement(PriceMaximumInput)).GetDomProperty("value") ?? string.Empty);
    }

    // Everything an open-question case is asked to record, read without waiting so that a
    // missing control is reported as "(none)" instead of failing the observation.
    public string DescribeListingState()
    {
        var observations = new List<string>
        {
            $"URL \"{driver.Url}\"",
            $"heading \"{GetPageHeadingText()}\"",
            $"summary \"{FirstTextOrNone(ResultCountText)}\"",
            $"{GetProductTileCount()} product tiles",
            $"no-products message shown: {IsNoProductsMessageShown()}",
            $"\"Sort By\" shows \"{SelectedOptionOrNone(SortByDropdown)}\"",
            $"\"Show\" shows \"{SelectedOptionOrNone(ShowDropdown)}\"",
            $"current page \"{FirstTextOrNone(CurrentPageLabel)}\""
        };

        if (driver.FindElements(FilterSidebarPanel).Count == 0)
        {
            observations.Add($"no filter sidebar ({MissingFilterSidebarBug})");
        }
        else
        {
            observations.Add($"price boxes \"{FirstValueOrNone(PriceMinimumInput)}\" / \"{FirstValueOrNone(PriceMaximumInput)}\"");
            observations.Add($"checked filters: {string.Join(", ", GetCheckedFilterLabels())}");
        }

        return string.Join("; ", observations);
    }

    public void RefreshPage()
    {
        driver.Navigate().Refresh();
        wait.Until(d => d.FindElements(ProductTiles).Count > 0 || d.FindElements(NoProductsMessage).Count > 0);
    }

    public void SetPriceRange(string minimumPrice, string maximumPrice)
    {
        EnsureFilterSidebarIsShown("price range");
        string signatureBefore = GetListingSignature();

        EnterPrice(PriceMinimumInput, minimumPrice);
        EnterPrice(PriceMaximumInput, maximumPrice);
        WaitForListingToChange(signatureBefore);
    }

    public void CheckFilter(string filterLabel)
    {
        SetFilter(filterLabel, true);
    }

    public void UncheckFilter(string filterLabel)
    {
        SetFilter(filterLabel, false);
    }

    public bool IsFilterChecked(string filterLabel)
    {
        EnsureFilterSidebarIsShown($"\"{filterLabel}\"");
        IWebElement label = wait.Until(d => d.FindElement(FilterLabelLocator(filterLabel)));
        string inputId = label.GetDomAttribute("for") ?? string.Empty;

        return driver.FindElement(By.Id(inputId)).Selected;
    }

    public void ClearAllFilters()
    {
        EnsureFilterSidebarIsShown("\"Clear Filters\"");
        string signatureBefore = GetListingSignature();

        wait.Until(d => d.FindElement(ClearAllFiltersControl).Displayed);
        ClickOnElement(ClearAllFiltersControl);
        WaitForListingToChange(signatureBefore);
    }

    public int GetTotalResultCount()
    {
        IList<IWebElement> countElements = driver.FindElements(ResultCountText);

        if (countElements.Count == 0)
        {
            return 0;
        }

        Match totalMatch = Regex.Match(countElements[0].Text, @"of (\d+)");

        return totalMatch.Success ? int.Parse(totalMatch.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
    }

    public IList<string> GetProductTitles()
    {
        return driver.FindElements(ProductTitles).Select(element => element.Text).ToList();
    }

    public IList<decimal> GetProductPrices()
    {
        return driver.FindElements(ProductTiles).Select(tile => ParsePrice(GetTilePriceText(tile))).ToList();
    }

    public IList<(string Product, string PageText)> GetProductPageTextsOfListedProducts()
    {
        // Read every link before leaving the listing - the tiles go stale on the first navigation.
        var listedProducts = driver.FindElements(ProductTitles)
            .Select(link => (Name: link.Text.Trim(), Url: link.GetDomProperty("href") ?? string.Empty))
            .ToList();
        var productPages = new List<(string Product, string PageText)>();

        foreach (var (name, url) in listedProducts)
        {
            driver.Navigate().GoToUrl(url);
            wait.Until(d => d.FindElements(ProductPageAddToCartButton).Count > 0);

            // Labels and values sit in separate elements, so normalise the whitespace between them.
            string pageText = Regex.Replace(driver.FindElement(PageBody).Text, @"\s+", " ");
            productPages.Add((name, pageText));
        }

        return productPages;
    }

    public string GetNoProductsMessageText()
    {
        return wait.Until(d => d.FindElement(NoProductsMessage)).Text;
    }

    public void SelectListingOption(string dropdownLabel, string optionText)
    {
        // Both dropdowns carry onchange="location = this.value;" and every option's value is
        // a whole URL, so selecting an option navigates the page - there is no Apply button
        // and no in-place grid swap. The listing has to be waited out as a page load.
        SelectElement dropdown = new SelectElement(wait.Until(d => d.FindElement(ListingDropdown(dropdownLabel))));

        if (!dropdown.Options.Any(option => option.Text.Trim() == optionText))
        {
            // PRAC-103: "Show" no longer offers "15" - name the option and what is offered
            // instead of SelectElement's bare "Cannot locate element with text".
            throw new NoSuchElementException(
                $"The \"{dropdownLabel}\" dropdown offers no \"{optionText}\" option. Options: {string.Join(" | ", dropdown.Options.Select(option => option.Text.Trim()))}");
        }

        ReloadListing(() => dropdown.SelectByText(optionText));
    }

    public string GetSelectedListingOption(string dropdownLabel)
    {
        return new SelectElement(wait.Until(d => d.FindElement(ListingDropdown(dropdownLabel)))).SelectedOption.Text;
    }

    public void OpenPage(string pageNumber)
    {
        ReloadListing(() => ClickPageLink(pageNumber));
    }

    public void OpenPaginationLink(string linkLabel)
    {
        ReloadListing(() => ClickPageLink(linkLabel));
    }

    public void OpenLastPage()
    {
        OpenPage(GetPageNumbers().Max().ToString(CultureInfo.InvariantCulture));
    }

    public string GetCurrentPageNumber()
    {
        return wait.Until(d => d.FindElement(CurrentPageLabel)).Text;
    }

    public int GetPageCount()
    {
        return GetPageNumbers().Count;
    }

    public bool IsPaginationShown()
    {
        return driver.FindElements(PaginationList).Count > 0;
    }

    public int GetProductTileCount()
    {
        return driver.FindElements(ProductTiles).Count;
    }

    public string GetListingSummaryText()
    {
        return wait.Until(d => d.FindElement(ResultCountText)).Text;
    }

    public void AddProductToCompare(string productName)
    {
        IWebElement tile = FindProductTile(productName);
        IWebElement compareButton = tile.FindElements(TileCompareButton).FirstOrDefault()
            ?? throw new BlockedByBugException(
                $"The \"{productName}\" tile has no \"Compare this Product\" button (PRAC-105: listing tiles lost their action buttons).");

        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", tile);
        // Hovering is what reveals the action bar, so the move and the click have to be one
        // gesture - a bare Click() lands on a button the theme is still keeping hidden.
        new Actions(driver).MoveToElement(compareButton).Click().Perform();
        WaitForCompareNotification(productName);
    }

    public string GetCompareNotificationText(string productName)
    {
        return FindCompareNotification(productName).Text;
    }

    private void WaitForCompareNotification(string productName)
    {
        wait.Until(d => d.FindElements(CompareNotificationToast)
            .Any(toast => toast.Displayed && toast.Text.Contains(CompareNotificationFragment(productName))));
    }

    private IWebElement FindCompareNotification(string productName)
    {
        WaitForCompareNotification(productName);

        // Toasts stack and only fade after ten seconds, so a scenario that compares several
        // products has more than one on screen - the newest match is this product's.
        return driver.FindElements(CompareNotificationToast)
            .Last(toast => toast.Displayed && toast.Text.Contains(CompareNotificationFragment(productName)));
    }

    private static string CompareNotificationFragment(string productName)
    {
        return $"You have added {productName} to your product comparison!";
    }

    private IWebElement FindProductTile(string productName)
    {
        return wait.Until(d => d.FindElements(ProductTiles)
            .FirstOrDefault(tile => tile.FindElements(TileTitle).Any(title => title.Text.Trim() == productName)))
            ?? throw new NoSuchElementException($"The listing holds no product tile titled \"{productName}\".");
    }

    private IList<int> GetPageNumbers()
    {
        // The control also holds ">" and ">|" jump links, which are not page numbers.
        return driver.FindElements(PaginationPageLabels)
            .Select(element => element.Text)
            .Where(label => int.TryParse(label, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            .Select(label => int.Parse(label, CultureInfo.InvariantCulture))
            .ToList();
    }

    private string CategoryUrl(string categoryName)
    {
        if (!CategoryPaths.TryGetValue(categoryName, out string? categoryPath))
        {
            throw new NotSupportedException($"No category path is mapped for \"{categoryName}\" - add it to ProductListingPage.CategoryPaths.");
        }

        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');

        return $"{baseUrl}/index.php?route=product/category&path={categoryPath}";
    }

    private void WaitForDocumentToLoad()
    {
        wait.Until(d =>
        {
            try
            {
                return Equals(((IJavaScriptExecutor)d).ExecuteScript("return document.readyState"), "complete");
            }
            catch (UnhandledAlertException)
            {
                _javaScriptAlertShown = true;

                return false;
            }
        });
    }

    private bool DismissJavaScriptAlert()
    {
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

    private string FirstTextOrNone(By locator)
    {
        return driver.FindElements(locator).Select(element => element.Text.Trim()).FirstOrDefault() ?? "(none)";
    }

    private string FirstValueOrNone(By locator)
    {
        return driver.FindElements(locator).Select(element => element.GetDomProperty("value")).FirstOrDefault() ?? "(none)";
    }

    private string SelectedOptionOrNone(By locator)
    {
        IWebElement? dropdown = driver.FindElements(locator).FirstOrDefault();

        return dropdown == null ? "(none)" : new SelectElement(dropdown).SelectedOption.Text.Trim();
    }

    private IList<string> GetCheckedFilterLabels()
    {
        return driver.FindElements(FilterValueLabels)
            .Where(label => driver.FindElements(By.Id(label.GetDomAttribute("for") ?? string.Empty)).Any(input => input.Selected))
            .Select(label => label.Text.Trim())
            .ToList();
    }

    private void ClickPageLink(string linkLabel)
    {
        // The redesigned theme sets "scroll-behavior: smooth", so the scroll Selenium makes
        // before a click is still animating when the click fires and the pagination below the
        // grid is reported as intercepted. Jump the link into view instantly first, and retry
        // while the page is still settling.
        wait.Until(d =>
        {
            IWebElement link = PageLink(linkLabel);
            ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", link);

            try
            {
                link.Click();

                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
        });
    }

    // A link is matched by its label: a page number, or one of the jump links "|<", "<", ">"
    // and ">|" (labels verified live 2026-12-16 on page 3 of path=18).
    private IWebElement PageLink(string linkLabel)
    {
        return wait.Until(d => d.FindElements(PaginationPageLinks).FirstOrDefault(link => link.Text == linkLabel))
            ?? throw new NoSuchElementException($"The pagination control has no \"{linkLabel}\" link.");
    }

    private By ListingDropdown(string dropdownLabel)
    {
        return dropdownLabel switch
        {
            "Sort By" => SortByDropdown,
            "Show" => ShowDropdown,
            _ => throw new NotSupportedException($"No listing dropdown is mapped for \"{dropdownLabel}\" - the category page offers \"Sort By\" and \"Show\".")
        };
    }

    private void ReloadListing(Action navigatingAction)
    {
        IWebElement tileBeforeReload = wait.Until(d => d.FindElement(ProductTiles));

        navigatingAction();
        wait.Until(_ => IsStale(tileBeforeReload));
        wait.Until(d => d.FindElements(ProductTiles).Count > 0);
    }

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.Displayed;

            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    private void EnsureFilterSidebarIsShown(string filterControl)
    {
        // The page has fully loaded by now (NavigateToCategory waits for the tiles), so an
        // absent sidebar is a missing control, not a slow one - fail now instead of timing out.
        if (driver.FindElements(FilterSidebarPanel).Count == 0)
        {
            throw new BlockedByBugException(
                $"The category page has no filter sidebar, so the {filterControl} filter control cannot be used ({MissingFilterSidebarBug}: price, availability and manufacturer filters are missing).");
        }
    }

    private void SetFilter(string filterLabel, bool shouldBeChecked)
    {
        if (IsFilterChecked(filterLabel) == shouldBeChecked)
        {
            return;
        }

        IWebElement label = wait.Until(d => d.FindElement(FilterLabelLocator(filterLabel)));
        string signatureBefore = GetListingSignature();

        // The checkbox itself is visually hidden behind a Bootstrap custom-control label, so
        // the label is what a user - and Selenium - can actually click.
        label.Click();
        WaitForListingToChange(signatureBefore);
    }

    private void EnterPrice(By locator, string price)
    {
        IWebElement priceInput = wait.Until(d => d.FindElement(locator));

        // Both price inputs arrive pre-filled with the catalogue bounds and
        // BasePage.EnterTextInElement never clears, so typing straight into them would
        // append to the existing value.
        priceInput.Clear();
        priceInput.SendKeys(price);
        // The filter module applies on change, not on each keystroke - move focus to commit.
        priceInput.SendKeys(Keys.Tab);
    }

    private string GetTilePriceText(IWebElement tile)
    {
        IList<IWebElement> newPrices = tile.FindElements(TileNewPrice);

        return newPrices.Count > 0 ? newPrices[0].Text : tile.FindElement(TilePrice).Text;
    }

    private void WaitForListingToChange(string signatureBefore)
    {
        try
        {
            wait.Until(d => GetListingSignature() != signatureBefore);
        }
        catch (WebDriverTimeoutException)
        {
            // A filter can legitimately leave the listing untouched - setting the price range
            // to the catalogue's own bounds is the obvious case - so a listing that never
            // changes is not an error here. Let the assertion in the step decide.
        }
    }

    private string GetListingSignature()
    {
        try
        {
            string resultCount = driver.FindElements(ResultCountText).Select(element => element.Text).FirstOrDefault() ?? string.Empty;

            return $"{resultCount}|{string.Join(",", GetProductTitles())}|{driver.FindElements(NoProductsMessage).Count}";
        }
        catch (StaleElementReferenceException)
        {
            // The grid is being re-rendered underneath us - report an unusable signature so
            // the caller keeps waiting.
            return string.Empty;
        }
    }

    private static decimal ParsePrice(string priceText)
    {
        string digitsOnly = new string(priceText.Where(character => char.IsDigit(character) || character == '.').ToArray());

        return decimal.Parse(digitsOnly, CultureInfo.InvariantCulture);
    }

    private static By FilterLabelLocator(string filterLabel)
    {
        return By.XPath($"//div[@id='mz-filter-0']//div[contains(@class,'mz-filter-value')]//label[normalize-space()='{filterLabel}']");
    }
}
