using SpecFlowSeleniumTests.Hooks;
using TechTalk.SpecFlow;

// PRAC-4 - Product reviews (TestCases/PRAC-4-test-cases.md). Product: Apple Cinema 30" (89).
// TC-20's signed-in customer is a fresh @example.com account from "user is logged in to the
// website" (wishlistSteps.cs). TC-23 (keyboard-only rating) is manual-only and has no scenario.
[Binding]
public class ProductReviewSteps
{
    // Every review these scenarios submit is written to a shared, public practice store and
    // sits in the webmaster's moderation queue, so the text stays fixed, obviously
    // test-generated and inoffensive. Do not replace it with anything a real shopper could
    // mistake for a genuine opinion. See TestCases/PRAC-4-test-cases.md. PRAC-4 TC-15 (5 stars)
    // has no scenario on purpose: it duplicates TC-01, and every accepted submission posts
    // another public review to the moderation queue.
    private const string _reviewTextFiller = "Automated test review. ";
    private const string _reviewPendingApprovalMessage = "Thank you for your review.";

    private const string _reviewTextFieldLabel = "Your Review";
    private const string _reviewNameFieldLabel = "Your Name";

    private ProductOptionsPage? productOptionsPage;
    private ProductReviewPage? productReviewPage;

    // Every review scenario reaches the product page through the "user navigates to the
    // ... product page" binding that ProductOptionsSteps already owns, which holds its own
    // page object. Navigation is driver state rather than page-object state, so this class
    // only needs its own view of the same page, built the first time a step asks for it.
    private ProductOptionsPage ProductPage()
    {
        return productOptionsPage ??= new ProductOptionsPage(Hooks.driver);
    }

    // The review form steps ProductOptionsPage cannot perform (TC-19's append and resubmit).
    private ProductReviewPage ReviewPage()
    {
        return productReviewPage ??= new ProductReviewPage(Hooks.driver);
    }

    [When("user opens the review form from the \"Reviews\" tab")]
    public void UserOpensTheReviewFormFromTheReviewsTab()
    {
        ProductPage().OpenReviewForm();
    }

    [When("user enters \"(.*)\" as the review name")]
    public void UserEntersAsTheReviewName(string reviewerName)
    {
        ProductPage().EnterReviewName(reviewerName);
    }

    [When("user enters \"(.*)\" as the review text")]
    public void UserEntersAsTheReviewText(string reviewText)
    {
        ProductPage().EnterReviewText(reviewText);
    }

    [When("user enters a review text of \"(.*)\" characters")]
    public void UserEntersAReviewTextOfCharacters(int reviewLength)
    {
        ProductPage().EnterReviewText(BuildTextOfLength(_reviewTextFiller, reviewLength));
    }

    [When("user enters a review text of \"(.*)\" characters with its first \"(.*)\" replaced by \"(.*)\"")]
    public void UserEntersAReviewTextOfCharactersWithItsFirstReplacedBy(int reviewLength, string original, string replacement)
    {
        string reviewText = ReplaceFirst(BuildTextOfLength(_reviewTextFiller, reviewLength), original, replacement);

        Assert.That(reviewText, Has.Length.EqualTo(reviewLength), "the replacement changed the length of the review text");
        ProductPage().EnterReviewText(reviewText);
    }

    [When("user appends \"(.*)\" to the review text")]
    public void UserAppendsToTheReviewText(string text)
    {
        ReviewPage().AppendReviewText(text);
    }

    [When("user selects the \"(.*)\" star rating")]
    public void UserSelectsTheStarRating(string ratingValue)
    {
        if (!ProductPage().HasStarRatingControl(ratingValue))
        {
            // TODO(PRAC-4 TC-09): since the 2026-12-09 re-theme the rating is five plain
            // radios, 1 to 5, with no "0" clear-rating control - the step cannot be performed.
            // Whether TC-09 is retired is TestCases/PRAC-4-test-cases.md Open question 6.
            Assert.Ignore($"There is no \"{ratingValue}\" star rating control on the review form - see PRAC-4 Open question 6.");
        }

        ProductPage().SelectStarRating(ratingValue);
    }

