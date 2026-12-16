using System.Text.RegularExpressions;
using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-22 - Compare Products Side by Side (TestCases/PRAC-22-test-cases.md). Products: MacBook (43),
// MacBook Air (44), MacBook Pro (45), Sony VAIO (46), Canon EOS 5D (30); listing "Laptops" (path=18).
// TC-19 registers a fresh made-up account qa.compare.<guid>@example.com / Test@12345 (Qa Compare).
[Binding]
public class CompareSteps
{
    private const string _emptyListMessage = "You have not chosen any products to compare.";
    // Since the 2026-12 redesign "Continue" links here, without "index.php" (TC-02 revision).
    private const string _homePageRoute = "?route=common/home&language=en-gb";
    // TC-19 test data (revision 2026-12-16): made-up names, a password and a unique address per run.
    private const string _customerFirstName = "Qa";
    private const string _customerLastName = "Compare";
    private const string _customerPassword = "Test@12345";
    private readonly string _customerEmail = $"qa.compare.{Guid.NewGuid():N}@example.com";
    HomePage homePage;
    ComparePage comparePage;
    ProductListingPage productListingPage;
    ProductOptionsPage productOptionsPage;
    // The confirmation toast fades ten seconds after the addition that raised it, and every
    // scenario that asserts on it opens the compare page first, so the text is kept here
    // rather than read back from a page that has moved on.
    private string _lastCompareNotification = string.Empty;
    // Every confirmation in the order the additions were made, so a scenario can assert on the
    // count reported after a given addition (TC-03, TC-09) as well as on the last one.
    private readonly List<string> _compareNotifications = new();

    [When("user opens the compare page")]
    public void UserOpensTheComparePage()
    {
        comparePage = new ComparePage(Hooks.driver);

        // The test cases open the compare page by its URL (index.php?route=product/compare). The
        // two scenarios that test the header Compare icon itself use the step below, which keeps
        // failing fast while PRAC-104 is open.
        comparePage.NavigateToComparePage();
    }

    [Given("a customer account for the compare list is registered and signed out")]
    public void ACustomerAccountForTheCompareListIsRegisteredAndSignedOut()
    {
        var registerPage = new RegisterPage(Hooks.driver);

        registerPage.NavigateToRegisterPage();
        registerPage.Register(_customerFirstName, _customerLastName, _customerEmail, _customerPassword);
        // Registering signs the new customer in; TC-19 starts the comparison as a guest.
        registerPage.LogOut();
    }

    [When("user opens the product page of \"(.*)\"")]
    public void UserOpensTheProductPageOf(string productName)
    {
        comparePage = new ComparePage(Hooks.driver);

        // TC-14, TC-15: ProductOptionsPage maps only MacBook and MacBook Air to a product id, so the
        // compare area opens the other product pages through its own verified map.
        comparePage.NavigateToProductPage(productName);
    }

    [When("user opens the compare page from the compare confirmation button")]
    public void UserOpensTheComparePageFromTheCompareConfirmationButton()
    {
        comparePage = new ComparePage(Hooks.driver);
        comparePage.OpenFromCompareNotification();
    }

    [When("user opens the compare page from the Mega-nav \"(.*)\" menu")]
    public void UserOpensTheComparePageFromTheMegaNavMenu(string menuName)
    {
        comparePage = new ComparePage(Hooks.driver);
        comparePage.OpenFromMegaNav(menuName);
    }

    [When("user logs in with the customer account for the compare list")]
    public void UserLogsInWithTheCustomerAccountForTheCompareList()
    {
        var loginPage = new LoginPage(Hooks.driver);

        loginPage.NavigateToLoginPage();
        loginPage.Login(_customerEmail, _customerPassword);
        // Login returns on the account page or on an error, so the URL tells which one it was.
        Assert.That(Hooks.driver.Url, Does.Contain("route=account/account"),
            "the TC-19 customer could not log in, so the guest list after login cannot be recorded");
    }

    [When("user opens the compare page from the header Compare icon")]
    public void UserOpensTheComparePageFromTheHeaderCompareIcon()
    {
        homePage = new HomePage(Hooks.driver);
        comparePage = new ComparePage(Hooks.driver);

        // Throws NoSuchElementException naming PRAC-104 while the header has no Compare icon, so
        // the scenario is reported as broken on the filed bug rather than as an assertion failure.
        homePage.ClickOnCompareButton();
        comparePage.WaitUntilLoaded();
    }

    [When("user clicks continue on the compare page")]
    public void UserClicksContinueOnTheComparePage()
    {
        comparePage.ClickContinueButton();
    }

