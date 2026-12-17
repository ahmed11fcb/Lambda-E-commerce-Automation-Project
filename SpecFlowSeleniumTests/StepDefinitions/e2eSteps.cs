using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// E2E - end-to-end shopper journeys (TestCases/E2E-test-cases.md). No single Jira story owns them
// (E2E Open question 1); each scenario is tagged with every story it crosses: PRAC-28, PRAC-1, PRAC-2,
// PRAC-3, PRAC-22, PRAC-26, PRAC-27, PRAC-29, PRAC-30.
// Product: iMac (product 41, $170.00 incl. tax on 2026-12-16), found by the keyword "iMac" and listed on
// the first page of "Laptops" (path=18). MacBook (43) is only compared: it is offered no payment method
// (E2E Open question 3). Shipping address (made up): 1 Test Street, Bristol, BS1 1AA, United Kingdom,
// region Bristol; Flat Shipping Rate; Cash On Delivery.
// Registration reuses "user is logged in to the website" (wishlistSteps.cs, a fresh qa.wishlist.<guid>@example.com
// account); the guest is "Qa Guest", qa.e2e.guest.<guid>@example.com.
// Reused outcome: "the checkout page shows" (checkoutSteps.cs) for the confirmation heading.
[Binding]
public class EndToEndSteps
{
    private const string _recipientFirstName = "Qa";
    private const string _recipientLastName = "Journey";
    private const string _guestFirstName = "Qa";
    private const string _guestLastName = "Guest";
    private const string _address = "1 Test Street";
    private const string _city = "Bristol";
    private const string _postcode = "BS1 1AA";
    private const string _country = "United Kingdom";
    private const string _region = "Bristol";
    private const string _guestDetailsSaved = "Success: Your guest account information has been saved!";
    private const string _shippingAddressSaved = "Success: You have changed shipping address!";
    private const string _flatRateShipping = "Flat Shipping Rate";
    private const string _cashOnDelivery = "Cash On Delivery";
    private const string _emptyCartMessage = "Your shopping cart is empty!";
    private const string _checkoutButton = "Checkout";

    private readonly string _guestEmail = $"qa.e2e.guest.{Guid.NewGuid():N}@example.com";

    private readonly CartPage cartPage;
    private readonly CheckoutPage checkoutPage;
    private readonly ProductOptionsPage productPage;
    // The product the journey is buying, and the checkout Total the shopper confirmed.
    private string product = "";
    private string? checkoutTotal;

    public EndToEndSteps()
    {
        cartPage = new CartPage(Hooks.driver);
        checkoutPage = new CheckoutPage(Hooks.driver);
        productPage = new ProductOptionsPage(Hooks.driver);
    }

    [Given("the shopper has searched for \"([^\"]*)\" and opened it from the search results")]
    public void GivenTheShopperHasSearchedForAndOpenedItFromTheSearchResults(string productName)
    {
        new HomePage(Hooks.driver).SearchForProduct(productName);
        var searchResultsPage = new SearchResultsPage(Hooks.driver);
        Assert.That(searchResultsPage.GetResultTitles(), Does.Contain(productName), $"Searching \"{productName}\" should list it");

        searchResultsPage.OpenResult(productName);
        product = productName;
        Assert.That(productPage.GetProductHeading(), Is.EqualTo(productName), "The search result should open its product page");
    }

    [Given("the shopper has opened \"([^\"]*)\" from the \"([^\"]*)\" category page")]
    public void GivenTheShopperHasOpenedFromTheCategoryPage(string productName, string categoryName)
    {
        var listingPage = new ProductListingPage(Hooks.driver);
        listingPage.NavigateToCategory(categoryName);
        listingPage.OpenProduct(productName);
        product = productName;
        Assert.That(productPage.GetProductHeading(), Is.EqualTo(productName), "The category tile should open its product page");
    }

    [Given("the shopper has added the product to the cart from its product page")]
    public void GivenTheShopperHasAddedTheProductToTheCartFromItsProductPage()
    {
        AddOpenProductToCart();
    }

    [Given("the shopper has added the product to the cart and changed its quantity to \"([^\"]*)\" on the cart page")]
    public void GivenTheShopperHasAddedTheProductToTheCartAndChangedItsQuantityToOnTheCartPage(string quantity)
    {
        AddOpenProductToCart();
        cartPage.OpenCartPage();
        cartPage.ChangeQuantity(product, quantity);
        Assert.That(cartPage.GetQuantity(product), Is.EqualTo(quantity), $"The \"{product}\" cart line should read quantity {quantity} after Update");
    }

    [Given("the shopper has added \"([^\"]*)\" and \"([^\"]*)\" to compare from their product pages")]
    public void GivenTheShopperHasAddedAndToCompareFromTheirProductPages(string firstProduct, string secondProduct)
    {
        // Product pages, not listing tiles: the tiles lost their compare buttons (PRAC-105).
        var comparePage = new ComparePage(Hooks.driver);
        foreach (string productName in new[] { firstProduct, secondProduct })
        {
            comparePage.NavigateToProductPage(productName);
            productPage.AddProductToCompare();
            Assert.That(productPage.GetCompareNotificationText(), Does.Contain($"You have added {productName} to your product comparison"),
                $"Adding \"{productName}\" to compare should be confirmed");
        }
    }

