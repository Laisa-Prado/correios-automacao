using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CorreiosAutomacao.Pages;

public abstract class BasePage(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;

    /// <summary>Explicit wait: moves on as soon as the element shows up, no Thread.Sleep.</summary>
    protected IWebElement WaitVisible(By locator, TimeSpan timeout) =>
        Wait(timeout, $"Element did not show up: {locator}").Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;

    protected WebDriverWait Wait(TimeSpan timeout, string message)
    {
        var wait = new WebDriverWait(Driver, timeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(100),
            Message = message
        };
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait;
    }
}
