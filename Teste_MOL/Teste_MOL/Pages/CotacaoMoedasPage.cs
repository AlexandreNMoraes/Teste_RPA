using OpenQA.Selenium;
using Teste_MOL.Utils;


namespace Teste_MOL.Pages;

public class CotacaoMoedasPage
{
    private readonly IWebDriver _driver;

    public CotacaoMoedasPage(IWebDriver driver)
    {
        _driver = driver;
    }

    public CotacoesPage IrParaConsultaDeCotacoes()
    {
        _driver.SafeClick(
            By.XPath("//a[.//div[contains(text(),'Consulta de cotações e boletins')]]")
        );

        return new CotacoesPage(_driver);
    }
}
