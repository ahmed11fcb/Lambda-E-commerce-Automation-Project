using System.Globalization;
using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-2 - Product filtering (TestCases/PRAC-2-test-cases.md) and PRAC-21 - Sorting and pagination
// (TestCases/PRAC-21-test-cases.md). Category "Laptops" (path=18, 75 products). Filter values, price
// ranges and product-page strings ("Availability: Out Of Stock", "Brand: Apple") come from the feature.
// The cases added 2026-12-16 also open the listing with tampered URL parameters ("page=99", "limit=abc",
// "sort=p.price;DROP&order=xyz", "<script>alert(1)</script>"); cases pending an open question record
// what the store did and are reported as skipped.
[Binding]
public class ProductListingSteps
{
    // Confirmed live (curl of the category page with a zero-result filter combination): the
    // filtered listing uses this message, not the search page's "There is no product that
    // matches the search criteria." - this resolves Open question 4 in the test-case file.
    private const string _noProductsMessage = "There are no products to list in this category.";
    private const string _priceAscending = "price ascending";
    private const string _priceDescending = "price descending";
    private const string _nameAscending = "name ascending";
    private const string _sortByDropdown = "Sort By";
    // PHP's error prefixes: any of them in the page text means a server error leaked into the listing.
    private static readonly string[] _serverErrorTexts = { "Fatal error", "Parse error", "Warning: ", "Notice: ", "Deprecated: " };
    ProductListingPage productListingPage;
    private string _categoryName = string.Empty;
    private int _unfilteredProductCount;
    private int _productCountBeforeLastFilter;
    private int _productCountBeforeRefresh;
    private int _productCountBeforePageChange;
    private IList<(string Product, string PageText)> _productPages = new List<(string Product, string PageText)>();
    private IList<string> _productTitlesBeforePageChange = new List<string>();
    private IList<decimal> _productPricesBeforePageChange = new List<decimal>();
    private IList<string> _productTitlesBeforeLastSelection = new List<string>();

    [When("user navigates to the \"(.*)\" category page")]
    public void UserNavigatesToTheCategoryPage(string categoryName)
    {
        productListingPage = new ProductListingPage(Hooks.driver);
        _categoryName = categoryName;
        productListingPage.NavigateToCategory(categoryName);

        _unfilteredProductCount = productListingPage.GetTotalResultCount();
        _productCountBeforeLastFilter = _unfilteredProductCount;
    }

    [When("user sets the price filter from \"(.*)\" to \"(.*)\"")]
    public void UserSetsThePriceFilterFromTo(string minimumPrice, string maximumPrice)
    {
        productListingPage.SetPriceRange(minimumPrice, maximumPrice);
    }

    [When("user checks the \"(.*)\" filter in the sidebar")]
    public void UserChecksTheFilterInTheSidebar(string filterLabel)
    {
        _productCountBeforeLastFilter = productListingPage.GetTotalResultCount();
        productListingPage.CheckFilter(filterLabel);
    }

    [When("user unchecks the \"(.*)\" filter in the sidebar")]
    public void UserUnchecksTheFilterInTheSidebar(string filterLabel)
    {
        productListingPage.UncheckFilter(filterLabel);
    }

    [When("user clears all active filters")]
    public void UserClearsAllActiveFilters()
    {
        productListingPage.ClearAllFilters();
    }

    [When("user refreshes the category page")]
    public void UserRefreshesTheCategoryPage()
    {
        _productCountBeforeRefresh = productListingPage.GetTotalResultCount();
        productListingPage.RefreshPage();
    }

    [When("user opens the product page of each product shown")]
    public void UserOpensTheProductPageOfEachProductShown()
    {
        // A category tile shows only a name and a price, so stock status and brand can only be
        // read on each result's own product page (PRAC-2 "Notes from automating").
        _productPages = productListingPage.GetProductPageTextsOfListedProducts();
    }

    [Then("every product shown should be priced between \"(.*)\" and \"(.*)\"")]
    public void EveryProductShownShouldBePricedBetween(string minimumPrice, string maximumPrice)
    {
        decimal minimum = decimal.Parse(minimumPrice, CultureInfo.InvariantCulture);
        decimal maximum = decimal.Parse(maximumPrice, CultureInfo.InvariantCulture);
        IList<decimal> prices = productListingPage.GetProductPrices();

        Assert.That(prices, Is.Not.Empty, "the price filter left no products in the listing at all");
        Assert.That(prices.All(price => price >= minimum && price <= maximum), Is.True,
            $"every product should cost between {minimum} and {maximum} but got: {string.Join(" | ", prices)}");
    }

