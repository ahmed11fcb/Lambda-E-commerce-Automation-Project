using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// DRAFT-ORDERS-1 (order history) and DRAFT-ORDERS-2 (order details): Features/orders.feature,
// TestCases/DRAFT-ORDERS-1-test-cases.md and DRAFT-ORDERS-2-test-cases.md. The stories are drafts
// (Backlog/DRAFT-ORDERS-backlog.md) and not in Jira yet.
// Test data (made up): fresh accounts qa.orders.<guid>@example.com, "Qa" "Orders", password "Qa-Orders-2026!";
// each "placed iMac order" buys iMac (product 41) with the new shipping address 1 Test Street, Bristol, BS1 1AA,
// United Kingdom, region Bristol, Flat Shipping Rate and Cash On Delivery: checkout Total $178.00. A second order
// reuses the saved address, which checkout preselects (verified 2026-12-21).
// The Order ID is "noted" as the test cases say: from the order details, reached through the order history.
// ReturnsSteps (returnsSteps.cs) reuses these preconditions and the noted state through context injection.
[Binding]
public class OrdersSteps
{
    private const string _firstName = "Qa";
    private const string _lastName = "Orders";
    private const string _password = "Qa-Orders-2026!";
    private const string _product = "iMac";
    private const int _productId = 41;
    private const string _address = "1 Test Street";
    private const string _city = "Bristol";
    private const string _postcode = "BS1 1AA";
    private const string _country = "United Kingdom";
    private const string _region = "Bristol";
    private const string _shippingAddressSaved = "Success: You have changed shipping address!";
    private const string _orderPlaced = "Your order has been placed!";
    private const string _invalidTokenWarning = "Warning: Invalid token session. Please login again!";
    private const string _dateFormat = "dd/MM/yyyy";

    private readonly OrdersPage ordersPage;
    private readonly RegisterPage registerPage;
    private readonly CartPage cartPage;
    private readonly CheckoutPage checkoutPage;
    private readonly LoginPage loginPage;

    // The account the scenario works with, its My Account address (with the customer_token) and the Order IDs
    // noted from the order details, oldest first. The "other" account is the one whose data must stay hidden.
    public string Email { get; private set; } = "";
    public string AccountUrl { get; private set; } = "";
    public List<string> NotedOrderIds { get; } = new();
    public string NotedOrderId => NotedOrderIds.LastOrDefault() ?? throw new InvalidOperationException("No order was noted.");
    public string OtherAccountOrderId { get; private set; } = "";
    private string buyAgainNotification = "";

    public OrdersSteps()
    {
        ordersPage = new OrdersPage(Hooks.driver);
        registerPage = new RegisterPage(Hooks.driver);
        cartPage = new CartPage(Hooks.driver);
        checkoutPage = new CheckoutPage(Hooks.driver);
        loginPage = new LoginPage(Hooks.driver);
    }

    public string SessionToken => ordersPage.GetSessionToken() is { Length: > 0 } token
        ? token
        : System.Text.RegularExpressions.Regex.Match(AccountUrl, "customer_token=([^&]+)").Groups[1].Value;

    [Given("the customer is signed in to a new account with one placed iMac order")]
    public void GivenTheCustomerIsSignedInToANewAccountWithOnePlacedIMacOrder()
    {
        RegisterNewAccount();
        PlaceAndNoteIMacOrder(quantity: 1, firstOrder: true);
    }

    [Given("the customer is signed in to a new account with no orders")]
    public void GivenTheCustomerIsSignedInToANewAccountWithNoOrders()
    {
        RegisterNewAccount();
    }

    [Given("the customer is signed in to a new account with two placed iMac orders")]
    public void GivenTheCustomerIsSignedInToANewAccountWithTwoPlacedIMacOrders()
    {
        RegisterNewAccount();
        PlaceAndNoteIMacOrder(quantity: 1, firstOrder: true);
        PlaceAndNoteIMacOrder(quantity: 1, firstOrder: false);
    }

    [Given("the customer is signed in to a new account with one placed order for two iMacs")]
    public void GivenTheCustomerIsSignedInToANewAccountWithOnePlacedOrderForTwoIMacs()
    {
        RegisterNewAccount();
        PlaceAndNoteIMacOrder(quantity: 2, firstOrder: true);
    }

    [Given("a customer account with one placed iMac order exists and is signed out")]
    public void GivenACustomerAccountWithOnePlacedIMacOrderExistsAndIsSignedOut()
    {
        GivenTheCustomerIsSignedInToANewAccountWithOnePlacedIMacOrder();
        loginPage.LogOutByRoute();
    }

