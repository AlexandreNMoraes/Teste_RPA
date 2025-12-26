using Microsoft.Extensions.Primitives;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Teste_MOL.Utils;

namespace Teste_MOL.Pages;
public class HomePage
{
    private readonly IWebDriver _driver;

    public HomePage(IWebDriver driver)
    {
        _driver = driver;
    }

    public void Acessar()
    {
        _driver.Navigate().GoToUrl("https://www.bcb.gov.br/");
    }

    public CambioECapitaisInternacionaisPage IrParaCambioECapitais()
    {
        _driver.SafeClick(By.LinkText("Estabilidade financeira"));

        return new CambioECapitaisInternacionaisPage(_driver);
    }
}