    [When("user leaves the star rating unselected")]
    public void UserLeavesTheStarRatingUnselected()
    {
        ProductPage().ClearStarRating();
    }

    [When("user submits the review")]
    public void UserSubmitsTheReview()
    {
        ProductPage().SubmitReview();
    }

    [When("user submits the corrected review")]
    public void UserSubmitsTheCorrectedReview()
    {
        ReviewPage().SubmitCorrectedReview();
    }

    [When("user reloads the product page")]
    public void UserReloadsTheProductPage()
    {
        // The submission has to be confirmed before navigating away, otherwise a review that
        // was never accepted would leave the review list empty and the assertion would pass
        // for entirely the wrong reason.
        Assert.That(ProductPage().GetReviewSuccessMessage(), Does.Contain(_reviewPendingApprovalMessage),
            "the review was never accepted, so there is nothing to check for on the reloaded page");

        ProductPage().ReloadProductPage();
    }

    [Then("the review success notification \"(.*)\" should be shown")]
    public void TheReviewSuccessNotificationShouldBeShown(string expectedMessage)
    {
        Assert.That(ProductPage().GetReviewSuccessMessage(), Does.Contain(expectedMessage),
            "no review confirmation appeared after the review was submitted");
    }

    [Then("no review confirmation should be shown")]
    public void NoReviewConfirmationShouldBeShown()
    {
        Assert.That(ProductPage().GetReviewSuccessMessage(), Is.Empty,
            "the review was accepted even though the form held an invalid value");
    }

    [Then("the \"(.*)\" review field should show the error \"(.*)\"")]
    public void TheReviewFieldShouldShowTheError(string fieldLabel, string expectedError)
    {
        Assert.That(ProductPage().GetReviewFieldErrorMessage(fieldLabel), Is.EqualTo(expectedError),
            $"the \"{fieldLabel}\" field does not show the expected error beneath it");
    }

    [Then("the corrected review should be confirmed with \"(.*)\"")]
    public void TheCorrectedReviewShouldBeConfirmedWith(string expectedMessage)
    {
        Assert.That(ReviewPage().GetLastSuccessMessage(), Does.Contain(expectedMessage),
            "no review confirmation appeared after the corrected review was submitted");
    }

    [Then("the \"(.*)\" review field should show no error")]
    public void TheReviewFieldShouldShowNoError(string fieldLabel)
    {
        Assert.That(ProductPage().GetReviewFieldErrorMessage(fieldLabel), Is.Empty,
            $"the \"{fieldLabel}\" field still shows an error after it was corrected");
    }

    [Then("the outcome of the whitespace-only review should be recorded for Open question 10")]
    public void TheOutcomeOfTheWhitespaceOnlyReviewShouldBeRecordedForOpenQuestion10()
    {
        TestContext.Out.WriteLine($"Success notification: \"{ProductPage().GetReviewSuccessMessage()}\"; " +
            $"\"{_reviewTextFieldLabel}\" error: \"{ProductPage().GetReviewFieldErrorMessage(_reviewTextFieldLabel)}\"");

        // TODO(PRAC-4 Open question 10): whether 25 spaces count toward the 25-character minimum
        // is not agreed, so neither the length error nor the success notification is asserted.
        Assert.Ignore("Open question 10: whether a whitespace-only review text counts toward the 25-character minimum is not agreed yet.");
    }

