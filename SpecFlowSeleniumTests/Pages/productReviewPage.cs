using OpenQA.Selenium;

// Not used by any step: the PRAC-4 scenarios drive the review form through
// ProductOptionsPage, which models the whole product detail page. Locators re-verified live
// 2026-12-09 (OpenCart 4 style theme) so this class does not mislead anyone who picks it up.
public class ProductReviewPage : BasePage
{
    private readonly By NameInput = By.Id("input-author");
    private readonly By ReviewTextInput = By.Id("input-text");
    private readonly By SubmitButton = By.Id("button-review");
    // The review script prepends its success and warning alerts to the page-wide, fixed
    // "#alert" box at the top right - not into #form-review any more. Field-level errors
    // ("#error-author", "#error-text") are shown beneath their own inputs instead.
    private readonly By SuccessAlert = By.CssSelector("#alert .alert-success");
    private readonly By ErrorAlert = By.CssSelector("#alert .alert-danger");
    private readonly By ReviewsTabLink = By.CssSelector("a[href='#tab-review']");
    // The theme no longer renders a second, mobile-only tab set, so the list has one home.
    private readonly By ReviewList = By.CssSelector("#tab-review #review");

    public ProductReviewPage(IWebDriver driver) : base(driver)
    {

    }

    public void NavigateToProductPage(string productId)
    {
        var baseUrl = ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
        driver.Navigate().GoToUrl($"{baseUrl}/index.php?route=product/product&product_id={productId}");
    }

    public void EnterName(string name)
    {
        EnterTextInElement(NameInput, name);
    }

    public void EnterReviewText(string reviewText)
    {
        EnterTextInElement(ReviewTextInput, reviewText);
    }

    public void SelectRating(int rating)
    {
        driver.FindElement(RatingRadioLocator(rating)).Click();
    }

    public void SubmitReview()
    {
        ClickOnElement(SubmitButton);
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

    private By RatingRadioLocator(int rating)
    {
        return By.CssSelector($"#input-rating input[name='rating'][value='{rating}']");
    }
}