    [When("user adds \"(.*)\" to compare from the product listing")]
    public void UserAddsToCompareFromTheProductListing(string productName)
    {
        productListingPage = new ProductListingPage(Hooks.driver);

        productListingPage.AddProductToCompare(productName);
        RecordCompareNotification(productListingPage.GetCompareNotificationText(productName));
    }

    [When("user adds the product to compare from its product page")]
    public void UserAddsTheProductToCompareFromItsProductPage()
    {
        productOptionsPage = new ProductOptionsPage(Hooks.driver);

        productOptionsPage.AddProductToCompare();
        RecordCompareNotification(productOptionsPage.GetCompareNotificationText());
    }

    [When("user opens the store homepage")]
    public void UserOpensTheStoreHomepage()
    {
        homePage = new HomePage(Hooks.driver);
        homePage.NavigateToHomePage();
    }

    [When("user refreshes the compare page")]
    public void UserRefreshesTheComparePage()
    {
        comparePage.RefreshPage();
    }

    [When("user removes \"(.*)\" from the comparison table")]
    public void UserRemovesFromTheComparisonTable(string productName)
    {
        comparePage.RemoveProduct(productName);
    }

    [Then("the compare page should show the no products to compare message")]
    public void TheComparePageShouldShowTheNoProductsToCompareMessage()
    {
        Assert.That(comparePage.GetEmptyListMessageText(), Does.Contain(_emptyListMessage));
    }

    [Then("the compare page should offer a continue button")]
    public void TheComparePageShouldOfferAContinueButton()
    {
        Assert.That(comparePage.IsContinueButtonShown(), Is.True,
            "the empty compare page offers no continue button back to the homepage");
    }

    [Then("the compare page should not show the no products to compare message")]
    public void TheComparePageShouldNotShowTheNoProductsToCompareMessage()
    {
        Assert.That(comparePage.IsEmptyListMessageShown(), Is.False,
            "the compare page claims nothing has been chosen even though products were added");
    }

    [Then("user should be taken to the store homepage")]
    public void UserShouldBeTakenToTheStoreHomepage()
    {
        Assert.That(Hooks.driver.Url, Does.Contain(_homePageRoute));
    }

    [Then("the compare confirmation should read \"(.*)\"")]
    public void TheCompareConfirmationShouldRead(string expectedMessage)
    {
        Assert.That(_lastCompareNotification, Does.Contain(expectedMessage));
    }

    [Then("the compare confirmation should report \"(.*)\"")]
    public void TheCompareConfirmationShouldReport(string expectedCount)
    {
        // Resolves the "header Compare count" AC-02 names: verified live 2026-09-11 the header
        // holds a Compare icon with no count on it (since the 2026-12 redesign no icon at all -
        // PRAC-104), and the confirmation toast in "#notification-box-top" is the only place the
        // store reports how many products are being compared. See Open question 1 in
        // TestCases/PRAC-22-test-cases.md.
        Assert.That(_lastCompareNotification, Does.Contain(expectedCount),
            $"the compare confirmation did not report \"{expectedCount}\" - it read: {_lastCompareNotification}");
    }

    [Then("the compare confirmation after addition \"([^\"]*)\" should read \"(.*)\"")]
    public void TheCompareConfirmationAfterAdditionShouldRead(int additionNumber, string expectedMessage)
    {
        Assert.That(GetCompareNotification(additionNumber), Does.Contain(expectedMessage));
    }

    [Then("the compare confirmation after addition \"([^\"]*)\" should report \"(.*)\"")]
    public void TheCompareConfirmationAfterAdditionShouldReport(int additionNumber, string expectedCount)
    {
        // The count is read from the toast, not the header - see Open question 1.
        string notification = GetCompareNotification(additionNumber);

        Assert.That(notification, Does.Contain(expectedCount),
            $"the confirmation for addition {additionNumber} did not report \"{expectedCount}\" - it read: {notification}");
    }

    [Then("the comparison table should be headed \"(.*)\"")]
    public void TheComparisonTableShouldBeHeaded(string expectedHeader)
    {
        Assert.That(comparePage.GetTableHeaderText(), Does.Contain(expectedHeader));
    }

    [Then("the comparison table should list only \"(.*)\"")]
    public void TheComparisonTableShouldListOnly(string expectedProducts)
    {
        string[] expected = expectedProducts.Split(", ");

        Assert.That(comparePage.GetComparedProductNames(), Is.EquivalentTo(expected),
            $"the comparison table should hold exactly these product columns: {expectedProducts}");
    }

