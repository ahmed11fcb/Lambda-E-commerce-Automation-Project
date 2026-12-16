using System.Globalization;
using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-2 - Product filtering (TestCases/PRAC-2-test-cases.md) and PRAC-21 - Sorting and pagination
// (TestCases/PRAC-21-test-cases.md). Category "Laptops" (path=18, 75 products). Filter values, price
// ranges and product-page strings ("Availability: Out Of Stock", "Brand: Apple") come from the feature.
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
    ProductListingPage productListingPage;
    private int _unfilteredProductCount;
    private int _productCountBeforeLastFilter;
    private int _productCountBeforeRefresh;
    private IList<(string Product, string PageText)> _productPages = new List<(string Product, string PageText)>();
    private IList<string> _productTitlesBeforePageChange = new List<string>();
    private IList<decimal> _productPricesBeforePageChange = new List<decimal>();

    [When("user navigates to the \"(.*)\" category page")]
    public void UserNavigatesToTheCategoryPage(string categoryName)
    {
        productListingPage = new ProductListingPage(Hooks.driver);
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

    private void RememberTheListingBeforeChangingPage()
    {
        _productTitlesBeforePageChange = productListingPage.GetProductTitles();
        _productPricesBeforePageChange = productListingPage.GetProductPrices();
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
