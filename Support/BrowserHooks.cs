using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using Reqnroll.BoDi;

namespace CorreiosAutomacao.Support;

[Binding]
public sealed class BrowserHooks(IObjectContainer container, ScenarioContext scenario)
{
    private IWebDriver? _driver;

    [BeforeScenario]
    public void OpenBrowser()
    {
        // Eager: does not wait for images and ads, only for the DOM to be ready.
        var options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
        options.AddArgument("--window-size=1280,900");
        if (!Settings.RealSite) options.AddArgument("--headless=new");

        _driver = new ChromeDriver(options);
        container.RegisterInstanceAs(_driver);
    }

    [AfterScenario]
    public void CloseBrowser()
    {
        if (_driver is null) return;
        try
        {
            if (scenario.TestError is not null) SaveScreenshot(_driver);
        }
        finally
        {
            _driver.Quit();
        }
    }

    private static void SaveScreenshot(IWebDriver driver)
    {
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "screenshots"));
        var file = Path.Combine(folder.FullName, $"failure-{DateTime.Now:yyyyMMdd-HHmmss}.png");
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(file);
        TestContext.AddTestAttachment(file, "Screen at the moment of the failure");
    }
}
