using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-3 - Product Options (TestCases/PRAC-3-test-cases.md). Products: Apple Cinema 30" (89),
// MacBook Air (44, out of stock).
[Binding]
public class ProductOptionsSteps
{
    // Verified live 2026-09-11: the store renders the product name with an inch mark. The
    // navigation step takes the name without it (the ProductIds key) and the cart assertion
    // checks the name up to it. The success notification step does carry the inch mark: its
    // greedy "(.*)" captures up to the final quote of the line.
    private const string _productUnderTestName = "Apple Cinema 30";
    private const string _sizeOptionLabel = "Size";
    ProductOptionsPage productOptionsPage;
    CartPage cartPage;

    [When("user navigates to the \"(.*)\" product page")]
    public void UserNavigatesToTheProductPage(string productName)
    {
        productOptionsPage = new ProductOptionsPage(Hooks.driver);
        productOptionsPage.NavigateToProduct(productName);
    }

    [When("user selects \"(.*)\" from the \"(.*)\" option")]
    public void UserSelectsFromTheOption(string optionValue, string optionLabel)
    {
        productOptionsPage.SelectOption(optionLabel, optionValue);
    }

    [When("user adds the product to the cart")]
    public void UserAddsTheProductToTheCart()
    {
        productOptionsPage.AddProductToCart();
    }

    [When("user opens the shopping cart page")]
    public void UserOpensTheShoppingCartPage()
    {
        // AddProductToCart has already waited for the store's answer, so an addition the
        // success alert reported is committed by now. When nothing was added (TC-13 expects
        // exactly that) the cart is empty and has no line to wait for, so it is opened as is.
        cartPage = new CartPage(Hooks.driver);

        if (productOptionsPage.IsSuccessNotificationShown())
        {
            cartPage.NavigateToCart();
        }
        else
        {
            cartPage.OpenCartPage();
        }
    }

    [When("user enters \"(.*)\" as the quantity")]
    public void UserEntersAsTheQuantity(string quantity)
    {
        productOptionsPage.EnterQuantity(quantity);
    }

    [Then("the cart success notification should read \"(.*)\"")]
    public void TheCartSuccessNotificationShouldRead(string expectedMessage)
    {
        // The toast text spans lines and the store puts a space before the "!", so the page
        // object captures it with its whitespace collapsed ("...shopping cart!").
        IList<string> successMessages = productOptionsPage.GetCartSuccessNotifications();

        Assert.That(successMessages, Is.Not.Empty,
            "no success notification appeared, so the product was not added to the cart");
        Assert.That(successMessages.Any(message => message.Contains(expectedMessage)), Is.True,
            $"the success notification does not read as expected - it read: \"{string.Join(" | ", successMessages)}\"");
    }

    [Then("the cart success notification \"(.*)\" should not be shown")]
    public void TheCartSuccessNotificationShouldNotBeShown(string unexpectedMessage)
    {
        // AC-04 / Open question 4: an out of stock product must not be added at all. Since the
        // re-theme it is added and this notification appears (PRAC-100), so TC-13 fails here
        // until that is fixed or the team settles on backorder instead.
        Assert.That(productOptionsPage.GetCartSuccessNotifications().Any(message => message.Contains(unexpectedMessage)), Is.False,
            "the out of stock product was added to the cart");
    }

    [Then("the product should not be added to the cart")]
    public void TheProductShouldNotBeAddedToTheCart()
    {
        Assert.That(productOptionsPage.IsSuccessNotificationShown(), Is.False,
            "the product was added to the cart even though a required option was left unselected");
    }

    [Then("no option validation error should be shown")]
    public void NoOptionValidationErrorShouldBeShown()
    {
        Assert.That(productOptionsPage.IsOptionErrorShown(_sizeOptionLabel), Is.False,
            $"an inline error is still shown against the \"{_sizeOptionLabel}\" option");
    }

    [Then("the \"(.*)\" option should show the validation error \"(.*)\"")]
    public void TheOptionShouldShowTheValidationError(string optionLabel, string expectedMessage)
    {
        Assert.That(productOptionsPage.GetOptionErrorMessage(optionLabel), Does.Contain(expectedMessage));
    }

