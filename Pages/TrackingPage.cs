using CorreiosAutomacao.Support;
using OpenQA.Selenium;

namespace CorreiosAutomacao.Pages;

public sealed class TrackingPage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By CodeInput = By.Id("objeto");
    private static readonly By SearchButton = By.Id("b-pesquisar");
    private static readonly By AlertMessage = By.CssSelector("#alerta.aberto .msg");
    private static readonly By SecurityMessage = By.CssSelector(".campos.captcha .mensagem");

    public void Search(string code)
    {
        WaitVisible(CodeInput, Settings.PageTimeout).SendKeys(code);
        Driver.FindElement(SearchButton).Click();
    }

    /// <summary>Returns the search answer, or reports that the security check blocked the automation.</summary>
    public (bool Blocked, string Text) ReadAnswer() =>
        Wait(Settings.ResultTimeout, "The tracking search did not answer.").Until(d =>
        {
            var security = d.FindElement(SecurityMessage).Text;
            if (security.Contains("Não foi possível concluir") || security.Contains("indisponível"))
                return Tuple.Create(true, security);

            var alert = d.FindElement(AlertMessage).Text;
            return alert.Length > 0 && !alert.StartsWith("Buscando") ? Tuple.Create(false, alert) : null;
        })!.ToValueTuple();
}
