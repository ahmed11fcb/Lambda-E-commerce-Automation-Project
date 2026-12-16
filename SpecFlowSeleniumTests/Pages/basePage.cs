using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class BasePage
{
    public IWebDriver driver;
    public WebDriverWait wait;
    public BasePage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(this.driver,TimeSpan.FromSeconds(10));
    }

    public void ClickOnElement(By locator)
    {
        driver.FindElement(locator).Click();
    }

    public void EnterTextInElement(By Locator , string text)
    {
        driver.FindElement(Locator).SendKeys(text);
    }

    // The redesigned theme sets "scroll-behavior: smooth", so Selenium's own scroll-before-click
    // can fire while the page is still moving and the click is intercepted. Scroll instantly first.
    public void ScrollIntoViewInstantly(IWebElement element)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", element);
    }
}