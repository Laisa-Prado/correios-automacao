using CorreiosAutomacao.Support;
using OpenQA.Selenium;

namespace CorreiosAutomacao.Pages;

public sealed class HomePage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By TrackingInput = By.Id("objetos");
    private static readonly By TrackingForm = By.CssSelector("form:has(#objetos)");
    private static readonly By PostalCodeLink = By.XPath("//a[contains(@href,'buscacepinter')]");

    public void Open()
    {
        Driver.Navigate().GoToUrl(Settings.HomeUrl);
        WaitVisible(TrackingInput, Settings.PageTimeout);
    }

    // The home page links open a new tab. Navigating to their target keeps a single tab.
    public void GoToPostalCodeSearch() => GoTo(PostalCodeLink, "href");

    public void GoToTracking() => GoTo(TrackingForm, "action");

    private void GoTo(By locator, string property)
    {
        var url = Driver.FindElement(locator).GetDomProperty(property)
            ?? throw new InvalidOperationException($"No URL found in {locator}.");
        Driver.Navigate().GoToUrl(url);
    }
}
