using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-1 - Keyword search with category filtering (TestCases/PRAC-1-test-cases.md).
[Binding]
public class HomePageSteps
{
    // Test data from TestCases/PRAC-1-test-cases.md: the exact header dropdown label, a keyword
    // that matches products (TC-01) and one that lives inside that category (TC-02).
    private const string _specificCategoryData = "Laptops & Notebooks";
    private const string _searchText = "iMac";
    private const string _keywordInsideSpecificCategory = "MacBook";
    private const string _noResultsSearchText = "zzznonexistentproduct123";
    private const string _emptySearchText = "";
    private const string _noResultsMessage = "There is no product that matches the search criteria.";
    private const string _allCategoriesOption = "All Categories";
    private const string _keywordOutsideSelectedCategory = "iPhone";
    HomePage homePage;
    SearchResultsPage searchResultsPage;
    private IList<string> _resultTitlesBeforeRefresh = new List<string>();
    private string _searchedKeyword = _searchText;

    [Given("user in any page of the website")]
    public void UserInAnyPageOnTheWebsite()
    {
        homePage = new HomePage(Hooks.driver);

        Assert.That(Hooks.driver.Url, Does.Contain("ecommerce-playground.lambdatest"));
    }

    [When("user need to search for any product with specific category")]
    public void UserNeedToSearchForAnyProductWithSpecificCategory()
    {
        homePage.SelectSpecificCategory(_specificCategoryData);
        homePage.SearchForProduct(_keywordInsideSpecificCategory);
        _searchedKeyword = _keywordInsideSpecificCategory;
    }

    [Then("search results should contains results matches the search")]
    public void SearchResultsShouldContainsResultsMatchesTheSearch()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.GetSearchHeaderText(), Does.Contain(_searchedKeyword));
        SearchResultsShouldContainsResultsMatches(_searchedKeyword);
    }

    [When("user need to search for any product without selecting category")]
    public void UserNeedToSearchForAnyProductWithoutSelectingCategory()
    {
        homePage.SearchForProduct(_searchText);
    }

    [When("user need to search for a keyword with no matching products")]
    public void UserNeedToSearchForAKeywordWithNoMatchingProducts()
    {
        homePage.SearchForProduct(_noResultsSearchText);
    }

    [Then("search results should show the no products found message")]
    public void SearchResultsShouldShowTheNoProductsFoundMessage()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.GetNoResultsMessageText(), Does.Contain(_noResultsMessage));
    }

    [When("user need to search with an empty search term")]
    public void UserNeedToSearchWithAnEmptySearchTerm()
    {
        homePage.SearchForProduct(_emptySearchText);
    }

    [Then("search results page should prompt the user to enter search criteria")]
    public void SearchResultsPageShouldPromptTheUserToEnterSearchCriteria()
    {
        // TODO(PRAC-1 Open question 1): live site (checked 2026-12-09) shows "There is no product that
        // matches the search criteria." on an empty search, not a prompt to enter criteria -
        // confirm intended behavior with the team before asserting on it.
        Assert.Ignore("Open question 1: an empty search shows \"no product matches\", not a prompt to enter search criteria.");
    }

    [When("user navigates to the blog page")]
    public void UserNavigatesToTheBlogPage()
    {
        homePage.ClickOnBlogButton();
    }

    [When("user need to search for a keyword that is not in the selected category")]
    public void UserNeedToSearchForAKeywordThatIsNotInTheSelectedCategory()
    {
        homePage.SelectSpecificCategory(_specificCategoryData);
        homePage.SearchForProduct(_keywordOutsideSelectedCategory);
    }

    [When("user need to search for \"(.*)\"")]
    public void UserNeedToSearchForKeyword(string keyword)
    {
        homePage.SearchForProduct(keyword);
    }

    [When("user need to search for any product with all categories selected")]
    public void UserNeedToSearchForAnyProductWithAllCategoriesSelected()
    {
        homePage.SelectSpecificCategory(_allCategoriesOption);
        homePage.SearchForProduct(_searchText);
    }

    [When("user refreshes the search results page")]
    public void UserRefreshesTheSearchResultsPage()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        _resultTitlesBeforeRefresh = searchResultsPage.GetResultTitles();
        searchResultsPage.RefreshPage();
    }

    [When("user need to search for any product by pressing enter")]
    public void UserNeedToSearchForAnyProductByPressingEnter()
    {
        homePage.SearchForProductWithEnterKey(_searchText);
    }

    [Then("search results should offer the option to search in subcategories")]
    public void SearchResultsShouldOfferTheOptionToSearchInSubcategories()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.IsSearchInSubcategoriesOptionShown(), Is.True,
            "the results page offers no \"Search in subcategories\" option");
    }

    [When("user checks the search in subcategories checkbox")]
    public void UserChecksTheSearchInSubcategoriesCheckbox()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        if (!searchResultsPage.IsSearchInSubcategoriesCheckboxEnabled())
        {
            // TODO(PRAC-1 Open question 2): live 2026-12-09 the checkbox is disabled while the
            // category is "All Categories", so the default search cannot select it. Whether it
            // should be selectable there is a team decision - do not assert either way yet.
            Assert.Ignore("Open question 2: the \"Search in subcategories\" checkbox is disabled under \"All Categories\"; whether it should be selectable is undecided.");
        }

        searchResultsPage.CheckSearchInSubcategories();
    }

    [Then("the search in subcategories checkbox should be checked")]
    public void TheSearchInSubcategoriesCheckboxShouldBeChecked()
    {
        Assert.That(searchResultsPage.IsSearchInSubcategoriesChecked(), Is.True,
            "the \"Search in subcategories\" checkbox is not checked after clicking it");
    }

    [Then("search results heading should read \"(.*)\"")]
    public void SearchResultsHeadingShouldRead(string expectedHeading)
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.GetSearchHeaderText(), Is.EqualTo(expectedHeading),
            "the search results page heading does not show the searched keyword literally");
    }

    [Then("no dialog or pop-up should appear")]
    public void NoDialogOrPopUpShouldAppear()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.IsBrowserDialogShown(), Is.False,
            "a browser dialog opened - the search keyword was run as script");
    }

    [Then("search results should contains results matches \"(.*)\"")]
    public void SearchResultsShouldContainsResultsMatches(string expected)
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);
        IList<string> titles = searchResultsPage.GetResultTitles();

        Assert.That(titles, Is.Not.Empty, "the search returned no products at all");
        Assert.That(titles.All(title => title.Contains(expected, StringComparison.OrdinalIgnoreCase)), Is.True,
            $"every result should contain \"{expected}\" but got: {string.Join(" | ", titles)}");
    }

    [Then("search box should still contain the searched keyword")]
    public void SearchBoxShouldStillContainTheSearchedKeyword()
    {
        // Wait for the results page first - reading the box mid-navigation hits a stale element.
        searchResultsPage = new SearchResultsPage(Hooks.driver);
        searchResultsPage.GetSearchHeaderText();

        Assert.That(homePage.GetSearchBoxValue(), Does.Contain(_searchText),
            "the header search box no longer holds the searched keyword on the results page");
    }

    [Then("search results should remain the same after the refresh")]
    public void SearchResultsShouldRemainTheSameAfterTheRefresh()
    {
        searchResultsPage = new SearchResultsPage(Hooks.driver);

        Assert.That(searchResultsPage.GetResultTitles(), Is.EqualTo(_resultTitlesBeforeRefresh));
    }
}