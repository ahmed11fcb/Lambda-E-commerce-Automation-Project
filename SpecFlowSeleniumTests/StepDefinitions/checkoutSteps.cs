using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-27 - Proceed from the cart to checkout (TestCases/PRAC-27-test-cases.md).
// Test product: iMac (product 41), quantity 1. Adding, removing and reading cart lines use the
// named-product steps in cartSteps.cs.
[Binding]
public class CheckoutSteps
{
    private const string _emptyCartMessage = "Your shopping cart is empty!";

    private readonly CartPage cartPage;
    private readonly CheckoutPage checkoutPage;

    public CheckoutSteps()
    {
        cartPage = new CartPage(Hooks.driver);
        checkoutPage = new CheckoutPage(Hooks.driver);
    }

    [Given("the shopper's cart is empty")]
    public void GivenTheShoppersCartIsEmpty()
    {
        // Every scenario starts in a fresh browser session (Hooks), so the cart is empty by
        // construction. The header has no cart summary to confirm it from (PRAC-107), and the
        // Then steps check the empty-cart message on the page itself.
    }

    [When("the shopper navigates directly to the checkout page")]
    public void WhenTheShopperNavigatesDirectlyToTheCheckoutPage()
    {
        checkoutPage.NavigateToCheckoutPage();
    }

    [When("the shopper clicks \"(.*)\"")]
    public void WhenTheShopperClicks(string buttonLabel)
    {
        checkoutPage.ClickCartActionButton(buttonLabel);
    }

    [When("the shopper clicks \"(.*)\" and then opens the cart again from the homepage")]
    public void WhenTheShopperClicksAndThenOpensTheCartAgainFromTheHomepage(string buttonLabel)
    {
        checkoutPage.ClickCartActionButton(buttonLabel);
        Assert.That(checkoutPage.IsHomepageLoaded(), Is.True, $"\"{buttonLabel}\" should return to the homepage, got {Hooks.driver.Url}");
        cartPage.OpenCartPage();
    }

    [When("the shopper opens the cart page and clicks \"(.*)\"")]
    public void WhenTheShopperOpensTheCartPageAndClicks(string buttonLabel)
    {
        cartPage.OpenCartPage();

        if (!checkoutPage.HasCheckoutControlOnCartPage())
        {
            // TODO(PRAC-27 Open question 3): the empty cart page shows only "Your shopping cart is
            // empty!" and "Continue" - there is no "Checkout" control to click.
            Assert.Ignore("Open question 3: the empty cart page has no \"Checkout\" control, so it cannot be clicked - confirm the intended behaviour with the team.");
        }

        checkoutPage.ClickCartActionButton(buttonLabel);
    }

    [Then("the checkout page shows \"(.*)\"")]
    public void ThenTheCheckoutPageShows(string message)
    {
        Assert.That(checkoutPage.WaitForContentToShow(message), Is.True,
            $"The checkout page should show \"{message}\" - it reads: {checkoutPage.GetContentText()}");
    }

    [Then("no shipping, payment, or confirmation checkout steps are shown")]
    [Then("no checkout step is shown")]
    [Then("the shopper is not taken to any shipping, payment, or confirmation step")]
    public void ThenNoCheckoutStepIsShown()
    {
        // Wait for the empty-cart state first, so the negative check below cannot pass on a page
        // that has not finished rendering its checkout steps yet.
        Assert.That(checkoutPage.WaitForContentToShow(_emptyCartMessage), Is.True,
            $"The empty-cart message \"{_emptyCartMessage}\" should be shown - got {Hooks.driver.Url}");
        Assert.That(checkoutPage.AreCheckoutStepsShown(), Is.False, "No checkout step should be shown");
    }

    [Then("the URL contains \"([^\"]*)\" and the checkout form's First Name field is shown")]
    public void ThenTheUrlContainsAndTheCheckoutFormsFirstNameFieldIsShown(string route)
    {
        // Open question 1: the flow observed on 2026-12-09 - "Checkout" opens one checkout page
        // with the personal-details form, no separate checkout-options screen.
        Assert.Multiple(() =>
        {
            Assert.That(Hooks.driver.Url, Does.Contain(route), "Checkout URL");
            Assert.That(checkoutPage.IsCheckoutFormShown(), Is.True, "The checkout form's \"First Name\" field should be shown");
        });
    }

    [Then("the homepage loads")]
    public void ThenTheHomepageLoads()
    {
        Assert.That(checkoutPage.IsHomepageLoaded(), Is.True, $"Expected a URL containing \"route=common/home\", got {Hooks.driver.Url}");
    }

    [Then("the checkout page offers a \"([^\"]*)\" radio selected by default and a \"([^\"]*)\" radio without requiring login")]
    public void ThenTheCheckoutPageOffersARadioSelectedByDefaultAndARadioWithoutRequiringLogin(string registerLabel, string guestLabel)
    {
        // Open question 1: asserts the flow observed on 2026-12-09 until the team confirms it.
        Assert.That(checkoutPage.IsOnCheckoutRoute(), Is.True,
            $"The shopper should stay on checkout, not be sent to login/register - got {Hooks.driver.Url}");
        Assert.That(checkoutPage.IsGuestCheckoutOptionAvailable(), Is.True, $"A \"{guestLabel}\" radio should be offered");

        string content = checkoutPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Contain(registerLabel), $"\"{registerLabel}\" label");
            Assert.That(content, Does.Contain(guestLabel), $"\"{guestLabel}\" label");
            Assert.That(checkoutPage.IsGuestCheckoutSelected(), Is.False, $"\"{guestLabel}\" should not be selected by default");
            Assert.That(checkoutPage.IsRegisterAccountSelected(), Is.True, $"\"{registerLabel}\" should be selected by default");
        });
    }

    [Then("the cart page still shows \"(.*)\"")]
    public void ThenTheCartPageStillShows(string message)
    {
        Assert.That(cartPage.WaitForContentToShow(message), Is.True,
            $"The cart page should still show \"{message}\" - it reads: {cartPage.GetContentText()}");
    }
}
