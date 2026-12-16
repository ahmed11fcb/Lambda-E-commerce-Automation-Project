using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-26 - Update or Remove Items in the Cart (TestCases/PRAC-26-test-cases.md).
// Test data from the case file: MacBook (product 43) $602.00 incl. tax / $500.00 ex tax, and
// Sony VAIO (product 46) $1,202.00 / $1,000.00. "The item" / "the first item" is MacBook and
// "the second item" is Sony VAIO; the expected figures are written out in the feature.
// The named-product steps are shared with PRAC-27 (checkout.feature), which uses iMac (product 41).
[Binding]
public class CartSteps
{
    private const string _firstProduct = "MacBook";
    private const string _secondProduct = "Sony VAIO";
    private const string _nonNumericQuantity = "abc";
    private const string _emptyCartMessage = "Your shopping cart is empty!";
    private const string _stockWarning = "Products marked with *** are not available in the desired quantity or not in stock!";

    // Product ids from the PRAC-26 / PRAC-27 test-case files and CLAUDE.md "Live-site facts".
    private static readonly IDictionary<string, int> ProductIds = new Dictionary<string, int>
    {
        { "iMac", 41 },
        { "MacBook", 43 },
        { "Sony VAIO", 46 }
    };

    private readonly CartPage cartPage;
    // Captured between typing and clicking "Update" (TC-08): the line is gone after the update.
    private string typedQuantity = "";
    private string typedQuantityInputType = "";
    // Captured right after a quantity update (TC-12), before a later removal changes the header.
    private string headerTextAfterQuantityUpdate = "";

    public CartSteps()
    {
        cartPage = new CartPage(Hooks.driver);
    }

    [Given("the cart contains exactly one item")]
    public void GivenTheCartContainsExactlyOneItem()
    {
        AddProductsAndOpenCart(_firstProduct);
    }

    [Given("the cart contains exactly one item at a quantity of \"([^\"]*)\"")]
    public void GivenTheCartContainsExactlyOneItemAtAQuantityOf(string quantity)
    {
        AddProductsAndOpenCart(_firstProduct);
        cartPage.ChangeQuantity(_firstProduct, quantity);
        Assert.That(cartPage.GetQuantity(_firstProduct), Is.EqualTo(quantity), $"\"{_firstProduct}\" should start at quantity {quantity}");
    }

    [Given("the cart contains more than one item")]
    [Given("the cart contains at least two different items")]
    public void GivenTheCartContainsTwoItems()
    {
        AddProductsAndOpenCart(_firstProduct, _secondProduct);
    }

    [Given("the shopper has added \"([^\"]*)\" to the cart and is on the cart page")]
    public void GivenTheShopperHasAddedToTheCartAndIsOnTheCartPage(string productName)
    {
        AddProductsAndOpenCart(productName);
    }

    [Given("the cart is empty")]
    public void GivenTheCartIsEmpty()
    {
        // Every scenario starts in a fresh browser session, so the cart is empty until something is added.
    }

    [When("the shopper adds \"([^\"]*)\" to the cart from its product page")]
    public void WhenTheShopperAddsToTheCartFromItsProductPage(string productName)
    {
        cartPage.AddProductToCart(GetProductId(productName));
    }

    [When("the shopper changes an item's quantity to \"(.*)\" and applies the update")]
    [When("the shopper changes the first item's quantity to \"(.*)\" and applies the update")]
    public void WhenTheShopperChangesTheFirstItemsQuantity(string quantity)
    {
        cartPage.ChangeQuantity(_firstProduct, quantity);
        headerTextAfterQuantityUpdate = cartPage.GetHeaderText();
    }

    [When("the shopper changes the second item's quantity to \"(.*)\" and applies the update")]
    public void WhenTheShopperChangesTheSecondItemsQuantity(string quantity)
    {
        cartPage.ChangeQuantity(_secondProduct, quantity);
        headerTextAfterQuantityUpdate = cartPage.GetHeaderText();
    }

    [When("the shopper changes an item's quantity to a non-numeric value and applies the update")]
    public void WhenTheShopperEntersANonNumericQuantity()
    {
        cartPage.EnterQuantity(_firstProduct, _nonNumericQuantity);
        typedQuantity = cartPage.GetQuantity(_firstProduct);
        typedQuantityInputType = cartPage.GetQuantityInputType(_firstProduct);
        cartPage.ClickUpdate(_firstProduct);
    }

