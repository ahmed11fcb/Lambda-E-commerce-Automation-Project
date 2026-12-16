using System.Collections.ObjectModel;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

// Thin wrapper over WebDriver: starting a browser, resolving plan targets, waiting for the page.
public sealed class Browser : IDisposable
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public IWebDriver Driver { get; }
    public string Description { get; }

    public Browser(string name, bool headless)
    {
        Driver = name.ToLowerInvariant() switch
        {
            "chrome" => new ChromeDriver(Chromium(new ChromeOptions(), headless)),
            "edge" => new EdgeDriver(Chromium(new EdgeOptions(), headless)),
            "firefox" => new FirefoxDriver(FirefoxOpts(headless)),
            _ => throw new ArgumentException($"Unknown browser \"{name}\" - use Chrome, Edge or Firefox."),
        };

        if (!headless)
        {
            Driver.Manage().Window.Maximize();
        }

        var version = (Driver as IHasCapabilities)?.Capabilities.GetCapability("browserVersion");
        Description = $"{name} {version}{(headless ? " (headless)" : "")}";
    }

    // Call after a page has loaded - right after Maximize() the window is still resizing.
    public string DescribeWithViewport() => Description + ", viewport " + ((IJavaScriptExecutor)Driver).ExecuteScript(
        "return innerWidth + 'x' + innerHeight + ' CSS px @ ' + devicePixelRatio + 'x (screen ' + screen.width + 'x' + screen.height + ')'");

    private static T Chromium<T>(T options, bool headless) where T : ChromiumOptions
    {
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1366,900");
        }

        return options;
    }

    private static FirefoxOptions FirefoxOpts(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless)
        {
            options.AddArgument("-headless");
            options.AddArgument("--width=1366");
            options.AddArgument("--height=900");
        }

        return options;
    }

    public void Screenshot(string path)
    {
        ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(path);
    }

    public void WaitForReady()
    {
        try
        {
            new WebDriverWait(Driver, Timeout).Until(d =>
                ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
        }
        catch (WebDriverTimeoutException)
        {
            // A page that never settles is still worth checking; the checks will say what is wrong.
        }

        Thread.Sleep(300);
    }

    // Waits for at least one displayed match, then returns the one the target asks for.
    public IWebElement Find(Target target, TimeSpan? timeout = null)
    {
        IWebElement? found = null;
        try
        {
            new WebDriverWait(Driver, timeout ?? Timeout).Until(_ =>
            {
                var matches = FindAll(target);
                found = matches.Count > target.Index ? matches[target.Index] : null;
                return found != null;
            });
        }
        catch (WebDriverTimeoutException)
        {
            throw new NoSuchElementException($"No visible element for {target} after {(timeout ?? Timeout).TotalSeconds:0}s.");
        }

        return found!;
    }

    // Displayed matches only. For text targets, an element that merely contains another match
    // (a wrapper div around the button) is dropped, so the innermost element is used.
    public List<IWebElement> FindAll(Target target)
    {
        ReadOnlyCollection<IWebElement> raw;
        try
        {
            raw = Driver.FindElements(ToBy(target));
        }
        catch (StaleElementReferenceException)
        {
            return new List<IWebElement>();
        }

        var shown = target.IncludeHidden ? raw.ToList() : raw.Where(IsDisplayed).ToList();
        if (target.Text == null || shown.Count < 2)
        {
            return shown;
        }

        var js = (IJavaScriptExecutor)Driver;
        return shown.Where(outer => !shown.Any(inner =>
            !ReferenceEquals(inner, outer) && !inner.Equals(outer)
            && js.ExecuteScript("return arguments[0].contains(arguments[1])", outer, inner) is true)).ToList();
    }

    private static bool IsDisplayed(IWebElement element)
    {
        try
        {
            return element.Displayed;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    public static By ToBy(Target target)
    {
        if (target.Css != null)
        {
            return By.CssSelector(target.Css);
        }

        if (target.Xpath != null)
        {
            return By.XPath(target.Xpath);
        }

        if (target.Text == null)
        {
            throw new ArgumentException("A target needs css, xpath or text.");
        }

        string tag = target.Tag ?? "*";
        string literal = XPathLiteral(target.Text);
        string text = target.Contains ? $"contains(normalize-space(.), {literal})" : $"normalize-space(.)={literal}";
        string attributes = string.Join(" or ", new[] { "value", "placeholder", "aria-label", "title", "alt" }
            .Select(a => target.Contains ? $"contains(@{a}, {literal})" : $"@{a}={literal}"));
        return By.XPath($"//{tag}[{text} or {attributes}]");
    }

    private static string XPathLiteral(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        if (!value.Contains('"'))
        {
            return $"\"{value}\"";
        }

        return "concat('" + value.Replace("'", "', \"'\", '") + "')";
    }

    public void Hover(IWebElement element)
    {
        new Actions(Driver).MoveToElement(element).Perform();
    }

    public void SendKeysToPage(string keys)
    {
        new Actions(Driver).SendKeys(keys).Perform();
    }

    public void Dispose()
    {
        try
        {
            Driver.Quit();
        }
        catch (WebDriverException)
        {
        }

        Driver.Dispose();
    }
}
