using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// DRAFT-ORDERS-3 (return from an order), DRAFT-ORDERS-4 (guest return form) and DRAFT-ORDERS-5 (returns list):
// Features/returns.feature, TestCases/DRAFT-ORDERS-3/4/5-test-cases.md. The stories are drafts
// (Backlog/DRAFT-ORDERS-backlog.md) and not in Jira yet.
// Test data (made up): signed-in returns use the OrdersSteps account and iMac order (ordersSteps.cs), injected
// below; the guest form uses the "form-check details": Order ID 999999999, "Qa" "Guest",
// qa.guest.return@example.com, iMac / Product 14, Quantity 1, reason Dead On Arrival. Every accepted form creates a
// real return request on the demo store.
// The returns list is opened by its address with the session's customer_token: no link reaches it while signed in
// (footer "Returns" signs the customer out, PRAC-111; no My Account link, draft BugReports/DRAFT-ORDERS/BUG-02),
// and the direct address works (verified 2026-12-21).
[Binding]
public class ReturnsSteps
{
    private const string _guestOrderId = "999999999";
    private const string _guestFirstName = "Qa";
    private const string _guestLastName = "Guest";
    private const string _guestEmail = "qa.guest.return@example.com";
    private const string _product = "iMac";
    private const string _productCode = "Product 14";
    private const string _quantity = "1";
    private const string _defaultReason = "Dead On Arrival";
    private const string _thankYouText = "Thank you for submitting your return request.";
    private const string _invalidTokenWarning = "Warning: Invalid token session. Please login again!";
    private const string _threeSpaces = "   ";

    private readonly OrdersSteps orders;
    private readonly ReturnsPage returnsPage;
    private readonly LoginPage loginPage;

    // The other account's return and order, which must stay hidden from the signed-in account (DRAFT-ORDERS-5 TC-05).
    private string otherReturnId = "";
    private string otherOrderId = "";
    private string myAccountReturnLinks = "";

    public ReturnsSteps(OrdersSteps orders)
    {
        this.orders = orders;
        returnsPage = new ReturnsPage(Hooks.driver);
        loginPage = new LoginPage(Hooks.driver);
    }

    [Given("the customer has opened the return form with \"Return Item\" from the noted order")]
    public void GivenTheCustomerHasOpenedTheReturnFormWithReturnItemFromTheNotedOrder()
    {
        orders.GivenTheCustomerIsOnTheNotedOrdersDetailsPage();
        orders.WhenTheCustomerClicksOnTheLine("Return Item", _product);
        Assert.That(returnsPage.IsReturnFormShown(), Is.True, $"\"Return Item\" should open the return form, got {Hooks.driver.Url}");
    }

    [Given("a guest knows the Order ID of their order for one iMac")]
    public void GivenAGuestKnowsTheOrderIdOfTheirOrderForOneIMac()
    {
        // TODO(DRAFT-ORDERS-4 Open question 5): place a guest order and read its Order ID once the team says where a
        // guest finds it (the guest order confirmation shows no Order ID).
        Assert.Ignore("DRAFT-ORDERS-4 Open question 5: how a guest learns the Order ID of their order is not agreed.");
    }

    [Given("the customer is signed in to a new account that has submitted one return for its iMac order")]
    public void GivenTheCustomerIsSignedInToANewAccountThatHasSubmittedOneReturnForItsIMacOrder()
    {
        orders.GivenTheCustomerIsSignedInToANewAccountWithOnePlacedIMacOrder();
        GivenTheCustomerHasOpenedTheReturnFormWithReturnItemFromTheNotedOrder();
        returnsPage.ChooseReason(_defaultReason);
        returnsPage.Submit();
        Assert.That(returnsPage.IsThankYouPageShown(), Is.True,
            () => $"The return request should be accepted - the page reads: {returnsPage.GetContentText()}");
        orders.OpenMyAccount();
    }

