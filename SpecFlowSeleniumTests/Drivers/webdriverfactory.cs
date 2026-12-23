using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

public class WebDriveFactory
{
    // Headless runs (CI) get a fixed 1920x1080 window: Maximize() has no screen to fill there.
    public static IWebDriver GetBrowser(string browser, bool headless = false)
    {
        switch (browser)
        {
            case "Chrome":
                var chromeOptions = new ChromeOptions();
                if (headless)
                {
                    chromeOptions.AddArguments("--headless=new", "--window-size=1920,1080", "--disable-dev-shm-usage");
                }
                return new ChromeDriver(chromeOptions);
            case "FireFox":
                var firefoxOptions = new FirefoxOptions();
                if (headless)
                {
                    firefoxOptions.AddArguments("-headless", "--width=1920", "--height=1080");
                }
                return new FirefoxDriver(firefoxOptions);
            default:
                Console.WriteLine("this is not browser");
                return null;
        }
    }
}