    [Then("the displayed product price should be \"(.*)\"")]
    public void TheDisplayedProductPriceShouldBe(string expectedPrice)
    {
        // The expected prices are the option label's own arithmetic. Since the re-theme the
        // price does not move at all when a Size is chosen (PRAC-98), so these fail until
        // that is fixed - do not relax them to the unchanged base price.
        Assert.That(productOptionsPage.WaitForDisplayedPrice(expectedPrice), Is.EqualTo(expectedPrice),
            "the displayed price does not reflect the chosen Size option's surcharge");
    }

    [Then("the displayed product price should not be \"(.*)\"")]
    public void TheDisplayedProductPriceShouldNotBe(string unexpectedPrice)
    {
        Assert.That(productOptionsPage.GetDisplayedPrice(), Is.Not.EqualTo(unexpectedPrice),
            "the surcharges of both selected options were added together");
    }

    [Then("the product availability should be \"(.*)\"")]
    public void TheProductAvailabilityShouldBe(string expectedAvailability)
    {
        Assert.That(productOptionsPage.GetAvailabilityText(), Is.EqualTo(expectedAvailability));
    }

    [Then("the availability \"(.*)\" should be shown as a highlighted badge")]
    public void TheAvailabilityShouldBeShownAsAHighlightedBadge(string expectedAvailability)
    {
        // PRAC-100: since the re-theme the availability is plain text with no badge.
        Assert.That(productOptionsPage.IsAvailabilityShownAsBadge(expectedAvailability), Is.True,
            $"the availability \"{expectedAvailability}\" is shown as plain text, not as a highlighted badge");
    }

    [Then("the add to cart button should be disabled")]
    public void TheAddToCartButtonShouldBeDisabled()
    {
        // AC-04's "Needs verification" note: on 2026-09-11 the store blocked the purchase
        // outright. Since the re-theme "Add to Cart" stays enabled and unchanged on an out of
        // stock product (PRAC-100); the blocking expectation is kept until the team decides
        // (TestCases/PRAC-3-test-cases.md, Open question 4). "Buy now" no longer exists.
        Assert.That(productOptionsPage.IsAddToCartButtonDisabled(), Is.True,
            "an out of stock product still offers an enabled \"Add to Cart\" button");
    }

    [Then("the add to cart button should be labelled \"(.*)\"")]
    public void TheAddToCartButtonShouldBeLabelled(string expectedLabel)
    {
        // The theme upper-cases the label with CSS ("ADD TO CART"), so case is ignored.
        // Fails on PRAC-100 for the same reason as the step above.
        Assert.That(productOptionsPage.GetAddToCartButtonLabel(), Is.EqualTo(expectedLabel).IgnoreCase,
            "the purchase button of an out of stock product is not relabelled");
    }

    [Then("the cart should list the product with the option \"(.*)\"")]
    public void TheCartShouldListTheProductWithTheOption(string expectedOption)
    {
        string cartContents = cartPage.GetCartContentsText();

        Assert.That(cartContents, Does.Contain(_productUnderTestName),
            $"the cart does not list the product (success notification shown: {productOptionsPage.IsSuccessNotificationShown()})");
        Assert.That(cartContents, Does.Contain(expectedOption),
            $"the cart line item does not record the chosen option - it holds: {cartContents}");
    }

    [Then("the shopping cart should not list \"(.*)\"")]
    public void TheShoppingCartShouldNotList(string productName)
    {
        Assert.That(cartPage.HasLine(productName), Is.False,
            $"the cart lists \"{productName}\", so the out of stock product was added (PRAC-100)");
        Assert.That(cartPage.GetCartContentsText(), Does.Not.Contain(productName),
            $"the cart lists \"{productName}\", so the out of stock product was added (PRAC-100)");
    }

    [Then("the quantity field should not accept \"(.*)\"")]
    public void TheQuantityFieldShouldNotAccept(string rejectedQuantity)
    {
        // The field used to be an HTML number input that discarded non-numeric keystrokes.
        // Since the re-theme it is a plain text input that keeps the letters (PRAC-101).
        Assert.That(productOptionsPage.GetQuantityValue(), Does.Not.Contain(rejectedQuantity),
            "the quantity field accepted a non-numeric value");
    }
}