    [Given("another new account has submitted one return and a new account with no returns is signed in")]
    public void GivenAnotherNewAccountHasSubmittedOneReturnAndANewAccountWithNoReturnsIsSignedIn()
    {
        GivenTheCustomerIsSignedInToANewAccountThatHasSubmittedOneReturnForItsIMacOrder();
        returnsPage.OpenReturnsList(orders.SessionToken);
        IList<string> row = returnsPage.GetListRows().FirstOrDefault()
            ?? throw new InvalidOperationException($"The other account's return is not listed - the page reads: {returnsPage.GetContentText()}");
        otherReturnId = row[0].TrimStart('#');
        otherOrderId = orders.NotedOrderId;
        loginPage.LogOutByRoute();
        orders.GivenTheCustomerIsSignedInToANewAccountWithNoOrders();
    }

    [Given("the customer is on the returns list")]
    public void GivenTheCustomerIsOnTheReturnsList()
    {
        returnsPage.OpenReturnsList(orders.SessionToken);
        Assert.That(returnsPage.IsOnReturnsList(), Is.True, $"The returns list should be open, got {Hooks.driver.Url}");
    }

    [When("the customer submits the return form with reason \"([^\"]*)\", \"Product is opened\" set to \"([^\"]*)\" and the details \"([^\"]*)\"")]
    public void WhenTheCustomerSubmitsTheReturnFormWithReasonProductIsOpenedSetToAndTheDetails(string reason, string opened, string details)
    {
        returnsPage.ChooseReason(reason);
        returnsPage.ChooseProductOpened(opened);
        returnsPage.EnterDetails(details);
        returnsPage.Submit();
    }

    [When("the customer submits the return form without choosing a reason")]
    public void WhenTheCustomerSubmitsTheReturnFormWithoutChoosingAReason()
    {
        Assert.That(returnsPage.IsAnyReasonSelected(), Is.False, "No reason should be chosen before submitting");
        returnsPage.Submit();
    }

    [When("the customer clears the first name and submits the return form with reason \"([^\"]*)\"")]
    public void WhenTheCustomerClearsTheFirstNameAndSubmitsTheReturnFormWithReason(string reason)
    {
        returnsPage.SetField("First Name", "");
        returnsPage.ChooseReason(reason);
        returnsPage.Submit();
    }

    [When("the customer submits the return form with reason \"([^\"]*)\" and the details \"([^\"]*)\"")]
    public void WhenTheCustomerSubmitsTheReturnFormWithReasonAndTheDetails(string reason, string details)
    {
        returnsPage.ChooseReason(reason);
        returnsPage.EnterDetails(details);
        returnsPage.Submit();
    }

    [When("the customer submits the return form with reason \"([^\"]*)\" and no details")]
    public void WhenTheCustomerSubmitsTheReturnFormWithReasonAndNoDetails(string reason)
    {
        returnsPage.ChooseReason(reason);
        Assert.That(returnsPage.GetDetails(), Is.Empty, "\"Faulty or other details\" should be empty");
        returnsPage.SubmitWithoutAssumingTheOutcome();
    }

    [When("the customer submits the return form with quantity \"([^\"]*)\" and reason \"([^\"]*)\"")]
    public void WhenTheCustomerSubmitsTheReturnFormWithQuantityAndReason(string quantity, string reason)
    {
        returnsPage.SetField("Quantity", quantity);
        returnsPage.ChooseReason(reason);
        returnsPage.SubmitWithoutAssumingTheOutcome();
    }

    [When("the visitor submits the return form with the valid guest return details")]
    public void WhenTheVisitorSubmitsTheReturnFormWithTheValidGuestReturnDetails()
    {
        // Reached only once Open question 5 is answered: the Given then supplies the guest order's ID and e-mail.
        FillFormCheckDetails();
        returnsPage.Submit();
    }

    [When("the visitor opens the return form by its address")]
    public void WhenTheVisitorOpensTheReturnFormByItsAddress()
    {
        returnsPage.OpenReturnForm();
    }

    [When("the visitor submits the empty return form")]
    public void WhenTheVisitorSubmitsTheEmptyReturnForm()
    {
        returnsPage.OpenReturnForm();
        // Quantity starts at "1"; the empty-form case leaves it as it is.
        returnsPage.Submit();
    }

    [When("the visitor submits the return form with the form-check details")]
    public void WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetails()
    {
        FillFormCheckDetails();
        returnsPage.Submit();
    }