    [When("the shopper removes an item from the cart")]
    public void WhenTheShopperRemovesAnItem()
    {
        cartPage.RemoveProduct(_firstProduct);
    }

    [When("the shopper removes \"([^\"]*)\" from the cart")]
    public void WhenTheShopperRemovesFromTheCart(string productName)
    {
        cartPage.RemoveProduct(productName);
    }

    [When("the shopper opens the cart page")]
    public void WhenTheShopperOpensTheCartPage()
    {
        cartPage.OpenCartPage();
    }

    [When("the shopper refreshes the cart page")]
    public void WhenTheShopperRefreshesTheCartPage()
    {
        cartPage.RefreshCartPage();
    }

    [Then("the \"([^\"]*)\" line reads quantity \"([^\"]*)\" with a Total of \"([^\"]*)\"")]
    public void ThenTheLineReadsQuantityWithATotalOf(string productName, string quantity, string lineTotal)
    {
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.GetQuantity(productName), Is.EqualTo(quantity), $"\"{productName}\" quantity field");
            // PRAC-106: the line total currently adds the $2.00 Eco Tax once per line, not per unit.
            Assert.That(cartPage.GetLineTotal(productName), Is.EqualTo(lineTotal),
                $"\"{productName}\" line Total (PRAC-106 while it fails)");
        });
    }

    [Then("the \"([^\"]*)\" line reads quantity \"([^\"]*)\"")]
    public void ThenTheLineReadsQuantity(string productName, string quantity)
    {
        Assert.That(cartPage.GetQuantity(productName), Is.EqualTo(quantity), $"\"{productName}\" quantity field");
    }

    [Then("the \"([^\"]*)\" line shows a Unit Price of \"([^\"]*)\"")]
    public void ThenTheLineShowsAUnitPriceOf(string productName, string unitPrice)
    {
        Assert.That(cartPage.GetUnitPrice(productName), Is.EqualTo(unitPrice), $"\"{productName}\" Unit Price");
    }

    [Then("the cart's Sub-Total reads \"([^\"]*)\" and its Total reads \"([^\"]*)\"")]
    public void ThenTheCartsSubTotalReadsAndItsTotalReads(string subTotal, string total)
    {
        // Sub-Total is the ex-tax figure; Total is tax-inclusive (Open question 5).
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.GetTotal("Sub-Total"), Is.EqualTo(subTotal), "Sub-Total");
            Assert.That(cartPage.GetTotal("Total"), Is.EqualTo(total), "Total");
        });
    }

    [Then("\"([^\"]*)\" is the only line in the cart")]
    public void ThenIsTheOnlyLineInTheCart(string productName)
    {
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.HasLine(productName), Is.True, $"\"{productName}\" should be in the cart");
            Assert.That(cartPage.GetLineCount(), Is.EqualTo(1), $"\"{productName}\" should be the only line");
        });
    }

    [Then("\"([^\"]*)\" is no longer in the cart")]
    public void ThenIsNoLongerInTheCart(string productName)
    {
        // Open questions 2 and 3: a quantity of "0" or a non-numeric value removes the line.
        Assert.That(cartPage.HasLine(productName), Is.False, $"\"{productName}\" should be gone from the cart");
    }

    [Then("the item remains in the cart")]
    public void ThenTheItemRemainsInTheCart()
    {
        Assert.That(cartPage.HasLine(_firstProduct), Is.True, $"\"{_firstProduct}\" should still be in the cart");
    }

    [Then("the empty-cart message is not shown")]
    public void ThenTheEmptyCartMessageIsNotShown()
    {
        Assert.That(cartPage.GetContentText(), Does.Not.Contain(_emptyCartMessage), "The empty-cart message should not be shown");
    }

    [Then("the cart shows \"(.*)\"")]
    public void ThenTheCartShows(string message)
    {
        Assert.That(cartPage.WaitForContentToShow(message), Is.True,
            $"The cart page should show \"{message}\" - it reads: {cartPage.GetContentText()}");
    }

    [Then("no cart line table is shown")]
    public void ThenNoCartLineTableIsShown()
    {
        // Runs after "the cart shows" has waited for the empty state, so the reload has finished.
        Assert.That(cartPage.IsLineTableShown(), Is.False, "The emptied cart should render no line table");
    }

    [Then("a \"(.*)\" button back to the homepage is displayed")]
    public void ThenAButtonBackToTheHomepageIsDisplayed(string label)
    {
        Assert.That(cartPage.IsContinueLinkToHomeShown(label), Is.True, $"\"{label}\" link to the homepage");
    }

    [Then("no coupon or shipping-estimate controls are shown")]
    public void ThenNoCouponOrShippingControlsAreShown()
    {
        string content = cartPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(content, Does.Not.Contain("Use Coupon Code"));
            Assert.That(content, Does.Not.Contain("Estimate Shipping & Taxes"));
        });
    }

    [Then("no validation message is shown")]
    public void ThenNoValidationMessageIsShown()
    {
        IList<string> messages = cartPage.GetValidationMessages();
        Assert.That(messages, Is.Empty, $"No validation message should be shown, got: {string.Join(" | ", messages)}");
    }

    [Then("the quantity field accepted the letters as plain text")]
    public void ThenTheQuantityFieldAcceptedTheLettersAsPlainText()
    {
        // Open question 3: the field is a plain text input, so letters can be typed into it.
        Assert.Multiple(() =>
        {
            Assert.That(typedQuantity, Is.EqualTo(_nonNumericQuantity), "Value held by the quantity field before the update");
            Assert.That(typedQuantityInputType, Is.EqualTo("text"), "Type of the quantity input");
        });
    }

    [Then("the cart warns \"(.*)\"")]
    public void ThenTheCartWarns(string warning)
    {
        Assert.That(cartPage.GetPageText(), Does.Contain(warning));
    }

    [Then("the item is marked with \"(.*)\" and still holds a quantity of \"(.*)\"")]
    public void ThenTheItemIsMarkedAndKeepsItsQuantity(string marker, string quantity)
    {
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.GetProductCellText(_firstProduct), Does.Contain(marker), "Over-stock marker");
            Assert.That(cartPage.GetQuantity(_firstProduct), Is.EqualTo(quantity), "Quantity field");
        });
    }

    [Then("no stock warning is shown and the item is not marked with \"([^\"]*)\"")]
    public void ThenNoStockWarningIsShownAndTheItemIsNotMarkedWith(string marker)
    {
        // Depends on live MacBook stock (TC-10 stock note): a "***" at this quantity is a test-data block, not a defect.
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.GetPageText(), Does.Not.Contain(_stockWarning), "Stock warning");
            Assert.That(cartPage.GetProductCellText(_firstProduct), Does.Not.Contain(marker), "Over-stock marker");
        });
    }

    [Then("the header cart summary showed \"([^\"]*)\" after the quantity update")]
    public void ThenTheHeaderCartSummaryShowedAfterTheQuantityUpdate(string summary)
    {
        // PRAC-107: the header shows only a cart badge fixed at "0", no "N item(s) - $total" summary.
        Assert.That(headerTextAfterQuantityUpdate, Does.Contain(summary), "Header cart summary after the update (PRAC-107 while it fails)");
    }

    [Then("the header cart summary reads \"(.*)\"")]
    public void ThenTheHeaderSummaryReads(string summary)
    {
        Assert.That(cartPage.GetHeaderText(), Does.Contain(summary), "Header cart summary (PRAC-107 while it fails)");
    }

    private void AddProductsAndOpenCart(params string[] productNames)
    {
        foreach (string productName in productNames)
        {
            cartPage.AddProductToCart(GetProductId(productName));
        }

        cartPage.OpenCartPage();

        foreach (string productName in productNames)
        {
            Assert.That(cartPage.HasLine(productName), Is.True, $"\"{productName}\" should be in the cart");
        }
    }

    private static int GetProductId(string productName)
    {
        return ProductIds.TryGetValue(productName, out int productId)
            ? productId
            : throw new NotSupportedException($"No product id is mapped for \"{productName}\" - add it to CartSteps.ProductIds.");
    }
}
