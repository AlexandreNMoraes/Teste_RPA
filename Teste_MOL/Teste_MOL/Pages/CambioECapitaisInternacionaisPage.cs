using OpenQA.Selenium;
using Teste_MOL.Utils;

namespace Teste_MOL.Pages;

public class CambioECapitaisInternacionaisPage
{
    private readonly IWebDriver _driver;

    public CambioECapitaisInternacionaisPage(IWebDriver driver)
    {
        _driver = driver;
    }

    public CambioCapitaisPage IrParaConsultaDeCotacoes()
    {
        _driver.SafeClick(
            By.XPath("//a[.//div[contains(text(),'Câmbio e Capitais')]]")
        );

        return new CambioCapitaisPage(_driver);
    }
}
