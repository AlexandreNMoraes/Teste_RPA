using OpenQA.Selenium;
using Teste_MOL.Models;

namespace Teste_MOL.Pages;
public class ResultadoCotacoesPage
{
    private readonly IWebDriver _driver;

    public ResultadoCotacoesPage(IWebDriver driver)
    {
        _driver = driver;
    }

    public List<CotacaoMoedaDto> ObterCotacoes()
    {
        var lista = new List<CotacaoMoedaDto>();

        var linhas = _driver.FindElements(By.CssSelector("table tbody tr"));

        foreach (var linha in linhas)
        {
            var colunas = linha.FindElements(By.TagName("td"));

            lista.Add(new CotacaoMoedaDto
            {
                Moeda = colunas[1].Text,
                CotacaoCompra = decimal.Parse(colunas[2].Text),
                CotacaoVenda = decimal.Parse(colunas[3].Text),
                ParidadeCompra = decimal.Parse(colunas[4].Text),
                ParidadeVenda = decimal.Parse(colunas[5].Text)
            });
        }

        return lista;
    }
}