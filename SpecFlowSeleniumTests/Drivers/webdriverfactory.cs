using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

public class WebDriveFactory
{
    public static IWebDriver GetBrowser(string browser)
    {
        switch (browser)
        {
            case "Chrome":
                var chromeOptions = new ChromeOptions();
                return new ChromeDriver();
            case "FireFox":
                var firefoxOptions = new FirefoxOptions();
                return new FirefoxDriver();
            default:
                Console.WriteLine("this is not browser");
                return null;
        }
    }
}