    [Then("product listing should be filtered by \"(.*)\"")]
    public void ProductListingShouldBeFilteredBy(string filterLabel)
    {
        // A product tile on the category grid carries only a name and a price - neither stock
        // status nor manufacturer is rendered on it - so "every product shown is marked in
        // stock" cannot be read off the listing. What is observable is asserted instead: the
        // filter stays selected and the listing shrinks below the unfiltered category.
        Assert.That(productListingPage.IsFilterChecked(filterLabel), Is.True,
            $"the \"{filterLabel}\" filter is not selected after clicking it");
        Assert.That(productListingPage.GetTotalResultCount(), Is.LessThan(_unfilteredProductCount),
            $"the \"{filterLabel}\" filter did not narrow the listing below the {_unfilteredProductCount} products in the unfiltered category");
    }

    [Then("the listing summary should report a total of \"(.*)\" products")]
    public void TheListingSummaryShouldReportATotalOfProducts(string expectedTotal)
    {
        Assert.That(productListingPage.GetTotalResultCount(), Is.EqualTo(int.Parse(expectedTotal, CultureInfo.InvariantCulture)),
            $"the \"Showing\" line does not read \"of {expectedTotal}\"");
    }

    [Then("the listing summary should report the same total as before the refresh")]
    public void TheListingSummaryShouldReportTheSameTotalAsBeforeTheRefresh()
    {
        Assert.That(productListingPage.GetTotalResultCount(), Is.EqualTo(_productCountBeforeRefresh),
            "the \"Showing\" line reports a different number of products after the refresh");
    }

    [Then("no product page should show \"(.*)\"")]
    public void NoProductPageShouldShow(string unexpectedText)
    {
        IList<string> productsShowingText = _productPages
            .Where(page => page.PageText.Contains(unexpectedText))
            .Select(page => page.Product)
            .ToList();

        Assert.That(_productPages, Is.Not.Empty, "the listing held no product pages to open");
        Assert.That(productsShowingText, Is.Empty,
            $"these product pages show \"{unexpectedText}\": {string.Join(" | ", productsShowingText)}");
    }

    [Then("every product page should show \"(.*)\"")]
    public void EveryProductPageShouldShow(string expectedText)
    {
        IList<string> productsMissingText = _productPages
            .Where(page => !page.PageText.Contains(expectedText))
            .Select(page => page.Product)
            .ToList();

        Assert.That(_productPages, Is.Not.Empty, "the listing held no product pages to open");
        Assert.That(productsMissingText, Is.Empty,
            $"these product pages do not show \"{expectedText}\": {string.Join(" | ", productsMissingText)}");
    }

    [Then("every product page should show \"(.*)\" or \"(.*)\", with at least one of each")]
    public void EveryProductPageShouldShowOrWithAtLeastOneOfEach(string firstText, string secondText)
    {
        IList<string> productsShowingNeither = _productPages
            .Where(page => !page.PageText.Contains(firstText) && !page.PageText.Contains(secondText))
            .Select(page => page.Product)
            .ToList();

        Assert.That(_productPages, Is.Not.Empty, "the listing held no product pages to open");
        Assert.That(productsShowingNeither, Is.Empty,
            $"these product pages show neither \"{firstText}\" nor \"{secondText}\": {string.Join(" | ", productsShowingNeither)}");
        Assert.That(_productPages.Any(page => page.PageText.Contains(firstText)), Is.True,
            $"no product page shows \"{firstText}\"");
        Assert.That(_productPages.Any(page => page.PageText.Contains(secondText)), Is.True,
            $"no product page shows \"{secondText}\"");
    }

    [Then("product listing should show the no products to list message")]
    public void ProductListingShouldShowTheNoProductsToListMessage()
    {
        Assert.That(productListingPage.GetNoProductsMessageText(), Does.Contain(_noProductsMessage));
        Assert.That(productListingPage.GetProductTitles(), Is.Empty);
    }

    [Then("the \"(.*)\" filter should still be applied")]
    public void TheFilterShouldStillBeApplied(string filterLabel)
    {
        Assert.That(productListingPage.IsFilterChecked(filterLabel), Is.True,
            $"the \"{filterLabel}\" filter is no longer selected");
    }

    [Then("product listing should show more products than the previous filter selection")]
    public void ProductListingShouldShowMoreProductsThanThePreviousFilterSelection()
    {
        Assert.That(productListingPage.GetTotalResultCount(), Is.GreaterThan(_productCountBeforeLastFilter),
            "checking a second manufacturer should broaden the listing, not narrow it");
    }

