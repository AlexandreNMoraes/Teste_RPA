using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System.Globalization;
using Teste_MOL.Models;

namespace Teste_MOL.Pages;

public class ConsultaCotacoesPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public ConsultaCotacoesPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
    }
    private By TabelaCotacoes =>
        By.XPath("//table[contains(@class,'table') or @border='1']");

    public List<CotacaoMoedaDto> ObterCotacoes()
    {
        var resultado = new List<CotacaoMoedaDto>();

        var tabela = _wait.Until(
            ExpectedConditions.ElementExists(TabelaCotacoes)
        );

        var linhas = tabela.FindElements(By.XPath(".//tr[position() > 1]"));

        foreach (var linha in linhas)
        {
            var colunas = linha.FindElements(By.TagName("td"));

            if (colunas.Count < 5)
                continue;

            resultado.Add(new CotacaoMoedaDto
            {
                Moeda = colunas[0].Text.Trim(),
                CotacaoCompra = ConverterDecimal(colunas[1].Text),
                CotacaoVenda = ConverterDecimal(colunas[2].Text),
                ParidadeCompra = ConverterDecimal(colunas[3].Text),
                ParidadeVenda = ConverterDecimal(colunas[4].Text)
            });
        }

        return resultado;
    }

    private decimal ConverterDecimal(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return 0m;

        valor = valor.Replace(".", "").Replace(",", ".");

        return decimal.Parse(valor, CultureInfo.InvariantCulture);
    }
}

