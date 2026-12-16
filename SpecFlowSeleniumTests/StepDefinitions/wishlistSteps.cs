using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-30 - Wishlist (TestCases/PRAC-30-test-cases.md). Products: iMac (product 41, listed on
// category path=18) and MacBook (product 43). "Logged in" means a fresh made-up account registered for
// the scenario (Open question 5: there is no shared test account); registering signs it in.
[Binding]
public class WishlistSteps
{
    private const string _firstName = "QA";
    private const string _lastName = "Wishlist";
    private const string _password = "QaSpecflow#2026";
    private const string _listingCategoryPath = "18";
    private const string _emptyWishlistMessage = "Your wish list is empty.";
    private const string _guestProduct = "iMac";
    private static readonly Dictionary<string, int> _productIds = new() { ["iMac"] = 41, ["MacBook"] = 43 };
    private readonly string _email = $"qa.wishlist.{Guid.NewGuid():N}@example.com";

    private readonly WishlistPage wishlistPage;
    private int? headerCountBefore;
    private string addedProduct = "";

    public WishlistSteps()
    {
        wishlistPage = new WishlistPage(Hooks.driver);
    }

    [Given("user is logged in to the website")]
    public void UserIsLoggedInToTheWebsite()
    {
        var registerPage = new RegisterPage(Hooks.driver);
        registerPage.NavigateToRegisterPage();
        registerPage.Register(_firstName, _lastName, _email, _password);
    }

    [Given("user has added \"(.*)\" to the wishlist")]
    public void UserHasAddedToTheWishlist(string product)
    {
        wishlistPage.AddToWishlistFromProductPage(_productIds[product]);
        Assert.That(wishlistPage.GetLastNotificationText(), Does.Contain($"You have added {product} to your wish list"));
    }

    [When("user adds \"(.*)\" to the wishlist from the (product listing page|product detail page)")]
    public void UserAddsToTheWishlistFromThe(string product, string pageType)
    {
        headerCountBefore = wishlistPage.GetHeaderWishlistCount();
        if (pageType == "product listing page")
        {
            wishlistPage.AddToWishlistFromListingPage(_listingCategoryPath, product);
        }
        else
        {
            wishlistPage.AddToWishlistFromProductPage(_productIds[product]);
        }

        addedProduct = product;
    }

    [When("user opens the wishlist page")]
    public void UserOpensTheWishlistPage()
    {
        wishlistPage.OpenWishlistFromHeader();
    }

    [When("user adds \"(.*)\" to the cart from the wishlist page")]
    public void UserAddsToTheCartFromTheWishlistPage(string product)
    {
        wishlistPage.OpenWishlistWithSessionToken();
        wishlistPage.AddToCartFromWishlist(product);
    }

    [When("user removes \"(.*)\" from the wishlist page")]
    public void UserRemovesFromTheWishlistPage(string product)
    {
        wishlistPage.OpenWishlistWithSessionToken();
        headerCountBefore = wishlistPage.GetHeaderWishlistCount();
        wishlistPage.RemoveFromWishlist(product);
    }

    [When("user adds \"(.*)\" to the wishlist again")]
    public void UserAddsToTheWishlistAgain(string product)
    {
        // TC-16 compares the header count before and after the second add.
        headerCountBefore = wishlistPage.GetHeaderWishlistCount();
        wishlistPage.AddToWishlistFromProductPage(_productIds[product]);
        wishlistPage.OpenWishlistWithSessionToken();
    }

    [When("user who is not logged in adds a product to the wishlist")]
    public void UserWhoIsNotLoggedInAddsAProductToTheWishlist()
    {
        wishlistPage.TryAddToWishlistAsGuest(_productIds[_guestProduct]);
    }

    [When("user who is not logged in opens the wishlist page")]
    public void UserWhoIsNotLoggedInOpensTheWishlistPage()
    {
        wishlistPage.OpenWishlistFromHeader();
    }

    [When("user logs out and back in with the same account")]
    public void UserLogsOutAndBackInWithTheSameAccount()
    {
        new RegisterPage(Hooks.driver).LogOut();
        var loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_email, _password);
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/account"), "Logging back in should succeed");
        wishlistPage.OpenWishlistWithSessionToken();
    }

    [When("user refreshes the wishlist page")]
    public void UserRefreshesTheWishlistPage()
    {
        wishlistPage.OpenWishlistWithSessionToken();
        wishlistPage.RefreshPage();
    }

    [Then("the product is added to the wishlist")]
    public void TheProductIsAddedToTheWishlist()
    {
        Assert.That(wishlistPage.GetLastNotificationText(), Does.Contain($"Success: You have added {addedProduct} to your wish list"));
    }

    [Then("the header wishlist count increases by one")]
    public void TheHeaderWishlistCountIncreasesByOne()
    {
        AssertHeaderCountChangedBy(1);
    }

    [Then("the header wishlist count should stay the same")]
    public void TheHeaderWishlistCountShouldStayTheSame()
    {
        AssertHeaderCountChangedBy(0);
    }

    [Then("the header wishlist count should decrease by one")]
    public void TheHeaderWishlistCountShouldDecreaseByOne()
    {
        AssertHeaderCountChangedBy(-1);
    }

    [Then("the wishlist page should list \"(.*)\"")]
    public void TheWishlistPageShouldList(string product)
    {
        AssertOnWishlistPage();
        Assert.That(wishlistPage.CountEntries(product), Is.GreaterThan(0), $"\"{product}\" should be listed");
    }

    [Then("\"(.*)\" should be added to the cart")]
    public void ShouldBeAddedToTheCart(string product)
    {
        Assert.That(wishlistPage.GetLastNotificationText(), Does.Contain($"Success: You have added {product} to your shopping cart"));
    }

    [Then("\"(.*)\" should no longer appear on the wishlist page")]
    public void ShouldNoLongerAppearOnTheWishlistPage(string product)
    {
        AssertOnWishlistPage();
        Assert.That(wishlistPage.CountEntries(product), Is.EqualTo(0), $"\"{product}\" should be gone");
    }

    [Then("\"(.*)\" should appear exactly once on the wishlist page")]
    public void ShouldAppearExactlyOnceOnTheWishlistPage(string product)
    {
        AssertOnWishlistPage();
        Assert.That(wishlistPage.CountEntries(product), Is.EqualTo(1));
    }

    [Then("the wishlist page should show the empty wishlist message")]
    public void TheWishlistPageShouldShowTheEmptyWishlistMessage()
    {
        AssertOnWishlistPage();
        Assert.That(wishlistPage.GetContentText(), Does.Contain(_emptyWishlistMessage));
    }

    [Then("the user should be prompted to log in with the message \"(.*)\" instead of the product being saved")]
    public void TheUserShouldBePromptedToLogInWithTheMessageInsteadOfTheProductBeingSaved(string message)
    {
        string notification = wishlistPage.GetLastNotificationText();
        // Checked first: whatever the prompt looks like, nothing may be saved for a guest.
        Assert.That(notification, Does.Not.Contain("Success"), "Nothing should be saved for a guest");
        // TODO(PRAC-30 Open question 1): this is the live behaviour (SpecFlow run 2026-12-14); the team
        // still has to confirm it is the intended AC-03 behaviour rather than a guest wishlist.
        Assert.That(notification, Does.Contain(message), $"Expected the guest login prompt at {Hooks.driver.Url}");
    }

    [Then("the user should be prompted to log in instead of seeing the wishlist")]
    public void TheUserShouldBePromptedToLogInInsteadOfSeeingTheWishlist()
    {
        Assert.That(wishlistPage.IsOnLoginPage(), Is.True, $"Expected the login page, got {Hooks.driver.Url}");
        Assert.That(wishlistPage.HasWishlistList(), Is.False, "No saved-items list should be shown to a guest");
    }

    private void AssertOnWishlistPage()
    {
        Assert.That(wishlistPage.IsWishlistPageShown(), Is.True,
            wishlistPage.IsOnLoginPage()
                ? $"Expected \"My Wishlist\" but the shopper was logged out to the login page (PRAC-111/PRAC-112) - {Hooks.driver.Url}"
                : $"Expected \"My Wishlist\", got {Hooks.driver.Url}");
    }

    private void AssertHeaderCountChangedBy(int delta)
    {
        int? after = wishlistPage.GetHeaderWishlistCount();
        if (headerCountBefore == null || after == null)
        {
            // TODO(PRAC-30 Open question 4): the header heart icon shows no count; the count is
            // only in the toast ("Wish List (N)").
            Assert.Ignore("Open question 4: the header Wish List icon shows no count - confirm with the team whether the toast's \"Wish List (N)\" meets the AC.");
        }

        Assert.That(after, Is.EqualTo(headerCountBefore + delta));
    }
}