    [When("user selects \"(.*)\" from the \"(.*)\" dropdown")]
    public void UserSelectsFromTheDropdown(string optionText, string dropdownLabel)
    {
        _productTitlesBeforeLastSelection = productListingPage.GetProductTitles();
        productListingPage.SelectListingOption(dropdownLabel, optionText);
    }

    [When("user opens page \"(.*)\" from the pagination control")]
    public void UserOpensPageFromThePaginationControl(string pageNumber)
    {
        RememberTheListingBeforeChangingPage();
        productListingPage.OpenPage(pageNumber);
    }

    [When("user opens the last page from the pagination control")]
    public void UserOpensTheLastPageFromThePaginationControl()
    {
        RememberTheListingBeforeChangingPage();
        productListingPage.OpenLastPage();
    }

    [Then("the \"(.*)\" dropdown should still show \"(.*)\"")]
    public void TheDropdownShouldStillShow(string dropdownLabel, string expectedOption)
    {
        Assert.That(productListingPage.GetSelectedListingOption(dropdownLabel), Is.EqualTo(expectedOption),
            $"the \"{dropdownLabel}\" dropdown no longer shows \"{expectedOption}\"");
    }

    [Then("the \"(.*)\" dropdown should default to \"(.*)\"")]
    public void TheDropdownShouldDefaultTo(string dropdownLabel, string expectedOption)
    {
        // A precondition of PRAC-21 TC-02/TC-08: the listing opens at the AC's default page
        // size. The live store opens at 10 and offers no 15 - PRAC-103.
        Assert.That(productListingPage.GetSelectedListingOption(dropdownLabel), Is.EqualTo(expectedOption),
            $"the \"{dropdownLabel}\" dropdown does not open at its default \"{expectedOption}\"");
    }

    [Then("product listing should be ordered by \"(.*)\"")]
    public void ProductListingShouldBeOrderedBy(string ordering)
    {
        switch (ordering)
        {
            case _priceAscending:
                AssertPricesAreOrdered(productListingPage.GetProductPrices(), ascending: true);
                break;
            case _priceDescending:
                AssertPricesAreOrdered(productListingPage.GetProductPrices(), ascending: false);
                break;
            case _nameAscending:
                AssertNamesAreAscending(productListingPage.GetProductTitles());
                break;
            default:
                throw new NotSupportedException($"No ordering check is implemented for \"{ordering}\".");
        }
    }

    [Then("product listing should show \"(.*)\" products on the page")]
    public void ProductListingShouldShowProductsOnThePage(string expectedCount)
    {
        Assert.That(productListingPage.GetProductTileCount(),
            Is.EqualTo(int.Parse(expectedCount, CultureInfo.InvariantCulture)));
    }

    [Then("the listing summary should read \"(.*)\"")]
    public void TheListingSummaryShouldRead(string expectedSummary)
    {
        Assert.That(productListingPage.GetListingSummaryText(), Is.EqualTo(expectedSummary));
    }

    [Then("the pagination control should offer \"(.*)\" pages")]
    public void ThePaginationControlShouldOfferPages(string expectedPageCount)
    {
        Assert.That(productListingPage.GetPageCount(),
            Is.EqualTo(int.Parse(expectedPageCount, CultureInfo.InvariantCulture)),
            $"the pagination control does not offer {expectedPageCount} pages for the current page size");
    }

    [Then("the pagination control should mark \"(.*)\" as the current page")]
    public void ThePaginationControlShouldMarkAsTheCurrentPage(string expectedPageNumber)
    {
        Assert.That(productListingPage.GetCurrentPageNumber(), Is.EqualTo(expectedPageNumber));
    }

    [Then("product listing should show different products than the page before it")]
    public void ProductListingShouldShowDifferentProductsThanThePageBeforeIt()
    {
        Assert.That(_productTitlesBeforePageChange, Is.Not.Empty, "no earlier page was recorded to compare against");
        Assert.That(productListingPage.GetProductTitles(), Is.Not.EqualTo(_productTitlesBeforePageChange),
            "the later page shows exactly the same products as the page before it");
    }

    [Then("product listing should continue the price ascending order from the page before it")]
    public void ProductListingShouldContinueThePriceAscendingOrderFromThePageBeforeIt()
    {
        IList<decimal> pricesOnThisPage = productListingPage.GetProductPrices();

        Assert.That(_productPricesBeforePageChange, Is.Not.Empty, "no earlier page was recorded to compare against");
        AssertPricesAreOrdered(pricesOnThisPage, ascending: true);
        Assert.That(pricesOnThisPage.First(), Is.GreaterThanOrEqualTo(_productPricesBeforePageChange.Last()),
            "the sort order restarted instead of continuing across the page boundary");
    }