    [Given("another new account has placed one iMac order and a new account with no orders is signed in")]
    public void GivenAnotherNewAccountHasPlacedOneIMacOrderAndANewAccountWithNoOrdersIsSignedIn()
    {
        GivenTheCustomerIsSignedInToANewAccountWithOnePlacedIMacOrder();
        OtherAccountOrderId = NotedOrderId;
        NotedOrderIds.Clear();
        loginPage.LogOutByRoute();
        RegisterNewAccount();
    }

    [Given("the customer is on the order history page")]
    public void GivenTheCustomerIsOnTheOrderHistoryPage()
    {
        OpenMyAccount();
        ordersPage.OpenOrderHistoryFromMyAccount();
        Assert.That(ordersPage.IsOnOrderList(), Is.True, $"The order history should be open, got {Hooks.driver.Url}");
    }

    [Given("the customer is on the noted order's details page")]
    public void GivenTheCustomerIsOnTheNotedOrdersDetailsPage()
    {
        GivenTheCustomerIsOnTheOrderHistoryPage();
        ordersPage.OpenOrderFromList(NotedOrderId);
    }

    [Given("the customer has added one \"([^\"]*)\" to the cart")]
    public void GivenTheCustomerHasAddedOneToTheCart(string productName)
    {
        Assert.That(productName, Is.EqualTo(_product), "These scenarios only use iMac");
        cartPage.AddProductToCart(_productId);
        cartPage.OpenCartPage();
        Assert.That(cartPage.GetQuantity(productName), Is.EqualTo("1"), $"The cart should hold one {productName} before \"Buy Again\"");
    }

    [When("the customer opens the order history from the My Account page")]
    public void WhenTheCustomerOpensTheOrderHistoryFromTheMyAccountPage()
    {
        OpenMyAccount();
        ordersPage.OpenOrderHistoryFromMyAccount();
    }

    [When("the customer opens the noted order from its view button")]
    public void WhenTheCustomerOpensTheNotedOrderFromItsViewButton()
    {
        ordersPage.OpenOrderFromList(NotedOrderId);
    }

    [When("user opens \"([^\"]*)\" from the footer")]
    public void WhenUserOpensFromTheFooter(string linkText)
    {
        ordersPage.OpenFooterLink(linkText);
    }

    [When("user opens \"My Orders\" from the header account menu")]
    public void WhenUserOpensMyOrdersFromTheHeaderAccountMenu()
    {
        ordersPage.OpenHeaderMyOrders();
    }

    [When("the customer opens \"Order History\" from the footer and logs in to that account")]
    public void WhenTheCustomerOpensOrderHistoryFromTheFooterAndLogsInToThatAccount()
    {
        ordersPage.OpenFooterLink("Order History");
        Assert.That(loginPage.IsOnLoginPage(), Is.True, $"Signed out, \"Order History\" should open the login page, got {Hooks.driver.Url}");
        loginPage.AttemptLogin(Email, _password);
    }

    [When("the customer clicks \"([^\"]*)\" on the \"([^\"]*)\" line")]
    public void WhenTheCustomerClicksOnTheLine(string control, string productName)
    {
        switch (control)
        {
            case "Buy Again":
                buyAgainNotification = ordersPage.ClickBuyAgain(productName);
                break;
            case "Return Item":
                ordersPage.ClickReturnItem(productName);
                break;
            default:
                throw new ArgumentException($"The order details line has no \"{control}\" control.");
        }
    }

    [When("the customer opens the other account's order details by its address")]
    public void WhenTheCustomerOpensTheOtherAccountsOrderDetailsByItsAddress()
    {
        ordersPage.OpenRoute($"account/order.info&order_id={OtherAccountOrderId}&customer_token={SessionToken}");
    }

    [When("the visitor opens the noted order's details by its address")]
    public void WhenTheVisitorOpensTheNotedOrdersDetailsByItsAddress()
    {
        ordersPage.OpenRoute($"account/order.info&order_id={NotedOrderId}");
    }

