using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

// Draft stories DRAFT-ORDERS-3 (return from an order), DRAFT-ORDERS-4 (guest return form) and DRAFT-ORDERS-5
// (returns list). Every locator below was read from the live pages on 2026-12-21 with a throwaway Selenium
// probe (made-up qa.orders.*@example.com accounts; returns #4070, #4071) and matches the 2026-12-21
// TestCaseRunner runs (TestRuns/DRAFT-ORDERS/20261221-run/ORDERS-3..5, 20261221-bug-repro-2):
// - Return form (route=account/returns.add, "form#form-return"): intro "Please complete the form below to request
//   an RMA number."; inputs #input-order-id, #input-date-ordered (type date, value yyyy-MM-dd), #input-firstname,
//   #input-lastname, #input-email, #input-product, #input-model, #input-quantity ("1"), #input-comment; reason
//   radios #input-return-reason-1 (Dead On Arrival), -4 (Faulty, please supply details), -3 (Order Error),
//   -5 (Other, please supply details), -2 (Received Wrong Item); "Product is opened" #input-opened-yes (default)
//   and #input-opened-no; messages in #error-order-id, #error-firstname, #error-lastname, #error-email,
//   #error-product, #error-model, #error-reason; one submit button "#content button.btn.btn-primary".
// - "Return Item" prefills Order ID, Order Date (today), First/Last Name, E-Mail and also Product Name ("iMac"),
//   Product Code ("Product 14") and Quantity ("1").
// - Accepted: route=account/returns.success reads "Thank you for submitting your return request. Your request has
//   been sent to the relevant department for processing." and "You will be notified via e-mail as to the status of
//   your request." The form accepts a 1-2 character Product Name and Product Code (draft BugReports/DRAFT-ORDERS/BUG-03).
// - Returns list (route=account/returns): no link reaches it while signed in (footer "Returns" has no
//   customer_token and signs the customer out, PRAC-111; My Account has no Returns link, draft BUG-02), but opening
//   it by its address with the session's customer_token works. Rows "#content table tbody tr": Return ID ("#4070"),
//   Status ("Awaiting Products"), Date Added (DD/MM/YYYY), Order ID, "View" (a[href*='route=account/returns.info']).
//   Empty: "You have not made any previous returns!".
// - Return details (route=account/returns.info) list Return ID, Date Added, Order ID, Order Date, the product table
//   (Product, Model, Quantity), Reason for Return, Opened, Action and Comment. Another customer's return, opened with
//   one's own customer_token, reads "The page you requested cannot be found!".
public class ReturnsPage : BasePage
{
    private readonly By Content = By.Id("content");
    private readonly By ReturnForm = By.Id("form-return");
    private readonly By SubmitButton = By.CssSelector("#content button.btn.btn-primary");
    private readonly By OrderDateField = By.Id("input-date-ordered");
    private readonly By CommentField = By.Id("input-comment");
    private readonly By OpenedYesRadio = By.Id("input-opened-yes");
    private readonly By OpenedNoRadio = By.Id("input-opened-no");
    private readonly By ReasonRadios = By.CssSelector("#form-return input[id^='input-return-reason-']");
    private readonly By ErrorMessages = By.CssSelector("#form-return [id^='error-']");
    private readonly By ListRows = By.CssSelector("#content table tbody tr");
    private readonly By RowViewButton = By.CssSelector("a[href*='route=account/returns.info']");
    // My Account had no such link on 2026-12-21 (draft BUG-02); the footer "Returns" link carries no token.
    private readonly By ReturnsListLinksWithToken = By.CssSelector("a[href*='route=account/returns'][href*='customer_token']");

    private const string _formRoute = "route=account/returns.add";
    private const string _successRoute = "route=account/returns.success";
    private const string _listRoute = "route=account/returns";
    private const string _infoRoute = "route=account/returns.info";
    private const string _thankYouText = "Thank you for submitting your return request";

    // Field label -> input id, and label -> message id, as on the form.
    private static readonly Dictionary<string, string> _fieldIds = new()
    {
        ["Order ID"] = "input-order-id",
        ["Order Date"] = "input-date-ordered",
        ["First Name"] = "input-firstname",
        ["Last Name"] = "input-lastname",
        ["E-Mail"] = "input-email",
        ["Product Name"] = "input-product",
        ["Product Code"] = "input-model",
        ["Quantity"] = "input-quantity",
        ["Faulty or other details"] = "input-comment",
    };

