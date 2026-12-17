using CorreiosAutomacao.Pages;
using Reqnroll;

namespace CorreiosAutomacao.Steps;

[Binding]
public sealed class CorreiosSteps(HomePage home, PostalCodePage postalCode, TrackingPage tracking)
{
    [Given("que estou na tela inicial dos Correios")]
    [When("volto para a tela inicial")]
    public void OpenHome() => home.Open();

    [When("procuro pelo CEP {string}")]
    public void SearchPostalCode(string code)
    {
        home.GoToPostalCodeSearch();
        postalCode.Search(code);
    }

    [Then("o CEP não deve existir")] // check by id
    public void PostalCodeDoesNotExist() =>
        Assert.That(postalCode.Message, Does.Contain("Não há dados a serem exibidos"));

    // The site may append a complement to the street name (e.g. "lado ímpar"), hence StartWith.
    [Then("o endereço deve ser {string} em {string}")] // check by xpath
    public void AddressIs(string street, string city) => Assert.Multiple(() =>
    {
        Assert.That(postalCode.Street, Does.StartWith(street));
        Assert.That(postalCode.City, Is.EqualTo(city));
    });

    [When("procuro o código de rastreamento {string}")]
    public void SearchTracking(string code)
    {
        home.GoToTracking();
        tracking.Search(code);
    }

    [Then("o código não deve estar correto")] // check by css
    public void TrackingCodeIsWrong()
    {
        var (blocked, text) = tracking.ReadAnswer();
        if (blocked) Assert.Inconclusive($"The site security check blocked the search: {text}");

        Assert.That(text, Does.Match("(?i)não encontrado|inválid|incorret"));
    }
}
