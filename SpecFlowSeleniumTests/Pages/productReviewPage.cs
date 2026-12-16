using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

// PRAC-4 - the review form on the product detail page. Most PRAC-4 steps drive the form through
// ProductOptionsPage, which models the whole product detail page. This class holds what that
// page object cannot do: append to the review text without clearing it, and submit the form a
// second time (TC-19). Locators re-verified live 2026-12-09 (OpenCart 4 style theme) and used by
// the passed run TestRuns/PRAC-4/20261209-revised/plan.json ("#input-author", "#input-text",
// "#button-review"). PRAC-102 (no message when no rating is chosen) affects this form.
public class ProductReviewPage : BasePage
{
    private readonly By NameInput = By.CssSelector("#form-review #input-author");
    private readonly By ReviewTextInput = By.CssSelector("#form-review #input-text");
    private readonly By SubmitButton = By.CssSelector("#button-review");
    // The review script prepends its success and warning alerts to the page-wide, fixed
    // "#alert" box at the top right - not into #form-review any more. Field-level errors
    // ("#error-author", "#error-text") are shown beneath their own inputs instead.
    private readonly By SuccessAlert = By.CssSelector("#alert .alert-success");
    private readonly By ErrorAlert = By.CssSelector("#alert .alert-danger");
    private readonly By ReviewsTabLink = By.CssSelector("a[href='#tab-review']");
    // The theme no longer renders a second, mobile-only tab set, so the list has one home.
    private readonly By ReviewList = By.CssSelector("#tab-review #review");

    // The review post can take longer than BasePage's 10 s wait.
    private readonly WebDriverWait ajaxWait;

    // Read straight after the click that raises it: the alert vanishes after about 3 s.
    private string _lastSuccessMessage = string.Empty;

    public ProductReviewPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public void NavigateToProductPage(string productId)
    {
        var baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/product&product_id={productId}");
        wait.Until(d => d.FindElements(SubmitButton).Count > 0);
    }

    public void EnterName(string name)
    {
        EnterTextInElement(NameInput, name);
    }

    public void EnterReviewText(string reviewText)
    {
        EnterTextInElement(ReviewTextInput, reviewText);
    }

    // Types at the end of whatever the field already holds - BasePage.EnterTextInElement never
    // clears - so a customer's correction is reproduced as a correction, not a retype.
    public void AppendReviewText(string text)
    {
        IWebElement textInput = wait.Until(d => d.FindElement(ReviewTextInput));

        ScrollIntoViewInstantly(textInput);
        EnterTextInElement(ReviewTextInput, text);
    }

    public string GetReviewTextValue()
    {
        return driver.FindElement(ReviewTextInput).GetDomProperty("value") ?? string.Empty;
    }

    public void SelectRating(int rating)
    {
        driver.FindElement(RatingRadioLocator(rating)).Click();
    }

    public void SubmitReview()
    {
        ClickOnElement(SubmitButton);
    }

    // A resubmission after a rejected one. The rejected attempt left its field error on screen,
    // and the store only removes it when the new answer arrives, so "any answer is shown" would
    // be true at once. Wait for the success alert itself instead; if it never comes, the
    // capture stays empty and the step reports it.
    public void SubmitCorrectedReview()
    {
        _lastSuccessMessage = string.Empty;

        IWebElement submitButton = wait.Until(d => d.FindElement(SubmitButton));
        ScrollIntoViewInstantly(submitButton);
        submitButton.Click();

        try
        {
            ajaxWait.Until(d => VisibleSuccessText().Length > 0);
        }
        catch (WebDriverTimeoutException)
        {
            // No success alert - the step reports it.
        }

        _lastSuccessMessage = VisibleSuccessText();
    }

    public string GetLastSuccessMessage()
    {
        return _lastSuccessMessage;
    }

    public string GetSuccessMessage()
    {
        return wait.Until(d => d.FindElement(SuccessAlert)).Text;
    }

    public string GetErrorMessage()
    {
        return wait.Until(d => d.FindElement(ErrorAlert)).Text;
    }

    public void OpenReviewsTab()
    {
        ClickOnElement(ReviewsTabLink);
    }

    public string GetReviewListText()
    {
        return wait.Until(d => d.FindElement(ReviewList)).Text;
    }

    private string VisibleSuccessText()
    {
        return string.Join(" | ", driver.FindElements(SuccessAlert)
            .Where(alert => alert.Displayed && alert.Text.Trim().Length > 0)
            .Select(alert => alert.Text.Trim()));
    }

    private static By RatingRadioLocator(int rating)
    {
        return By.CssSelector($"#form-review #input-rating input[name='rating'][value='{rating}']");
    }
}