    [Then("the order history lists the noted order with \"([^\"]*)\" product, status \"([^\"]*)\" and total \"([^\"]*)\"")]
    public void ThenTheOrderHistoryListsTheNotedOrderWithProductStatusAndTotal(string productCount, string status, string total)
    {
        IList<string> row = NotedRow(NotedOrderId);
        Assert.That(row, Is.EqualTo(new[] { $"#{NotedOrderId}", productCount, status, total, row.ElementAtOrDefault(4) ?? "" }),
            "The order row should read: Order ID, No. of Products, Status, Total (Date Added is checked by TC-08)");
        Assert.That(ordersPage.GetOrderRows(), Has.Count.EqualTo(1), "The new account should have exactly one order");
    }

    [Then("the order details breadcrumb reads \"([^\"]*)\" followed by the noted Order ID")]
    public void ThenTheOrderDetailsBreadcrumbReadsFollowedByTheNotedOrderId(string start)
    {
        Assert.That(ordersPage.GetBreadcrumbText(), Is.EqualTo(start + NotedOrderId), "The order details breadcrumb");
    }

    [Then("the order history shows \"([^\"]*)\" with a \"Continue\" button and no order table")]
    public void ThenTheOrderHistoryShowsWithAContinueButtonAndNoOrderTable(string message)
    {
        Assert.That(ordersPage.IsOnOrderList(), Is.True, $"The order history should be open, got {Hooks.driver.Url}");
        Assert.That(ordersPage.GetContentText(), Does.Contain(message), "The empty order history message");
        Assert.That(ordersPage.IsContinueButtonShown(), Is.True, "The empty order history should offer \"Continue\"");
        Assert.That(ordersPage.IsOrderTableShown(), Is.False, "A customer with no orders should see no order table");
    }

    [Then("the account login page is shown with the returning customer form and no (order|returns) list")]
    public void ThenTheAccountLoginPageIsShownWithTheReturningCustomerFormAndNoList(string listKind)
    {
        Assert.That(loginPage.IsOnLoginPage(), Is.True, $"Signed out, the link should open the login page, got {Hooks.driver.Url}");
        Assert.That(loginPage.IsReturningCustomerSectionShown(), Is.True, "The login page should show the \"Returning Customer\" form");
        Assert.That(ordersPage.IsOrderTableShown(), Is.False, $"No {listKind} list should be shown to a signed-out visitor");
    }

    [Then("the order history lists the noted order and the customer is still signed in")]
    public void ThenTheOrderHistoryListsTheNotedOrderAndTheCustomerIsStillSignedIn()
    {
        string page = ordersPage.GetContentText();
        Assert.That(page, Does.Not.Contain(_invalidTokenWarning),
            $"The customer should stay signed in, but the link signed them out ({Hooks.driver.Url}): same defect as PRAC-111 "
            + "(draft comment BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md)");
        Assert.That(ordersPage.IsOnOrderList(), Is.True,
            $"The order history should open with the customer still signed in, got {Hooks.driver.Url}: same defect as PRAC-111 "
            + "(the header link carries no customer_token; draft comment BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md)");
        Assert.That(ordersPage.GetOrderIds(), Does.Contain($"#{NotedOrderId}"), "The order history should list the customer's order");
    }

    [Then("the order history summary reads \"([^\"]*)\" and no page links are shown")]
    public void ThenTheOrderHistorySummaryReadsAndNoPageLinksAreShown(string summary)
    {
        Assert.That(ordersPage.GetSummaryText(), Is.EqualTo(summary), "The order history summary");
        Assert.That(ordersPage.GetPageLinkCount(), Is.Zero, "A single page of orders should show no page links");
    }

    [Then("the noted order's Date Added is today's date as DD/MM/YYYY")]
    public void ThenTheNotedOrdersDateAddedIsTodaysDateAsDDMMYYYY()
    {
        // The store dates orders in its own time zone; a run around midnight can see yesterday's date.
        Assert.That(NotedRow(NotedOrderId).ElementAtOrDefault(4), Is.EqualTo(DateTime.Now.ToString(_dateFormat)), "The order's Date Added");
    }

    [Then("the order history lists both noted orders with status \"([^\"]*)\" and total \"([^\"]*)\"")]
    public void ThenTheOrderHistoryListsBothNotedOrdersWithStatusAndTotal(string status, string total)
    {
        Assert.That(NotedOrderIds, Has.Count.EqualTo(2), "Two orders should have been noted");
        // The order of the rows is DRAFT-ORDERS-1 Open question 2, so it is not checked (newest first on 2026-12-21).
        Assert.That(ordersPage.GetOrderIds(), Is.EquivalentTo(NotedOrderIds.Select(id => $"#{id}")), "The order history rows");
        foreach (string id in NotedOrderIds)
        {
            IList<string> row = NotedRow(id);
            Assert.That(row.ElementAtOrDefault(2), Is.EqualTo(status), $"Status of order #{id}");
            Assert.That(row.ElementAtOrDefault(3), Is.EqualTo(total), $"Total of order #{id}");
        }
    }

