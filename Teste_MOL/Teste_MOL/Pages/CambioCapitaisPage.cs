using OpenQA.Selenium;
using Teste_MOL.Utils;

namespace Teste_MOL.Pages;
public class CambioCapitaisPage
{
    private readonly IWebDriver _driver;

    public CambioCapitaisPage(IWebDriver driver)
    {
        _driver = driver;
    }

    public CotacaoMoedasPage IrParaCotacaoDeMoedas()
    {
        _driver.SafeClick(By.XPath("//a[.//div[contains(text(),'Cotação de moedas')]]"));
        return new CotacaoMoedasPage(_driver);
    }
}