    [Then("no pagination control should be shown")]
    public void NoPaginationControlShouldBeShown()
    {
        Assert.That(productListingPage.IsPaginationShown(), Is.False,
            "page-number links are still shown even though the whole listing fits on one page");
    }

    [When("user opens the \"(.*)\" category page with the URL parameters \"(.*)\"")]
    public void UserOpensTheCategoryPageWithTheUrlParameters(string categoryName, string urlParameters)
    {
        productListingPage = new ProductListingPage(Hooks.driver);
        _categoryName = categoryName;
        productListingPage.OpenCategoryWithUrlParameters(categoryName, urlParameters);
    }

    [When("user sets the price filter (minimum|maximum) to \"(.*)\"")]
    public void UserSetsThePriceFilterTo(string bound, string price)
    {
        productListingPage.SetPriceBound(bound, price);
    }

    [When("user opens the \"(.*)\" link from the pagination control")]
    public void UserOpensTheLinkFromThePaginationControl(string linkLabel)
    {
        RememberTheListingBeforeChangingPage();
        productListingPage.OpenPaginationLink(linkLabel);
    }

    [When("user presses the browser Back button on the category page")]
    public void UserPressesTheBrowserBackButtonOnTheCategoryPage()
    {
        productListingPage.GoBack();
    }

    [Then("the \"(.*)\" filter should no longer be applied")]
    public void TheFilterShouldNoLongerBeApplied(string filterLabel)
    {
        Assert.That(productListingPage.IsFilterChecked(filterLabel), Is.False,
            $"the \"{filterLabel}\" filter is still selected");
    }

    [Then("the price filter boxes should show \"(.*)\" and \"(.*)\"")]
    public void ThePriceFilterBoxesShouldShowAnd(string expectedMinimum, string expectedMaximum)
    {
        (string minimum, string maximum) = productListingPage.GetPriceFilterValues();

        Assert.That(minimum, Is.EqualTo(expectedMinimum), "the price filter's minimum box was not reset");
        Assert.That(maximum, Is.EqualTo(expectedMaximum), "the price filter's maximum box was not reset");
    }

    [Then("the price filter boxes should not contain \"(.*)\"")]
    public void ThePriceFilterBoxesShouldNotContain(string unexpectedText)
    {
        (string minimum, string maximum) = productListingPage.GetPriceFilterValues();

        Assert.That(minimum, Does.Not.Contain(unexpectedText), "the URL payload was written into the minimum price box");
        Assert.That(maximum, Does.Not.Contain(unexpectedText), "the URL payload was written into the maximum price box");
    }

    [Then("product listing should not show the no products to list message")]
    public void ProductListingShouldNotShowTheNoProductsToListMessage()
    {
        Assert.That(productListingPage.IsNoProductsMessageShown(), Is.False,
            $"\"{_noProductsMessage}\" is still shown");
    }

    [Then("the listing summary should report the same total as before the page change")]
    public void TheListingSummaryShouldReportTheSameTotalAsBeforeThePageChange()
    {
        Assert.That(productListingPage.GetTotalResultCount(), Is.EqualTo(_productCountBeforePageChange),
            "the \"Showing\" line reports a different total on the new page, so the filter was not kept");
    }

    [Then("the \"(.*)\" category page should still be shown with no server error text")]
    public void TheCategoryPageShouldStillBeShownWithNoServerErrorText(string categoryName)
    {
        Assert.That(productListingPage.GetPageHeadingText(), Is.EqualTo(categoryName),
            $"the \"{categoryName}\" category page is no longer shown");
        Assert.That(productListingPage.FindTextsShownOnPage(_serverErrorTexts), Is.Empty,
            "the page shows server error text");
    }

    [Then("product listing should show at least one product")]
    public void ProductListingShouldShowAtLeastOneProduct()
    {
        Assert.That(productListingPage.GetProductTileCount(), Is.GreaterThan(0), "the listing shows no product tiles");
    }

    [Then("the category page should not show any of the texts \"(.*)\"")]
    public void TheCategoryPageShouldNotShowAnyOfTheTexts(string commaSeparatedTexts)
    {
        IEnumerable<string> unexpectedTexts = commaSeparatedTexts.Split(',').Select(text => text.Trim());

        Assert.That(productListingPage.FindTextsShownOnPage(unexpectedTexts), Is.Empty,
            "the page shows text that only a failed or injected query would produce");
    }

    [Then("no JavaScript alert should have opened on the category page")]
    public void NoJavaScriptAlertShouldHaveOpenedOnTheCategoryPage()
    {
        Assert.That(productListingPage.WasJavaScriptAlertShown(), Is.False,
            "a JavaScript alert opened - the URL parameter was run as script");
    }