    private static readonly Dictionary<string, string> _errorIds = new()
    {
        ["Order ID"] = "error-order-id",
        ["First Name"] = "error-firstname",
        ["Last Name"] = "error-lastname",
        ["E-Mail"] = "error-email",
        ["Product Name"] = "error-product",
        ["Product Code"] = "error-model",
        ["Reason for Return"] = "error-reason",
    };

    private static readonly Dictionary<string, string> _reasonIds = new()
    {
        ["Dead On Arrival"] = "input-return-reason-1",
        ["Faulty, please supply details"] = "input-return-reason-4",
        ["Order Error"] = "input-return-reason-3",
        ["Other, please supply details"] = "input-return-reason-5",
        ["Received Wrong Item"] = "input-return-reason-2",
    };

    // Text fields the empty form must show (Order Date is a date input, so it is checked separately).
    public static readonly IReadOnlyList<string> TextFields = new[]
    {
        "Order ID", "First Name", "Last Name", "E-Mail", "Product Name", "Product Code", "Quantity", "Faulty or other details",
    };

    // The form posts over AJAX and the store can take more than ten seconds to answer.
    private readonly WebDriverWait ajaxWait;

    public ReturnsPage(IWebDriver driver) : base(driver)
    {
        ajaxWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        ajaxWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public void OpenReturnForm()
    {
        driver.Navigate().GoToUrl($"{BaseUrl()}/index.php?{_formRoute}");
        wait.Until(d => d.FindElements(ReturnForm).Any(e => e.Displayed));
    }

    public void OpenReturnsList(string customerToken)
    {
        driver.Navigate().GoToUrl($"{BaseUrl()}/index.php?{_listRoute}&customer_token={customerToken}");
        wait.Until(d => d.Url.Contains("route=account/") && d.FindElements(Content).Count > 0);
    }

    public void OpenReturnDetails(string returnId, string customerToken)
    {
        driver.Navigate().GoToUrl($"{BaseUrl()}/index.php?{_infoRoute}&return_id={returnId}&customer_token={customerToken}");
        wait.Until(d => d.FindElements(Content).Count > 0);
    }

    public bool IsReturnFormShown()
    {
        return driver.Url.Contains(_formRoute) && driver.FindElements(ReturnForm).Any(e => e.Displayed);
    }

    public void SetField(string fieldLabel, string value)
    {
        IWebElement field = wait.Until(d => d.FindElement(By.Id(FieldId(fieldLabel))));
        ScrollIntoViewInstantly(field);
        field.Clear();
        field.SendKeys(value);
    }

    public string GetFieldValue(string fieldLabel)
    {
        return driver.FindElement(By.Id(FieldId(fieldLabel))).GetDomProperty("value") ?? "";
    }

    // The date input's value, yyyy-MM-dd ("" when empty).
    public string GetOrderDateValue()
    {
        return driver.FindElement(OrderDateField).GetDomProperty("value") ?? "";
    }

    public void ChooseReason(string reason)
    {
        if (!_reasonIds.TryGetValue(reason, out string? id))
        {
            throw new ArgumentException($"Unknown Reason for Return \"{reason}\".");
        }

        ClickRadio(By.Id(id));
    }

    public bool IsAnyReasonSelected()
    {
        return driver.FindElements(ReasonRadios).Any(r => r.Selected);
    }

    public void ChooseProductOpened(string answer)
    {
        ClickRadio(answer == "Yes" ? OpenedYesRadio : OpenedNoRadio);
    }

    public bool IsProductOpenedSelected(string answer)
    {
        return driver.FindElement(answer == "Yes" ? OpenedYesRadio : OpenedNoRadio).Selected;
    }

    public void EnterDetails(string details)
    {
        SetField("Faulty or other details", details);
    }

    public string GetDetails()
    {
        return driver.FindElement(CommentField).GetDomProperty("value") ?? "";
    }

    // Clicks "Submit" and waits until the store has answered: the thank-you page, or at least one field message.
    public void Submit()
    {
        IWebElement button = wait.Until(d => d.FindElements(SubmitButton).FirstOrDefault(e => e.Displayed))
            ?? throw new NoSuchElementException("The return form has no \"Submit\" button.");
        ScrollIntoViewInstantly(button);
        button.Click();
        ajaxWait.Until(d => d.Url.Contains(_successRoute) || GetShownErrors().Count > 0);
    }

    // Like Submit, but for values whose outcome is not agreed: a timeout (no answer) is not an error.
    public void SubmitWithoutAssumingTheOutcome()
    {
        try
        {
            Submit();
        }
        catch (WebDriverTimeoutException)
        {
            // Recorded by the step from the page as it is.
        }
    }

    public bool IsThankYouPageShown()
    {
        return driver.Url.Contains(_successRoute) || GetContentText().Contains(_thankYouText);
    }

    public string GetContentText()
    {
        return Normalise(driver.FindElements(Content).FirstOrDefault()?.Text ?? "");
    }

    // The message under a field ("" when none is shown or the form has gone).
    public string GetErrorUnder(string fieldLabel)
    {
        if (!_errorIds.TryGetValue(fieldLabel, out string? id))
        {
            throw new ArgumentException($"The return form has no message area for \"{fieldLabel}\".");
        }

        return driver.FindElements(By.Id(id)).FirstOrDefault(e => e.Displayed)?.Text.Trim() ?? "";
    }

    // Every message shown on the form, as "field id: text".
    public IList<string> GetShownErrors()
    {
        return driver.FindElements(ErrorMessages)
            .Where(e => e.Displayed && e.Text.Trim().Length > 0)
            .Select(e => $"{e.GetDomAttribute("id")}: {e.Text.Trim()}")
            .ToList();
    }

    // Each returns list row's cells: Return ID, Status, Date Added, Order ID.
    public IList<IList<string>> GetListRows()
    {
        return driver.FindElements(ListRows)
            .Select(row => (IList<string>)row.FindElements(By.TagName("td")).Take(4).Select(td => td.Text.Trim()).ToList())
            .ToList();
    }

    public bool IsOnReturnsList()
    {
        return driver.Url.Contains(_listRoute) && !driver.Url.Contains(_infoRoute) && !driver.Url.Contains(_formRoute)
            && !driver.Url.Contains(_successRoute);
    }

    // Clicks "View" on the first return row and waits for the return details.
    public void OpenFirstReturnFromList()
    {
        IWebElement view = wait.Until(d => d.FindElements(ListRows).Select(r => r.FindElements(RowViewButton).FirstOrDefault()).FirstOrDefault(v => v != null))
            ?? throw new NoSuchElementException("The returns list has no return with a \"View\" button.");
        ScrollIntoViewInstantly(view);
        view.Click();
        wait.Until(d => d.Url.Contains(_infoRoute) && d.FindElements(Content).Count > 0);
    }

    // Fields of the return form that are not shown (empty when the form is complete).
    public IList<string> GetMissingFields()
    {
        var missing = _fieldIds.Keys
            .Where(label => !driver.FindElements(By.Id(_fieldIds[label])).Any(e => e.Displayed))
            .ToList();
        if (driver.FindElements(ReasonRadios).Count != _reasonIds.Count)
        {
            missing.Add("Reason for Return");
        }

        if (driver.FindElements(OpenedYesRadio).Count == 0 || driver.FindElements(OpenedNoRadio).Count == 0)
        {
            missing.Add("Product is opened");
        }

        return missing;
    }

    // Links on the current page to the returns list that keep the customer_token ("" when there are none).
    public string DescribeReturnsListLinksWithSessionToken()
    {
        return string.Join(" | ", driver.FindElements(ReturnsListLinksWithToken)
            .Where(e => e.Displayed && !(e.GetDomAttribute("href") ?? "").Contains("returns.add"))
            .Select(e => $"\"{e.Text.Trim()}\" {e.GetDomAttribute("href")}"));
    }

    // The returns list text other than its heading and "Continue" button ("" when nothing else shows).
    public string GetEmptyListMessage()
    {
        string heading = driver.FindElements(By.CssSelector("#content h1")).FirstOrDefault()?.Text.Trim() ?? "";
        string text = GetContentText();
        if (heading.Length > 0 && text.StartsWith(heading))
        {
            text = text[heading.Length..];
        }

        return text.Replace("Continue", "").Trim();
    }

    private void ClickRadio(By radio)
    {
        IWebElement element = wait.Until(d => d.FindElement(radio));
        ScrollIntoViewInstantly(element);
        try
        {
            element.Click();
        }
        catch (Exception e) when (e is ElementClickInterceptedException or ElementNotInteractableException)
        {
            // The theme styles the radios with a label on top; a script click selects the same input.
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }
    }

    private static string FieldId(string fieldLabel)
    {
        return _fieldIds.TryGetValue(fieldLabel, out string? id)
            ? id
            : throw new ArgumentException($"The return form has no field \"{fieldLabel}\".");
    }

    private static string Normalise(string text)
    {
        return string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static string BaseUrl()
    {
        return ConfigManager.GetInstance().environmentSetting.Url.TrimEnd('/');
    }
}