    [Given("the shopper has opened the comparison page and it compares \"([^\"]*)\" and \"([^\"]*)\"")]
    public void GivenTheShopperHasOpenedTheComparisonPageAndItComparesAnd(string firstProduct, string secondProduct)
    {
        // By its URL: the header has no Compare icon (PRAC-104).
        var comparePage = new ComparePage(Hooks.driver);
        comparePage.NavigateToComparePage();
        Assert.That(comparePage.GetComparedProductNames(), Is.EquivalentTo(new[] { firstProduct, secondProduct }),
            "The comparison table should list exactly the two products added");
    }

    [Given("the shopper has added \"([^\"]*)\" to the cart from the wishlist page")]
    public void GivenTheShopperHasAddedToTheCartFromTheWishlistPage(string productName)
    {
        // Through an account link that keeps the customer_token: the header heart logs the shopper out (PRAC-111).
        var wishlistPage = new WishlistPage(Hooks.driver);
        wishlistPage.OpenWishlistWithSessionToken();
        Assert.That(wishlistPage.IsWishlistPageShown(), Is.True, "The Wishlist page should open with the shopper still signed in");

        wishlistPage.AddToCartFromWishlist(productName);
        product = productName;
        Assert.That(wishlistPage.GetLastNotificationText(), Does.Contain($"You have added {productName} to your shopping cart"),
            $"Adding \"{productName}\" to the cart from the wishlist should be confirmed");
    }

    [Given("the shopper has gone from the cart page to checkout as a guest and saved made-up guest details")]
    public void GivenTheShopperHasGoneFromTheCartPageToCheckoutAsAGuestAndSavedMadeUpGuestDetails()
    {
        OpenCheckoutFromTheCartPage();
        checkoutPage.SelectGuestCheckout();
        checkoutPage.FillPersonalDetails(_guestFirstName, _guestLastName, _guestEmail);
        checkoutPage.FillShippingAddress(_guestFirstName, _guestLastName, _address, _city, _postcode, _country, _region);

        Assert.That(checkoutPage.SubmitGuestDetails(), Does.Contain(_guestDetailsSaved), "The guest details should be saved");
    }

    [Given("the shopper has gone from the cart page to checkout and saved a new shipping address")]
    public void GivenTheShopperHasGoneFromTheCartPageToCheckoutAndSavedANewShippingAddress()
    {
        OpenCheckoutFromTheCartPage();
        checkoutPage.FillShippingAddress(_recipientFirstName, _recipientLastName, _address, _city, _postcode, _country, _region);

        Assert.That(checkoutPage.SubmitShippingAddress(), Does.Contain(_shippingAddressSaved), "The shipping address should be saved");
    }

    [Given("the shopper has chosen flat rate shipping and cash on delivery payment at checkout")]
    public void GivenTheShopperHasChosenFlatRateShippingAndCashOnDeliveryPaymentAtCheckout()
    {
        checkoutPage.ChooseFlatRateShipping();
        checkoutPage.ChooseCashOnDeliveryPayment();
        Assert.Multiple(() =>
        {
            Assert.That(checkoutPage.GetChosenShippingMethod(), Does.StartWith(_flatRateShipping), "The chosen shipping method");
            Assert.That(checkoutPage.GetChosenPaymentMethod(), Is.EqualTo(_cashOnDelivery), "The chosen payment method");
            Assert.That(checkoutPage.HasOrderSummaryLine(product), Is.True, $"The order summary should list \"{product}\"");
        });

        checkoutTotal = checkoutPage.GetOrderSummaryTotal("Total");
        Assert.That(checkoutTotal, Is.Not.Null.And.Not.Empty, "The order summary should show a Total before the order is confirmed");
    }

    [When("the shopper confirms the order")]
    public void WhenTheShopperConfirmsTheOrder()
    {
        checkoutPage.ConfirmOrder();
    }

    [Then("the shopper's order history lists one order with the checkout Total")]
    public void ThenTheShoppersOrderHistoryListsOneOrderWithTheCheckoutTotal()
    {
        checkoutPage.OpenAccountFromOrderConfirmation();
        var loginPage = new LoginPage(Hooks.driver);
        loginPage.OpenOrderHistory();

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsOnOrderHistoryPageWithSessionToken(), Is.True,
                $"Order History should open with the customer_token, still signed in - URL: {Hooks.driver.Url}");
            Assert.That(loginPage.GetOrderHistoryTotals(), Is.EqualTo(new[] { checkoutTotal }),
                "The new account should list exactly the order just placed, at the Total shown at checkout");
        });
    }

    [Then("the shopper's cart is empty after the order")]
    public void ThenTheShoppersCartIsEmptyAfterTheOrder()
    {
        cartPage.OpenCartPage();
        Assert.That(cartPage.WaitForContentToShow(_emptyCartMessage), Is.True,
            () => $"The cart should be empty after the order - it reads: {cartPage.GetContentText()}");
    }

    private void AddOpenProductToCart()
    {
        productPage.AddProductToCart();
        Assert.That(productPage.IsSuccessNotificationShown(), Is.True, $"Adding \"{product}\" to the cart should be confirmed");
    }

    private void OpenCheckoutFromTheCartPage()
    {
        cartPage.OpenCartPage();
        Assert.That(cartPage.HasLine(product), Is.True, $"The cart should hold \"{product}\" before checkout");

        checkoutPage.ClickCartActionButton(_checkoutButton);
        Assert.That(checkoutPage.IsOnCheckoutRoute(), Is.True, "\"Checkout\" on the cart page should open the checkout page");
    }
}