    [Then("the \"(.*)\" row should show a star strip and \"(.*)\" for every product")]
    public void TheRowShouldShowAStarStripAndForEveryProduct(string rowLabel, string expectedText)
    {
        IList<string> productNames = comparePage.GetComparedProductNames();
        IList<string> values = comparePage.GetAttributeValues(rowLabel);
        IList<bool> starStrips = comparePage.GetRowStarStripFlags(rowLabel);

        Assert.Multiple(() =>
        {
            for (int i = 0; i < productNames.Count; i++)
            {
                Assert.That(starStrips[i], Is.True, $"the \"{rowLabel}\" row shows no star strip for \"{productNames[i]}\"");
                Assert.That(values[i], Does.Contain(expectedText), $"the \"{rowLabel}\" row for \"{productNames[i]}\"");
            }
        });
    }

    [Then("the compare page should show no warning")]
    public void TheComparePageShouldShowNoWarning()
    {
        Assert.That(comparePage.IsWarningShown(), Is.False,
            "the compare page shows a warning - mixing categories should be allowed without one");
    }

    [Then("the comparison table should compare \"(.*)\" and \"(.*)\" side by side")]
    public void TheComparisonTableShouldCompareAndSideBySide(string firstProduct, string secondProduct)
    {
        Assert.That(comparePage.GetComparedProductNames(), Is.EqualTo(new[] { firstProduct, secondProduct }));
    }

    [Then("the comparison table should show the rows \"(.*)\"")]
    public void TheComparisonTableShouldShowTheRows(string expectedRows)
    {
        IList<string> rowLabels = comparePage.GetAttributeRowLabels();

        // AC-03 asks for "price, specification, rating". Price and rating are rows of their
        // own, but there is no row called "Specification" - the specification is spread over
        // Model, Brand, Availability, Summary, Weight and Dimensions. See Open question 2 in
        // TestCases/PRAC-22-test-cases.md.
        foreach (string expectedRow in expectedRows.Split(", "))
        {
            Assert.That(rowLabels, Does.Contain(expectedRow),
                $"the comparison table has no \"{expectedRow}\" row - it holds: {string.Join(" | ", rowLabels)}");
        }
    }

    [Then("the \"(.*)\" row should read \"(.*)\" for \"(.*)\"")]
    public void TheRowShouldReadFor(string rowLabel, string expectedValue, string productName)
    {
        Assert.That(comparePage.GetAttributeValue(rowLabel, productName), Is.EqualTo(expectedValue));
    }

    [Then("the comparison table should not list \"(.*)\"")]
    public void TheComparisonTableShouldNotList(string productName)
    {
        // Compared against the whole product name, not a substring - "MacBook" would otherwise
        // be reported as still present by "MacBook Air" sitting in the next column.
        Assert.That(comparePage.GetComparedProductNames(), Does.Not.Contain(productName));
    }

    [Then("the compare page should not show a comparison table")]
    public void TheComparePageShouldNotShowAComparisonTable()
    {
        Assert.That(comparePage.IsComparisonTableShown(), Is.False,
            "the compare page still renders a comparison table after its only product was removed");
    }

    [Then("the compare page should be headed \"(.*)\"")]
    public void TheComparePageShouldBeHeaded(string expectedHeading)
    {
        Assert.That(Hooks.driver.Url, Does.Contain("route=product/compare"), "the entry point did not open the compare page");
        Assert.That(comparePage.GetPageHeadingText(), Is.EqualTo(expectedHeading));
    }

    [Then("the comparison list kept after logging in should be recorded for Open question 4")]
    public void TheComparisonListKeptAfterLoggingInShouldBeRecordedForOpenQuestion4()
    {
        string observed = comparePage.IsEmptyListMessageShown()
            ? $"\"{_emptyListMessage}\""
            : $"columns {string.Join(", ", comparePage.GetComparedProductNames())}";

        // TODO(PRAC-22 Open question 4): whether a guest's comparison list should survive logging in
        // is not agreed. Once it is, assert on "MacBook, MacBook Air" or on the empty-list message.
        TestContext.Out.WriteLine($"TC-19: after logging in the compare page shows {observed}.");
        Assert.Ignore($"Open question 4: whether a guest's comparison list is kept after logging in is not agreed - the store showed {observed}.");
    }

    private void RecordCompareNotification(string notificationText)
    {
        _lastCompareNotification = CollapseWhitespace(notificationText);
        _compareNotifications.Add(_lastCompareNotification);
    }

    private string GetCompareNotification(int additionNumber)
    {
        if (additionNumber < 1 || additionNumber > _compareNotifications.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(additionNumber),
                $"Only {_compareNotifications.Count} compare confirmation(s) were recorded, so there is no addition {additionNumber}.");
        }

        return _compareNotifications[additionNumber - 1];
    }

    private static string CollapseWhitespace(string text)
    {
        // The redesigned toast's markup spreads the sentence over indented lines, so its text
        // is compared with every whitespace run collapsed to a single space.
        return Regex.Replace(text, @"\s+", " ").Trim();
    }
}