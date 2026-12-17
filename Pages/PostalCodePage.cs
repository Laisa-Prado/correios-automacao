using CorreiosAutomacao.Support;
using OpenQA.Selenium;

namespace CorreiosAutomacao.Pages;

public sealed class PostalCodePage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By SearchInput = By.Id("endereco");
    private static readonly By CaptchaInput = By.Id("captcha");
    private static readonly By SearchButton = By.Id("btn_pesquisar");
    private static readonly By ResultMessage = By.Id("mensagem-resultado");
    private static readonly By StreetCell = By.XPath("//table[@id='resultado-DNEC']/tbody/tr[1]/td[1]");
    private static readonly By CityCell = By.XPath("//table[@id='resultado-DNEC']/tbody/tr[1]/td[3]");

    public void Search(string postalCode)
    {
        WaitVisible(SearchInput, Settings.PageTimeout).SendKeys(postalCode);

        if (Settings.RealSite)
        {
            // The captcha exists to block bots: a person types the text and clicks Buscar.
            Driver.FindElement(CaptchaInput).Click();
            TestContext.Progress.WriteLine($">> CEP {postalCode}: type the captcha and click Buscar.");
        }
        else
        {
            Driver.FindElement(SearchButton).Click();
        }
    }

    public string Message => WaitVisible(ResultMessage, Settings.ResultTimeout).Text;
    public string Street => WaitVisible(StreetCell, Settings.ResultTimeout).Text;
    public string City => WaitVisible(CityCell, Settings.ResultTimeout).Text;
}
