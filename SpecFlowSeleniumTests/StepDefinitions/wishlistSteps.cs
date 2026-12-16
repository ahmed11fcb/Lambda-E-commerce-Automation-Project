using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-30 - Wishlist (TestCases/PRAC-30-test-cases.md). Products: iMac (product 41, listed on
// category path=18) and MacBook (product 43). "Logged in" means a fresh made-up account registered for
// the scenario (Open question 5: there is no shared test account); registering signs it in.
// TC-20/TC-21 also register a second made-up account with an empty wishlist and log it out first.
// TC-19 reuses the cart assertions in cartSteps.cs (PRAC-26).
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
    private readonly string _emptyWishlistEmail = $"qa.wishlist.empty.{Guid.NewGuid():N}@example.com";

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

    [Given("a customer account with an empty wishlist exists and is logged out")]
    public void ACustomerAccountWithAnEmptyWishlistExistsAndIsLoggedOut()
    {
        var registerPage = new RegisterPage(Hooks.driver);
        registerPage.NavigateToRegisterPage();
        registerPage.Register(_firstName, _lastName, _emptyWishlistEmail, _password);
        registerPage.LogOut();
    }

    [Given("user is on the My Account page")]
    public void UserIsOnTheMyAccountPage()
    {
        wishlistPage.OpenMyAccountWithSessionToken();
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/account"), "The shopper should be on the My Account page, still signed in");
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

    [When("user opens the wishlist page from the My Account page")]
    public void UserOpensTheWishlistPageFromTheMyAccountPage()
    {
        wishlistPage.OpenWishlistFromMyAccount();
    }

    [When("user adds \"(.*)\" to the cart from the wishlist page and opens the cart page")]
    public void UserAddsToTheCartFromTheWishlistPageAndOpensTheCartPage(string product)
    {
        wishlistPage.OpenWishlistWithSessionToken();
        wishlistPage.AddToCartFromWishlist(product);
        new CartPage(Hooks.driver).OpenCartPage();
    }

    [When("user opens \"(.*)\" from its row on the wishlist page")]
    public void UserOpensFromItsRowOnTheWishlistPage(string product)
    {
        wishlistPage.OpenWishlistWithSessionToken();
        wishlistPage.OpenProductFromWishlistRow(product);
    }

    [When("user logs out, logs in to the account with the empty wishlist and opens its wishlist from the My Account page")]
    public void UserLogsOutLogsInToTheAccountWithTheEmptyWishlistAndOpensItsWishlistFromTheMyAccountPage()
    {
        new RegisterPage(Hooks.driver).LogOut();
        LogInToTheEmptyWishlistAccountAndOpenItsWishlist();
    }

    [When("user who is not logged in adds \"(.*)\" to the wishlist, then logs in to the account with the empty wishlist and opens its wishlist from the My Account page")]
    public void UserWhoIsNotLoggedInAddsToTheWishlistThenLogsInToTheAccountWithTheEmptyWishlistAndOpensItsWishlistFromTheMyAccountPage(string product)
    {
        wishlistPage.TryAddToWishlistAsGuest(_productIds[product]);
        LogInToTheEmptyWishlistAccountAndOpenItsWishlist();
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

    [Then("the \"(.*)\" product page should open")]
    public void TheProductPageShouldOpen(string product)
    {
        // The row links to the SEO address ("/imac?route=product/product"), which has no product_id
        // (live check 2026-12-16), so the id is read from the product page's own form.
        Assert.That(wishlistPage.IsOnProductPage(), Is.True, $"Expected a product page, got {Hooks.driver.Url}");
        Assert.Multiple(() =>
        {
            Assert.That(wishlistPage.GetProductPageId(), Is.EqualTo(_productIds[product].ToString()), $"Product id of the page at {Hooks.driver.Url}");
            Assert.That(wishlistPage.GetProductPageHeading(), Is.EqualTo(product), "Product page heading");
        });
    }

    [Then("the wishlist page should show whether \"(.*)\" saved as a guest was kept")]
    public void TheWishlistPageShouldShowWhetherSavedAsAGuestWasKept(string product)
    {
        AssertOnWishlistPage();
        string outcome = wishlistPage.CountEntries(product) > 0
            ? $"\"{product}\" is listed"
            : wishlistPage.GetContentText().Contains(_emptyWishlistMessage)
                ? $"the page shows \"{_emptyWishlistMessage}\""
                : "neither the product nor the empty message is shown";
        // TODO(PRAC-30 Open question 1): assert once the team decides whether a guest's attempted
        // save should be in the account's wishlist after login or the wishlist should stay empty.
        Assert.Ignore($"Open question 1: expected guest-then-login wishlist behaviour is not agreed. Recorded: {outcome}.");
    }

    [Then("the user should be prompted to log in instead of seeing the wishlist")]
    public void TheUserShouldBePromptedToLogInInsteadOfSeeingTheWishlist()
    {
        Assert.That(wishlistPage.IsOnLoginPage(), Is.True, $"Expected the login page, got {Hooks.driver.Url}");
        Assert.That(wishlistPage.HasWishlistList(), Is.False, "No saved-items list should be shown to a guest");
    }

    private void LogInToTheEmptyWishlistAccountAndOpenItsWishlist()
    {
        var loginPage = new LoginPage(Hooks.driver);
        loginPage.NavigateToLoginPage();
        loginPage.Login(_emptyWishlistEmail, _password);
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/account"), "Logging in to the account with the empty wishlist should succeed");
        wishlistPage.OpenWishlistFromMyAccount();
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