    [Then("the \"(.*)\" review field should still show \"(.*)\" as plain text")]
    public void TheReviewFieldShouldStillShowAsPlainText(string fieldLabel, string expectedValue)
    {
        string actualValue = fieldLabel == _reviewNameFieldLabel ? ProductPage().GetReviewNameValue() : ProductPage().GetReviewTextValue();

        TestContext.Out.WriteLine($"Success notification: \"{ProductPage().GetReviewSuccessMessage()}\"; " +
            $"\"{fieldLabel}\" now holds: \"{actualValue}\" (typed: \"{expectedValue}\")");

        // TODO(PRAC-4 Open question 7): TC-26 reads the Name back from a field TC-11 expects to be
        // cleared after a successful submission. Assert Is.EqualTo(expectedValue) once the team
        // decides the field keeps its value; redesign the case if it is cleared.
        Assert.Ignore("Open question 7: whether \"Your Name\" keeps its value after a successful submission is not agreed yet.");
    }

    [Then("the review form should show the warning \"(.*)\"")]
    public void TheReviewFormShouldShowTheWarning(string expectedWarning)
    {
        // Only the missing-rating scenarios use this step. Since the re-theme a submission
        // with no rating gets no message at all (PRAC-102), so they fail until it is fixed.
        Assert.That(ProductPage().GetReviewRatingWarningMessage(), Does.Contain(expectedWarning),
            $"no missing-rating warning was shown - the form reported: \"{ProductPage().GetReviewWarningMessage()}\"");
    }

    [Then("the review text field should hold all \"(.*)\" characters")]
    public void TheReviewTextFieldShouldHoldAllCharacters(int reviewLength)
    {
        Assert.That(ProductPage().GetReviewTextValue(), Has.Length.EqualTo(reviewLength),
            "the review field truncated the typed text before it was sent");
    }

    [Then("exactly one warning should be shown on the review form")]
    public void ExactlyOneWarningShouldBeShownOnTheReviewForm()
    {
        // Pins the 2026-09-11 behaviour: the store overwrote a single error variable in
        // name -> text -> rating order, so a customer with three mistakes was told about one.
        // Since the re-theme each field shows its own error and the rating one is missing
        // (PRAC-102); whether this precedence still applies is PRAC-4 Open question 3.
        Assert.That(ProductPage().GetReviewAlertCount(), Is.EqualTo(1),
            "the form reported more than one problem at once, which the store has never done before");
    }

    [Then("the review form should be cleared")]
    public void TheReviewFormShouldBeCleared()
    {
        // Since the re-theme "Your Name" keeps its value after a successful submission; the
        // case still expects all three fields to be reset until the team decides otherwise
        // (TestCases/PRAC-4-test-cases.md, Open question 7). Assert.Multiple reports all three.
        Assert.Multiple(() =>
        {
            Assert.That(ProductPage().GetReviewNameValue(), Is.Empty, "the name field still holds the submitted value");
            Assert.That(ProductPage().GetReviewTextValue(), Is.Empty, "the review field still holds the submitted text");
            Assert.That(ProductPage().IsAnyStarRatingSelected(), Is.False, "a star rating is still selected after a successful submission");
        });
    }

    [Then("the review list should still show \"(.*)\"")]
    public void TheReviewListShouldStillShow(string expectedText)
    {
        // Deliberately asserts the review is *absent*. Reviews need webmaster approval, so a
        // freshly submitted one must never be publicly visible - asserting that it appears
        // would be asserting the moderation is broken.
        Assert.That(ProductPage().GetReviewListText(), Does.Contain(expectedText));
    }

    [Then("the review count should still be \"(.*)\"")]
    public void TheReviewCountShouldStillBe(string expectedCount)
    {
        Assert.That(ProductPage().GetReviewCountText(), Does.Contain(expectedCount));
    }

    private static string ReplaceFirst(string text, string original, string replacement)
    {
        int index = text.IndexOf(original, StringComparison.Ordinal);

        return index < 0 ? text : text.Substring(0, index) + replacement + text.Substring(index + original.Length);
    }

    private static string BuildTextOfLength(string filler, int length)
    {
        return string.Concat(Enumerable.Repeat(filler, length / filler.Length + 1)).Substring(0, length);
    }
}