    [When("the visitor submits the return form with the form-check details and \"([^\"]*)\" set to \"([^\"]*)\"")]
    public void WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetailsAndSetTo(string field, string value)
    {
        FillFormCheckDetails();
        returnsPage.SetField(field, value);
        returnsPage.SubmitWithoutAssumingTheOutcome();
    }

    [When("the visitor submits the return form with the form-check details and \"([^\"]*)\" set to \"([^\"]*)\" followed by (\\d+) \"x\"")]
    public void WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetailsAndSetToFollowedByX(string field, string start, int count)
    {
        WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetailsAndSetTo(field, start + new string('x', count));
    }

    [When("the visitor submits the return form with the form-check details and three spaces in \"([^\"]*)\"")]
    public void WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetailsAndThreeSpacesIn(string field)
    {
        WhenTheVisitorSubmitsTheReturnFormWithTheFormCheckDetailsAndSetTo(field, _threeSpaces);
    }

    [When("the customer looks through the My Account page for a link to their returns")]
    public void WhenTheCustomerLooksThroughTheMyAccountPageForALinkToTheirReturns()
    {
        orders.OpenMyAccount();
        myAccountReturnLinks = returnsPage.DescribeReturnsListLinksWithSessionToken();
    }

    [When("the customer opens the returns list by its address")]
    public void WhenTheCustomerOpensTheReturnsListByItsAddress()
    {
        returnsPage.OpenReturnsList(orders.SessionToken);
    }

    [When("the customer opens the other account's return details by its address")]
    public void WhenTheCustomerOpensTheOtherAccountsReturnDetailsByItsAddress()
    {
        returnsPage.OpenReturnDetails(otherReturnId, orders.SessionToken);
    }

    [When("the customer opens the return from its view button")]
    public void WhenTheCustomerOpensTheReturnFromItsViewButton()
    {
        returnsPage.OpenFirstReturnFromList();
    }

    [Then("the returns page shows \"([^\"]*)\"")]
    public void ThenTheReturnsPageShows(string text)
    {
        Assert.That(returnsPage.GetContentText(), Does.Contain(text),
            () => $"The returns page should show the text - the form messages were: {string.Join(" | ", returnsPage.GetShownErrors())}");
    }

    [Then("the return form is prefilled with the noted Order ID, today's order date, \"([^\"]*)\", \"([^\"]*)\" and the account's e-mail address")]
    public void ThenTheReturnFormIsPrefilledWithTheNotedOrderIdTodaysOrderDateAndTheAccountsEMailAddress(string firstName, string lastName)
    {
        Assert.Multiple(() =>
        {
            Assert.That(returnsPage.GetFieldValue("Order ID"), Is.EqualTo(orders.NotedOrderId), "Order ID");
            // The date input holds yyyy-MM-dd; the browser shows it month first (12/21/2026).
            Assert.That(returnsPage.GetOrderDateValue(), Is.EqualTo(DateTime.Now.ToString("yyyy-MM-dd")), "Order Date");
            Assert.That(returnsPage.GetFieldValue("First Name"), Is.EqualTo(firstName), "First Name");
            Assert.That(returnsPage.GetFieldValue("Last Name"), Is.EqualTo(lastName), "Last Name");
            Assert.That(returnsPage.GetFieldValue("E-Mail"), Is.EqualTo(orders.Email), "E-Mail");
        });
    }

    [Then("the return form shows \"([^\"]*)\" under \"([^\"]*)\"")]
    public void ThenTheReturnFormShowsUnder(string message, string field)
    {
        Assert.That(returnsPage.GetErrorUnder(field), Is.EqualTo(message),
            () => $"The message under \"{field}\" - the page reads: {returnsPage.GetContentText()}"
                + (returnsPage.IsThankYouPageShown() && field is "Product Name" or "Product Code"
                    ? " (a too-short product name or code is accepted: draft BugReports/DRAFT-ORDERS/BUG-03)" : ""));
    }

    [Then("the return form stays open without a thank-you message")]
    public void ThenTheReturnFormStaysOpenWithoutAThankYouMessage()
    {
        Assert.That(returnsPage.IsThankYouPageShown(), Is.False, "The return request should not be accepted");
        Assert.That(returnsPage.IsReturnFormShown(), Is.True, $"The return form should stay open, got {Hooks.driver.Url}");
    }

