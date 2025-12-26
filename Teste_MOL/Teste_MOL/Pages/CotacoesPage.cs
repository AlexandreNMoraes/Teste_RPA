using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Globalization;
using Teste_MOL.Models;

public class CotacoesPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public CotacoesPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
    }

    private By IframeConsulta =>
        By.CssSelector("iframe[src*='ptax_internet']");
    private By RadioTodasMoedasUmaData =>
        By.XPath("//input[@name='RadOpcao' and @value='2']");
    private By InputDataInicial =>
        By.Id("DATAINI");
    private By SelectMoeda =>
        By.Name("ChkMoeda");
    private By BotaoPesquisar =>
        By.XPath("//input[@value='Pesquisar']");
    private By IframeResultado =>
        By.CssSelector("iframe[src*='consultaBoletim']");
    private By TabelaCotacoes =>
         By.XPath("//table[contains(@class,'tabela')]");


    #region Filtros
    public void EntrarNoIframeConsulta()
    {
        _driver.SwitchTo().DefaultContent();

        var iframe = _wait.Until(
            ExpectedConditions.ElementExists(IframeConsulta)
        );

        _driver.SwitchTo().Frame(iframe);
    }
    public void SelecionarOpcaoTodasMoedas()
    {
        var radio = _wait.Until(
            ExpectedConditions.ElementExists(RadioTodasMoedasUmaData)
        );

        ((IJavaScriptExecutor)_driver)
            .ExecuteScript(
                "arguments[0].checked = true; arguments[0].onclick();",
                radio
            );
    }
    public void PreencherDataInicial(DateTime data)
    {
        var input = _wait.Until(
            ExpectedConditions.ElementExists(InputDataInicial)
        );
        input.Click();

        ((IJavaScriptExecutor)_driver)
            .ExecuteScript("arguments[0].value = '';", input);

        input.SendKeys(data.ToString("ddMMyyyy"));
    }
    public void SelecionarMoeda(string moeda)
    {
        var combo = _wait.Until(
            ExpectedConditions.ElementExists(SelectMoeda)
        );

        var select = new SelectElement(combo);

        var textoEsperado = moeda.Trim().ToUpper();

        var option = select.Options
            .FirstOrDefault(o => o.Text.Trim().ToUpper() == textoEsperado);

        if (option == null)
            throw new Exception($"Moeda '{moeda}' não encontrada no combo.");

        select.SelectByText(option.Text);
    }
    #endregion

    public void ClicarPesquisar()
    {
        var botao = _wait.Until(
            ExpectedConditions.ElementToBeClickable(BotaoPesquisar)
        );

        botao.Click();
    }

    #region Resgatar_Valor
    public void EntrarNoIframeResultado()
    {
        _driver.SwitchTo().DefaultContent();

        _wait.Until(
            ExpectedConditions.FrameToBeAvailableAndSwitchToIt(IframeResultado)
        );
    }
    private By LinhasCotacao =>
    By.XPath(
        "//table[contains(@class,'tabela')]//tr[" +
        "contains(@class,'fundoPadraoBClaro2') or " +
        "contains(@class,'fundoPadraoBClaro3')" +
        "]"
    );
    public List<CotacaoMoedaDto> ObterCotacoes()
    {
        var resultado = new List<CotacaoMoedaDto>();

        var tabela = _wait.Until(
            ExpectedConditions.ElementExists(TabelaCotacoes)
        );

        var linhas = _wait.Until(
             ExpectedConditions.PresenceOfAllElementsLocatedBy(LinhasCotacao)
         );

        foreach (var linha in linhas)
        {
            var colunas = linha.FindElements(By.TagName("td"));

            if (colunas.Count < 7)
                continue;

            resultado.Add(new CotacaoMoedaDto
            {
                Moeda = colunas[2].Text.Trim(),
                CotacaoCompra = ConverterDecimal(colunas[3].Text),
                CotacaoVenda = ConverterDecimal(colunas[4].Text),
                ParidadeCompra = ConverterDecimal(colunas[5].Text),
                ParidadeVenda = ConverterDecimal(colunas[6].Text)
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
    #endregion
}