    [Then("the first \"(.*)\" product names should be the same as before the last dropdown selection")]
    public void TheFirstProductNamesShouldBeTheSameAsBeforeTheLastDropdownSelection(string count)
    {
        int productCount = int.Parse(count, CultureInfo.InvariantCulture);

        Assert.That(_productTitlesBeforeLastSelection, Has.Count.GreaterThanOrEqualTo(productCount),
            "too few product names were noted before the dropdown selection");
        Assert.That(productListingPage.GetProductTitles().Take(productCount).ToList(),
            Is.EqualTo(_productTitlesBeforeLastSelection.Take(productCount).ToList()),
            "the grid does not show the products, in the order, it showed before the dropdown selection");
    }

    [Then("the listing outcome should be recorded for \"(.*)\" open question \"(.*)\"")]
    public void TheListingOutcomeShouldBeRecordedForOpenQuestion(string storyKey, string questionNumber)
    {
        // TODO(PRAC-2 Open questions 7, 8, 9 / PRAC-21 Open questions 5, 6, 7): the expected result of
        // these cases is "record what the store does" - nothing is asserted until the team answers.
        // The observation goes into the skip message so each run still records it.
        Assert.Ignore($"Open question {questionNumber} ({storyKey}): the expected behaviour is not agreed yet. "
            + $"Observed: {productListingPage.DescribeListingState()}; total before the last filter change {_productCountBeforeLastFilter}.");
    }

    [Then("whether \"(.*)\" is listed should be recorded for \"(.*)\" open question \"(.*)\"")]
    public void WhetherIsListedShouldBeRecordedForOpenQuestion(string productName, string storyKey, string questionNumber)
    {
        // TODO(PRAC-2 Open question 6): which price the range filters on (incl. tax, ex tax or
        // special) and whether its bounds are inclusive is not agreed, so the presence of the
        // product on the range edges is recorded, not asserted.
        Assert.Ignore($"Open question {questionNumber} ({storyKey}): which price is filtered and whether the bounds are inclusive is not agreed. "
            + $"Observed: \"{productName}\" listed: {productListingPage.IsProductListed(productName)}; {productListingPage.DescribeListingState()}.");
    }

    [Then("the sort order fallback should be recorded for \"(.*)\" open question \"(.*)\"")]
    public void TheSortOrderFallbackShouldBeRecordedForOpenQuestion(string storyKey, string questionNumber)
    {
        string selectedSort = productListingPage.GetSelectedListingOption(_sortByDropdown);
        IList<string> tamperedOrder = productListingPage.GetProductTitles();

        productListingPage.NavigateToCategory(_categoryName);
        bool matchesDefaultOrder = productListingPage.GetProductTitles().SequenceEqual(tamperedOrder);

        // TODO(PRAC-21 Open question 8): whether an unrecognised sort/order falls back to
        // "Default" is not agreed - record the dropdown and the grid order, assert nothing.
        Assert.Ignore($"Open question {questionNumber} ({storyKey}): the fallback for an unrecognised sort/order is not agreed. "
            + $"Observed: \"Sort By\" showed \"{selectedSort}\"; grid order matched the \"Default\" order: {matchesDefaultOrder}.");
    }

    private void RememberTheListingBeforeChangingPage()
    {
        _productTitlesBeforePageChange = productListingPage.GetProductTitles();
        _productPricesBeforePageChange = productListingPage.GetProductPrices();
        _productCountBeforePageChange = productListingPage.GetTotalResultCount();
    }

    private static void AssertPricesAreOrdered(IList<decimal> prices, bool ascending)
    {
        Assert.That(prices, Is.Not.Empty, "the listing shows no products to order");

        IEnumerable<decimal> expectedOrder = ascending ? prices.OrderBy(price => price) : prices.OrderByDescending(price => price);

        // Prices repeat heavily in the demo catalogue, so "ordered" has to mean
        // non-decreasing (or non-increasing), never strictly so.
        Assert.That(prices, Is.EqualTo(expectedOrder.ToList()),
            $"prices are not in {(ascending ? "ascending" : "descending")} order: {string.Join(" | ", prices)}");
    }

    private static void AssertNamesAreAscending(IList<string> productNames)
    {
        Assert.That(productNames, Is.Not.Empty, "the listing shows no products to order");
        Assert.That(productNames, Is.EqualTo(productNames.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToList()),
            $"product names are not in ascending alphabetical order: {string.Join(" | ", productNames)}");
    }
}