    [Then("the return outcome should be recorded for \"([^\"]*)\" Open question \"([^\"]*)\"")]
    public void ThenTheReturnOutcomeShouldBeRecordedForOpenQuestion(string story, string question)
    {
        string observed = (story, question) switch
        {
            ("DRAFT-ORDERS-3", "1") => $"Product Name \"{returnsPage.GetFieldValue("Product Name")}\", Product Code "
                + $"\"{returnsPage.GetFieldValue("Product Code")}\", Quantity \"{returnsPage.GetFieldValue("Quantity")}\"",
            ("DRAFT-ORDERS-4", "2") => $"the footer \"Returns\" link opened {Hooks.driver.Url}",
            _ => DescribeSubmitOutcome(),
        };

        // TODO(DRAFT-ORDERS Open question): assert the agreed behaviour once the team answers it.
        Assert.Ignore($"{story} Open question {question} is not agreed yet; observed: {observed}");
    }

    [Then("\"Product is opened\" shows \"Yes\" selected and \"No\" not selected")]
    public void ThenProductIsOpenedShowsYesSelectedAndNoNotSelected()
    {
        // Whether "Yes" should be the default is DRAFT-ORDERS-3 Open question 2; the case checks today's behaviour.
        Assert.That(returnsPage.IsProductOpenedSelected("Yes"), Is.True, "\"Yes\" should be selected for \"Product is opened\"");
        Assert.That(returnsPage.IsProductOpenedSelected("No"), Is.False, "\"No\" should not be selected for \"Product is opened\"");
    }

    [Then("the return form shows \"([^\"]*)\" and all its fields")]
    public void ThenTheReturnFormShowsAndAllItsFields(string intro)
    {
        Assert.That(returnsPage.GetContentText(), Does.Contain(intro), "The return form's introduction");
        Assert.That(returnsPage.GetMissingFields(), Is.Empty, "Fields missing from the return form");
    }

    [Then("every text field of the return form is empty except Quantity \"([^\"]*)\"")]
    public void ThenEveryTextFieldOfTheReturnFormIsEmptyExceptQuantity(string quantity)
    {
        Assert.Multiple(() =>
        {
            foreach (string field in ReturnsPage.TextFields)
            {
                Assert.That(returnsPage.GetFieldValue(field), Is.EqualTo(field == "Quantity" ? quantity : ""), $"\"{field}\" on the empty form");
            }

            Assert.That(returnsPage.GetOrderDateValue(), Is.Empty, "\"Order Date\" on the empty form");
            Assert.That(returnsPage.IsAnyReasonSelected(), Is.False, "No Reason for Return should be chosen on the empty form");
        });
    }

    [Then("the return form shows these messages")]
    public void ThenTheReturnFormShowsTheseMessages(Table table)
    {
        Assert.Multiple(() =>
        {
            foreach (TableRow row in table.Rows)
            {
                Assert.That(returnsPage.GetErrorUnder(row["Field"]), Is.EqualTo(row["Message"]), $"The message under \"{row["Field"]}\"");
            }
        });
    }

    [Then("the return form shows no message under \"([^\"]*)\"")]
    public void ThenTheReturnFormShowsNoMessageUnder(string field)
    {
        Assert.That(returnsPage.GetErrorUnder(field), Is.Empty,
            () => $"No message should show under \"{field}\" - the form shows: {string.Join(" | ", returnsPage.GetShownErrors())}");
    }

    [Then("the returns list is shown and the customer is still signed in")]
    public void ThenTheReturnsListIsShownAndTheCustomerIsStillSignedIn()
    {
        Assert.That(returnsPage.GetContentText(), Does.Not.Contain(_invalidTokenWarning),
            $"The customer should stay signed in, but the footer \"Returns\" link signed them out ({Hooks.driver.Url}): same defect as "
            + "PRAC-111 (draft comment BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md)");
        Assert.That(returnsPage.IsOnReturnsList(), Is.True,
            $"The returns list should open with the customer still signed in, got {Hooks.driver.Url}: same defect as PRAC-111 "
            + "(the footer link carries no customer_token; draft comment BugReports/DRAFT-ORDERS/PRAC-111-comment-footer-returns-link.md)");
    }