    [Then("the order outcome should be recorded for \"([^\"]*)\" Open question \"([^\"]*)\"")]
    public void ThenTheOrderOutcomeShouldBeRecordedForOpenQuestion(string story, string question)
    {
        string observed = (story, question) switch
        {
            ("DRAFT-ORDERS-1", "1") => $"after logging in from Order History the customer landed on {Hooks.driver.Url}",
            ("DRAFT-ORDERS-2", "2") => DescribeCartAfterBuyAgain(),
            _ => throw new ArgumentException($"No open question {question} is parked for {story} in orders.feature."),
        };

        // TODO(DRAFT-ORDERS Open question): assert the agreed behaviour once the team answers it.
        Assert.Ignore($"{story} Open question {question} is not agreed yet; observed: {observed}");
    }

    [Then("the order details list \"([^\"]*)\" at quantity \"([^\"]*)\" with price \"([^\"]*)\" and total \"([^\"]*)\"")]
    public void ThenTheOrderDetailsListAtQuantityWithPriceAndTotal(string productName, string quantity, string price, string total)
    {
        Assert.That(ordersPage.GetProductLine(productName), Is.EqualTo(new[] { productName, quantity, price, total }),
            "The order details product line: name, Quantity, Price, Total");
    }

    [Then("the order details line \"([^\"]*)\" shows \"([^\"]*)\"")]
    public void ThenTheOrderDetailsLineShows(string productName, string text)
    {
        Assert.That(ordersPage.GetProductModelLine(productName), Is.EqualTo(text), $"The \"{productName}\" line's model");
    }

    [Then("the order details totals read")]
    public void ThenTheOrderDetailsTotalsRead(Table table)
    {
        // Eco Tax $4.00 (the cart showed $2.00) is DRAFT-ORDERS-2 Open question 1; TC-02 expects the values as written.
        Assert.Multiple(() =>
        {
            foreach (TableRow row in table.Rows)
            {
                Assert.That(ordersPage.GetTotal(row["Label"]), Is.EqualTo(row["Amount"]), $"The \"{row["Label"]}\" total");
            }
        });
    }

    [Then("the order details page shows \"([^\"]*)\"")]
    public void ThenTheOrderDetailsPageShows(string message)
    {
        Assert.That(buyAgainNotification, Is.EqualTo(message), "The notification after \"Buy Again\"");
    }

    [Then("the cart page lists only \"([^\"]*)\" at quantity \"([^\"]*)\" with a Total of \"([^\"]*)\"")]
    public void ThenTheCartPageListsOnlyAtQuantityWithATotalOf(string productName, string quantity, string total)
    {
        cartPage.OpenCartPage();
        Assert.That(cartPage.GetLineCount(), Is.EqualTo(1), "The cart should have one line");
        Assert.That(cartPage.GetQuantity(productName), Is.EqualTo(quantity), $"The {productName} quantity in the cart");
        Assert.That(cartPage.GetTotal("Total"), Is.EqualTo(total), "The cart Total");
    }

    [Then("the order details \"([^\"]*)\" box reads \"([^\"]*)\"")]
    public void ThenTheOrderDetailsBoxReads(string heading, string text)
    {
        Assert.That(ordersPage.GetDetailsBoxText(heading), Is.EqualTo(text), $"The order details \"{heading}\" box (lines joined by \" / \")");
    }

    [Then("the order details \"([^\"]*)\" box shows the noted Order ID without \"#\"")]
    public void ThenTheOrderDetailsBoxShowsTheNotedOrderIdWithout(string heading)
    {
        Assert.That(ordersPage.GetDetailsBoxText(heading), Is.EqualTo(NotedOrderId), $"The order details \"{heading}\" box");
    }

    [Then("the order status history has the columns \"([^\"]*)\" and one row dated today with an empty comment and status \"([^\"]*)\"")]
    public void ThenTheOrderStatusHistoryHasTheColumnsAndOneRowDatedTodayWithAnEmptyCommentAndStatus(string columns, string status)
    {
        Assert.That(ordersPage.GetHistoryColumns(), Is.EqualTo(columns.Split(" / ")), "The status history columns");
        Assert.That(ordersPage.GetHistoryRows(), Is.EqualTo(new[] { new[] { DateTime.Now.ToString(_dateFormat), "", status } }),
            "The new order's status history: one row with today's date, an empty comment and the status");
    }

