using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class ProductOptionsPage : BasePage
{
    // Product pages are reached by product_id. Verified live 2026-09-11 - see
    // TestCases/PRAC-3-test-cases.md. "Apple Cinema 30" is deliberately mapped to
    // product_id=89 and not to product_id=42, the id the story names: 42's required "Size"
    // dropdown holds only the "--- Please Select ---" placeholder, so that copy of the
    // product can never be added to the cart at all. Add a mapping here before using
    // another product rather than guessing its id.
    private static readonly IDictionary<string, string> ProductIds = new Dictionary<string, string>
    {
        { "Apple Cinema 30", "89" },
        // PRAC-3 TC-19 only: the copy the story names. Re-verified live 2026-12-16 (TestCaseRunner
        // inspect): its "Size" dropdown (#input-option-231) still holds only the placeholder.
        { "Apple Cinema 30 product_id=42", "42" },
        { "MacBook Air", "44" },
        // PRAC-22: the product whose page carries the "Compare this Product" button under test.
        { "MacBook", "43" }
    };

    // Re-verified live 2026-12-09 after the re-theme (OpenCart 4 style): the buy box is no
    // longer rendered twice, the price is the first <h2> after the product name, the only
    // purchase control is "#button-cart" ("Buy now" was removed) and there is no client-side
    // price update at all (PRAC-98). FindVisibleElement is kept so a hidden duplicate can
    // never be picked up should the theme bring the mobile copy back.
    private readonly By DisplayedPrice = By.XPath("//h1/following::h2[1]");
    private readonly By AddToCartButton = By.CssSelector("#button-cart");
    private readonly By ProductHeading = By.CssSelector("#content h1");
    private readonly By QuantityInput = By.CssSelector("#input-quantity");
    // The product page's own cart and review scripts prepend a Bootstrap alert to the fixed
    // "#alert" box; the store-wide ajax forms (compare, wish list) append a toast to
    // "#notification-box-top" instead, and that one hides itself after a few seconds. Both
    // are read through this one locator so callers never have to know which script answered.
    private readonly By NotificationMessages = By.CssSelector("#alert .alert, #notification-box-top .toast");
    private readonly By AvailabilityLine = By.XPath("//ul[contains(@class,'list-unstyled')]/li[starts-with(normalize-space(),'Availability:')]");
    // PRAC-22: the product page renders "Compare this Product" as an icon-only button whose
    // title Bootstrap's tooltip moves into aria-label once the page has loaded.
    private readonly By CompareButton = By.CssSelector("button[aria-label='Compare this Product'], button[title='Compare this Product']");

    // The review form (PRAC-4) is part of the same product detail page, so it is modelled
    // here rather than in a second page object. Re-verified live 2026-12-09: the form sits
    // inside the "Reviews" tab, opened by the "Write a review" link beside the review count;
    // the submit button reads "Continue" and each field shows its own error beneath it.
    // See TestCases/PRAC-4-test-cases.md.
    private readonly By WriteReviewLink = By.XPath("//div[contains(@class,'rating')]//a[normalize-space()='Write a review']");
    private readonly By ReviewNameInput = By.CssSelector("#form-review #input-author");
    private readonly By ReviewTextInput = By.CssSelector("#form-review #input-text");
    private readonly By ReviewSubmitButton = By.CssSelector("#button-review");
    private readonly By ReviewRatingInputs = By.CssSelector("#form-review #input-rating input[name='rating']");
    private readonly By ReviewSuccessAlert = By.CssSelector("#alert .alert-success");
    private readonly By ReviewWarningAlert = By.CssSelector("#alert .alert-danger");
    // A page-level warning lands in "#alert"; a field-level one is an "invalid-feedback"
    // element the store reveals with "d-block". The form also carries an always-hidden
    // "HTML is not translated!" note with the same class, so only displayed ones count.
    private readonly By ReviewFieldErrors = By.CssSelector("#form-review .invalid-feedback");
    private readonly By ReviewRatingError = By.CssSelector("#form-review #error-rating");
    private readonly By ReviewCountLabel = By.XPath("//div[contains(@class,'rating')]//a[contains(normalize-space(),'review')][not(normalize-space()='Write a review')]");
    private readonly By ReviewsTabLink = By.CssSelector("a[href='#tab-review']");
    private readonly By ReviewList = By.CssSelector("#tab-review #review");

    private const string _successNotificationText = "Success: You have added";
    private const string _optionPlaceholderText = "--- Please Select ---";
    // The compare toast and the cart toast share the notification box and the same opening
    // words, so the comparison half of the sentence is what tells them apart.
    private const string _compareNotificationText = "to your product comparison!";

    // The cart and review confirmations are read straight after the click that raises them
    // and kept here, so an assertion made a step later never depends on the alert still
    // being on screen.
    private bool _lastCartAdditionSucceeded;
    private IList<string> _lastCartSuccessMessages = new List<string>();
    private string _lastReviewSuccessMessage = string.Empty;
    private IList<string> _lastReviewWarnings = new List<string>();

    public ProductOptionsPage(IWebDriver driver) : base(driver)
    {
        // FindVisibleElement throws InvalidOperationException while nothing matching is
        // displayed yet (a tab pane still fading in, for one), so a wait built on it has to
        // keep polling through that instead of failing on the first attempt.
        wait.IgnoreExceptionTypes(typeof(InvalidOperationException));
    }

    public void NavigateToProduct(string productName)
    {
        if (!ProductIds.TryGetValue(productName, out string? productId))
        {
            throw new NotSupportedException($"No product id is mapped for \"{productName}\" - add it to ProductOptionsPage.ProductIds.");
        }

        string baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/product&product_id={productId}");
        wait.Until(d => FindVisibleElement(AddToCartButton) != null);
    }

    public void SelectOption(string optionLabel, string optionValue)
    {
        // No price request follows a selection any more (PRAC-98), so there is nothing to
        // wait for here - the price assertion itself waits for the expected value.
        new SelectElement(wait.Until(d => FindVisibleElement(OptionSelectLocator(optionLabel)))).SelectByText(optionValue);
    }

    // The values of an option dropdown a customer can actually choose: every entry except the
    // "--- Please Select ---" placeholder (matched by its text and by its empty value).
    public IList<string> GetSelectableOptionValues(string optionLabel)
    {
        SelectElement optionSelect = new SelectElement(wait.Until(d => FindVisibleElement(OptionSelectLocator(optionLabel))));

        return optionSelect.Options
            .Where(option => option.Text.Trim() != _optionPlaceholderText && !string.IsNullOrEmpty(option.GetDomProperty("value")))
            .Select(option => option.Text.Trim())
            .ToList();
    }

    public void AddProductToCart()
    {
        IWebElement addToCartButton = wait.Until(d => FindVisibleElement(AddToCartButton));

        try
        {
            wait.Until(d => addToCartButton.Enabled);
        }
        catch (WebDriverTimeoutException)
        {
            // A button that stays disabled is how an out of stock product is meant to refuse
            // the purchase (PRAC-3 TC-05, TC-13): there is nothing to click, so nothing is added.
            _lastCartAdditionSucceeded = false;
            _lastCartSuccessMessages = new List<string>();
            return;
        }

        int successCountBefore = CountCartSuccessNotifications();
        bool optionErrorShownBefore = IsAnyOptionErrorShown();

        // The theme sets "scroll-behavior: smooth", so the scroll Chrome makes on its own
        // before a click is still animating when the click lands and is reported as
        // intercepted. Every scroll here is therefore forced to "instant" first.
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", addToCartButton);
        addToCartButton.Click();

        // The answer is either a new success alert or an option error that was not there
        // before the click. Waiting for either one here, straight after the action, is what
        // lets the rejected case return in a second instead of waiting out the full timeout.
        try
        {
            wait.Until(d => CountCartSuccessNotifications() > successCountBefore || (!optionErrorShownBefore && IsAnyOptionErrorShown()));
        }
        catch (WebDriverTimeoutException)
        {
            // Neither arrived - the step's assertion reports it.
        }

        _lastCartAdditionSucceeded = CountCartSuccessNotifications() > successCountBefore;
        _lastCartSuccessMessages = _lastCartAdditionSucceeded ? CartSuccessNotificationTexts() : new List<string>();
    }

    public void AddProductToCompare()
    {
        IWebElement compareButton = wait.Until(d => FindVisibleElement(CompareButton));

        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", compareButton);
        compareButton.Click();
        WaitForCompareNotification();
    }

    public string GetCompareNotificationText()
    {
        WaitForCompareNotification();

        return driver.FindElements(NotificationMessages).Select(NotificationText).Last(text => text.Contains(_compareNotificationText));
    }

    public bool IsSuccessNotificationShown()
    {
        return _lastCartAdditionSucceeded;
    }

    // The cart success notifications captured straight after the last "Add to Cart" click,
    // whitespace collapsed; empty when that click added nothing.
    public IList<string> GetCartSuccessNotifications()
    {
        return _lastCartSuccessMessages;
    }

    public bool IsOptionErrorShown(string optionLabel)
    {
        return driver.FindElements(OptionErrorLocator(optionLabel)).Any(error => error.Displayed);
    }

    public string GetOptionErrorMessage(string optionLabel)
    {
        return wait.Until(d => FindVisibleElement(OptionErrorLocator(optionLabel))).Text;
    }

    // The product page's name heading. "#content h1" reading "iMac" on product_id=41 was confirmed live
    // 2026-12-16 (TestCaseRunner run of e2e-inspect-verify5.json); WishlistPage reads the same element.
    public string GetProductHeading()
    {
        return wait.Until(d => d.FindElement(ProductHeading)).Text.Trim();
    }

    public string GetDisplayedPrice()
    {
        return wait.Until(d => FindVisibleElement(DisplayedPrice)).Text;
    }

    public string WaitForDisplayedPrice(string expectedPrice)
    {
        // Gives an asynchronous price update the full timeout to land, then hands back
        // whatever is displayed so the step can assert on it either way.
        try
        {
            wait.Until(d => GetDisplayedPrice() == expectedPrice);
        }
        catch (WebDriverTimeoutException)
        {
            // Let the step assert on the value that is actually shown.
        }

        return GetDisplayedPrice();
    }

    public string GetAvailabilityText()
    {
        string availabilityLine = wait.Until(d => d.FindElement(AvailabilityLine)).Text;

        return availabilityLine.Replace("Availability:", string.Empty).Trim();
    }

    public bool IsAvailabilityShownAsBadge(string availability)
    {
        // TC-04 (revised 2026-12-14): a badge is the availability value set apart from the
        // plain-text detail lines - its own element, styled differently from the line it sits
        // in. The 2026-09-11 store used a "badge" class. TODO(PRAC-3 TC-04): the exact badge
        // styling was never recorded ("Needs a live check"), so only a difference in colour,
        // background, weight or border is required. PRAC-100: today it is plain text.
        if (driver.FindElements(By.XPath($"//*[contains(@class,'badge')][normalize-space()='{availability}']")).Any(badge => badge.Displayed))
        {
            return true;
        }

        IWebElement? availabilityLine = driver.FindElements(AvailabilityLine).FirstOrDefault(line => line.Displayed);
        IWebElement? availabilityValue = availabilityLine?.FindElements(By.XPath($".//*[normalize-space()='{availability}']")).FirstOrDefault(value => value.Displayed);

        if (availabilityLine == null || availabilityValue == null)
        {
            // The value is a bare text node of the line, styled exactly like it.
            return false;
        }

        foreach (string style in new[] { "color", "background-color", "font-weight", "border-top-style" })
        {
            if (availabilityValue.GetCssValue(style) != availabilityLine.GetCssValue(style))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsAddToCartButtonDisabled()
    {
        return !wait.Until(d => FindVisibleElement(AddToCartButton)).Enabled;
    }

    public string GetAddToCartButtonLabel()
    {
        return wait.Until(d => FindVisibleElement(AddToCartButton)).Text;
    }

    public void EnterQuantity(string quantity)
    {
        IWebElement quantityInput = FindVisibleElement(QuantityInput);

        // BasePage.EnterTextInElement never clears, and the field arrives pre-filled with the
        // product's minimum quantity, so typing straight into it would append instead.
        quantityInput.Clear();
        quantityInput.SendKeys(quantity);
    }

    public string GetQuantityValue()
    {
        return FindVisibleElement(QuantityInput).GetDomProperty("value") ?? string.Empty;
    }

    public void OpenReviewForm()
    {
        IWebElement writeReviewLink = wait.Until(d => FindVisibleElement(WriteReviewLink));

        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", writeReviewLink);
        writeReviewLink.Click();

        IWebElement nameInput = wait.Until(d => FindVisibleElement(ReviewNameInput));
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", nameInput);
    }

    public void EnterReviewName(string reviewerName)
    {
        IWebElement nameInput = wait.Until(d => FindVisibleElement(ReviewNameInput));

        // BasePage.EnterTextInElement never clears, and a scenario can reach this step with
        // the field already holding a value, so the clear has to happen here.
        nameInput.Clear();

        if (reviewerName.Length > 0)
        {
            nameInput.SendKeys(reviewerName);
        }
    }

    public void EnterReviewText(string reviewText)
    {
        IWebElement textInput = wait.Until(d => FindVisibleElement(ReviewTextInput));

        textInput.Clear();

        if (reviewText.Length > 0)
        {
            textInput.SendKeys(reviewText);
        }
    }

    public bool HasStarRatingControl(string ratingValue)
    {
        wait.Until(d => d.FindElements(ReviewRatingInputs).Count > 0);

        return driver.FindElements(RatingInputLocator(ratingValue)).Count > 0;
    }

    public void SelectStarRating(string ratingValue)
    {
        // Since the re-theme the ratings are five plain, visible radio inputs (1 to 5), so
        // the input itself is clicked - there is no painted label in front of it any more.
        IWebElement ratingInput = wait.Until(d => FindVisibleElement(RatingInputLocator(ratingValue)));

        ratingInput.Click();
        wait.Until(d => ratingInput.Selected);
    }

    public void ClearStarRating()
    {
        // A freshly loaded form has nothing selected, but this must also undo a rating that
        // an earlier step chose - and a radio cannot be unchecked by clicking it, so the DOM
        // is the only way to do it.
        foreach (IWebElement ratingInput in driver.FindElements(ReviewRatingInputs))
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].checked = false;", ratingInput);
        }
    }

    public void SubmitReview()
    {
        wait.Until(d => FindVisibleElement(ReviewSubmitButton)).Click();

        // The store answers with a success alert, a page-level warning or field errors. The
        // alert is captured here, right after the click, rather than read back later. When
        // nothing at all comes back (PRAC-102 - no rating chosen) the wait times out and the
        // empty capture is what the step then asserts on.
        try
        {
            wait.Until(d => IsReviewAnswerShown());
        }
        catch (WebDriverTimeoutException)
        {
            // No answer from the store - the step reports it.
        }

        _lastReviewSuccessMessage = string.Join(" | ", VisibleTexts(ReviewSuccessAlert));
        _lastReviewWarnings = VisibleTexts(ReviewWarningAlert).Concat(VisibleTexts(ReviewFieldErrors)).ToList();
    }

    public string GetReviewSuccessMessage()
    {
        return _lastReviewSuccessMessage;
    }

    public string GetReviewWarningMessage()
    {
        return string.Join(" | ", _lastReviewWarnings);
    }

    public string GetReviewRatingWarningMessage()
    {
        // Where the missing-rating message will appear once PRAC-102 is fixed is still open
        // (TestCases/PRAC-4-test-cases.md, Open question 3), so both the page-level alert and
        // the rating field's own error slot are read.
        return string.Join(" | ", VisibleTexts(ReviewWarningAlert).Concat(VisibleTexts(ReviewRatingError)));
    }

    public string GetReviewFieldErrorMessage(string fieldLabel)
    {
        IList<IWebElement> fieldErrors = driver.FindElements(ReviewFieldErrorLocator(fieldLabel));

        return fieldErrors.Count > 0 && fieldErrors[0].Displayed ? fieldErrors[0].Text : string.Empty;
    }

    public int GetReviewAlertCount()
    {
        return _lastReviewWarnings.Count;
    }

    public string GetReviewNameValue()
    {
        return FindVisibleElement(ReviewNameInput).GetDomProperty("value") ?? string.Empty;
    }

    public string GetReviewTextValue()
    {
        return FindVisibleElement(ReviewTextInput).GetDomProperty("value") ?? string.Empty;
    }

    public bool IsAnyStarRatingSelected()
    {
        return driver.FindElements(ReviewRatingInputs).Any(ratingInput => ratingInput.Selected);
    }

    public string GetReviewCountText()
    {
        return wait.Until(d => FindVisibleElement(ReviewCountLabel)).Text;
    }

    public string GetReviewListText()
    {
        // The list sits in an inactive tab pane and Selenium reads no text from a hidden
        // element, so the "Reviews" tab has to be opened before the list can be read at all.
        IWebElement reviewsTab = wait.Until(d => FindVisibleElement(ReviewsTabLink));

        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", reviewsTab);
        reviewsTab.Click();
        wait.Until(d => d.FindElement(ReviewList).Displayed);

        return driver.FindElement(ReviewList).Text;
    }

    public void ReloadProductPage()
    {
        driver.Navigate().Refresh();
        wait.Until(d => FindVisibleElement(AddToCartButton) != null);
    }

    private void WaitForCompareNotification()
    {
        wait.Until(d => d.FindElements(NotificationMessages).Select(NotificationText).Any(text => text.Contains(_compareNotificationText)));
    }

    private int CountCartSuccessNotifications()
    {
        return CartSuccessNotificationTexts().Count;
    }

    private IList<string> CartSuccessNotificationTexts()
    {
        return driver.FindElements(NotificationMessages).Select(NotificationText).Where(text => text.Contains(_successNotificationText)).ToList();
    }

    private static string NotificationText(IWebElement notification)
    {
        // The compare toast renders each link of its sentence on a line of its own, so its
        // text reads "...added", "MacBook", "to your", "product comparison", "!" line by line.
        // The text is therefore read with its whitespace collapsed; a hidden toast reads empty.
        return notification.Displayed ? Regex.Replace(notification.Text, @"\s+", " ").Replace(" !", "!").Trim() : string.Empty;
    }

    private bool IsAnyOptionErrorShown()
    {
        return driver.FindElements(By.CssSelector("#form-product .invalid-feedback")).Any(error => error.Displayed);
    }

    private bool IsReviewAnswerShown()
    {
        return VisibleTexts(ReviewSuccessAlert).Count > 0
            || VisibleTexts(ReviewWarningAlert).Count > 0
            || VisibleTexts(ReviewFieldErrors).Count > 0;
    }

    private IList<string> VisibleTexts(By locator)
    {
        return driver.FindElements(locator)
            .Where(element => element.Displayed && element.Text.Trim().Length > 0)
            .Select(element => element.Text.Trim())
            .ToList();
    }

    private IWebElement FindVisibleElement(By locator)
    {
        return driver.FindElements(locator).First(element => element.Displayed);
    }

    private static By OptionSelectLocator(string optionLabel)
    {
        return By.XPath($"//form[@id='form-product']//div[label[normalize-space()='{optionLabel}']]/select");
    }

    private static By RatingInputLocator(string ratingValue)
    {
        return By.CssSelector($"#form-review #input-rating input[name='rating'][value='{ratingValue}']");
    }

    private static By OptionErrorLocator(string optionLabel)
    {
        // The store fills an "invalid-feedback" element (e.g. "#error-option-241") directly
        // beneath the control and reveals it with "d-block".
        return By.XPath($"//form[@id='form-product']//div[label[normalize-space()='{optionLabel}']]/*[contains(@class,'invalid-feedback')]");
    }

    private static By ReviewFieldErrorLocator(string fieldLabel)
    {
        // Each field's error ("#error-author", "#error-text") is the first "invalid-feedback"
        // after its label, inside the same form group.
        return By.XPath($"//form[@id='form-review']//label[normalize-space()='{fieldLabel}']/following-sibling::div[contains(@class,'invalid-feedback')][1]");
    }
}