    [Then("the My Account page offers a link to the customer's returns list that keeps the session")]
    public void ThenTheMyAccountPageOffersALinkToTheCustomersReturnsListThatKeepsTheSession()
    {
        // The link's wording and place are DRAFT-ORDERS-5 Open question 1, so any link that keeps the session counts.
        Assert.That(myAccountReturnLinks, Is.Not.Empty,
            "My Account should offer a link to the returns list with the customer_token, but has none "
            + "(draft BugReports/DRAFT-ORDERS/BUG-02-my-account-has-no-returns-link.md)");
    }

    [Then("the returns list shows one return with a return ID, a status, today's date and the noted Order ID")]
    public void ThenTheReturnsListShowsOneReturnWithAReturnIdAStatusTodaysDateAndTheNotedOrderId()
    {
        IList<IList<string>> rows = returnsPage.GetListRows();
        Assert.That(rows, Has.Count.EqualTo(1), () => $"The returns list should have one row - it reads: {returnsPage.GetContentText()}");
        IList<string> row = rows[0];
        Assert.Multiple(() =>
        {
            Assert.That(row[0], Does.Match(@"^#\d+$"), "Return ID");
            // The status a new return should have is DRAFT-ORDERS-5 Open question 2 ("Awaiting Products" on 2026-12-21).
            Assert.That(row[1], Is.Not.Empty, "Status");
            Assert.That(row[2], Is.EqualTo(DateTime.Now.ToString("dd/MM/yyyy")), "Date Added");
            Assert.That(row[3], Is.EqualTo(orders.NotedOrderId), "Order ID");
        });
    }

    [Then("none of the other account's return details are shown")]
    public void ThenNoneOfTheOtherAccountsReturnDetailsAreShown()
    {
        // Both accounts are named "Qa Orders", so the name cannot tell them apart; the order, product and reason can.
        string page = returnsPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(page, Does.Not.Contain(otherOrderId), "The other account's Order ID must not show");
            Assert.That(page, Does.Not.Contain(_product), "The other account's product must not show");
            Assert.That(page, Does.Not.Contain(_defaultReason), "The other account's reason must not show");
        });
    }

    [Then("the returns list shows an empty message and no return rows")]
    public void ThenTheReturnsListShowsAnEmptyMessageAndNoReturnRows()
    {
        Assert.That(returnsPage.IsOnReturnsList(), Is.True, $"The returns list should be open, got {Hooks.driver.Url}");
        Assert.That(returnsPage.GetListRows(), Is.Empty, "A customer with no returns should see no return rows");
        // The exact text is DRAFT-ORDERS-5 Open question 3 ("You have not made any previous returns!" on 2026-12-21).
        Assert.That(returnsPage.GetEmptyListMessage(), Is.Not.Empty, "The empty returns list should show a message");
    }

    [Then("the return details show the product \"([^\"]*)\", the reason \"([^\"]*)\" and the noted Order ID")]
    public void ThenTheReturnDetailsShowTheProductTheReasonAndTheNotedOrderId(string productName, string reason)
    {
        string page = returnsPage.GetContentText();
        Assert.Multiple(() =>
        {
            Assert.That(page, Does.Contain(productName), "The returned product");
            Assert.That(page, Does.Contain(reason), "The reason for return");
            Assert.That(page, Does.Contain($"Order ID {orders.NotedOrderId}"), "The return's Order ID");
        });
    }

    private void FillFormCheckDetails()
    {
        returnsPage.OpenReturnForm();
        returnsPage.SetField("Order ID", _guestOrderId);
        returnsPage.SetField("First Name", _guestFirstName);
        returnsPage.SetField("Last Name", _guestLastName);
        returnsPage.SetField("E-Mail", _guestEmail);
        returnsPage.SetField("Product Name", _product);
        returnsPage.SetField("Product Code", _productCode);
        returnsPage.SetField("Quantity", _quantity);
        returnsPage.ChooseReason(_defaultReason);
    }

    private string DescribeSubmitOutcome()
    {
        return returnsPage.IsThankYouPageShown()
            ? $"the return request was accepted (\"{_thankYouText}\")"
            : $"the form stayed open with: {string.Join(" | ", returnsPage.GetShownErrors())}";
    }
}