    [Then("none of the other account's order details are shown")]
    public void ThenNoneOfTheOtherAccountsOrderDetailsAreShown()
    {
        // The exact message is DRAFT-ORDERS-2 Open question 3, so only the absence of the order is checked.
        string page = ordersPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(page, Does.Not.Contain(_address), "The other account's shipping address must not show");
            Assert.That(page, Does.Not.Contain(_product), "The other account's products must not show");
            Assert.That(page, Does.Not.Contain("$178.00"), "The other account's totals must not show");
        });
    }

    [Then("the account login page is shown without the order's details")]
    public void ThenTheAccountLoginPageIsShownWithoutTheOrdersDetails()
    {
        Assert.That(loginPage.IsOnLoginPage(), Is.True, $"Signed out, the order details address should open the login page, got {Hooks.driver.Url}");
        string page = ordersPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(page, Does.Not.Contain(_address), "The order's shipping address must not show");
            Assert.That(page, Does.Not.Contain(_product), "The order's products must not show");
            Assert.That(page, Does.Not.Contain("$178.00"), "The order's totals must not show");
        });
    }

    // Opens My Account again with its customer_token (the header and footer account links would sign the customer out).
    public void OpenMyAccount()
    {
        if (!Hooks.driver.Url.Contains("route=account/account"))
        {
            ordersPage.OpenUrl(AccountUrl);
        }
    }

    private void RegisterNewAccount()
    {
        Email = $"qa.orders.{Guid.NewGuid():N}@example.com";
        registerPage.NavigateToRegisterPage();
        registerPage.Register(_firstName, _lastName, Email, _password);
        registerPage.ContinueToMyAccount();
        AccountUrl = Hooks.driver.Url;
    }

    // Places one order for iMac and notes its Order ID from the order details, then returns to My Account.
    private void PlaceAndNoteIMacOrder(int quantity, bool firstOrder)
    {
        cartPage.AddProductToCart(_productId);
        if (quantity != 1)
        {
            cartPage.NavigateToCart();
            cartPage.ChangeQuantity(_product, quantity.ToString());
            Assert.That(cartPage.GetQuantity(_product), Is.EqualTo(quantity.ToString()), "The cart quantity before checkout");
        }

        checkoutPage.NavigateToCheckoutPage();
        if (firstOrder)
        {
            // A second order's checkout preselects the saved address (verified 2026-12-21).
            checkoutPage.FillShippingAddress(_firstName, _lastName, _address, _city, _postcode, _country, _region);
            Assert.That(checkoutPage.SubmitShippingAddress(), Does.Contain(_shippingAddressSaved), "Saving the shipping address");
        }

        checkoutPage.ChooseFlatRateShipping();
        checkoutPage.ChooseCashOnDeliveryPayment();
        checkoutPage.ConfirmOrder();
        Assert.That(checkoutPage.GetContentText(), Does.Contain(_orderPlaced), "The order should be placed");
        checkoutPage.OpenAccountFromOrderConfirmation();
        AccountUrl = Hooks.driver.Url;

        ordersPage.OpenOrderHistoryFromMyAccount();
        string newRow = ordersPage.GetOrderIds().Select(id => id.TrimStart('#')).FirstOrDefault(id => !NotedOrderIds.Contains(id))
            ?? throw new InvalidOperationException("The new order is not in the order history.");
        ordersPage.OpenOrderFromList(newRow);
        NotedOrderIds.Add(ordersPage.GetOrderIdFromDetails());
        ordersPage.OpenUrl(AccountUrl);
    }

    private IList<string> NotedRow(string orderId)
    {
        IList<string> row = ordersPage.GetOrderRows().FirstOrDefault(cells => cells.FirstOrDefault() == $"#{orderId}")
            ?? new List<string>();
        Assert.That(row, Is.Not.Empty, $"The order history should list order #{orderId} - it reads: {ordersPage.GetContentText()}");
        return row;
    }

    private string DescribeCartAfterBuyAgain()
    {
        cartPage.OpenCartPage();
        return $"\"Buy Again\" said \"{buyAgainNotification}\"; the cart now holds {_product} at quantity "
            + $"\"{cartPage.GetQuantity(_product)}\" with Total \"{cartPage.GetTotal("Total")}\"";
    }
}
