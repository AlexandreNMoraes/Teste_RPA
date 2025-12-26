using OpenQA.Selenium;
using Teste_MOL.Core.Exceptions;
using Teste_MOL.Core.Logging;
using Teste_MOL.Models;
using Teste_MOL.Pages;

namespace Teste_MOL.Services;

public class CotacaoMoedaService
{
    private readonly IWebDriver _driver;
    private readonly ILogger _logger;

    public CotacaoMoedaService(IWebDriver driver, ILogger logger)
    {
        _driver = driver;
        _logger = logger;
    }

    public List<CotacaoMoedaDto> Executar()
    {
        try
        {
            _logger.Info("Acessando a tela de pesquisa...");

            var home = new HomePage(_driver);
            home.Acessar();

            var cotacoesPage = home
                .IrParaCambioECapitais()
                .IrParaConsultaDeCotacoes()
                .IrParaCotacaoDeMoedas()
                .IrParaConsultaDeCotacoes();

            _logger.Info("Acessado com sucesso!");

            _logger.Info("Pesquisando...");

            cotacoesPage.EntrarNoIframeConsulta();
            cotacoesPage.SelecionarOpcaoTodasMoedas();
            cotacoesPage.PreencherDataInicial(new DateTime(2025, 10, 01));
            cotacoesPage.SelecionarMoeda("EURO");
            cotacoesPage.ClicarPesquisar();

            _logger.Info("Pesquisa concluída com sucesso!");

            _logger.Info("Coletando dados...");

            cotacoesPage.EntrarNoIframeResultado();
            var listaCotacoes = cotacoesPage.ObterCotacoes();

            _logger.Info($"Dados coletados com sucesso! - ({listaCotacoes.Count} registros)");

            return listaCotacoes;
        }
        catch (Exception ex)
        {
            _logger.Error("Erro ao consultar cotações");
            throw new RpaException("Erro ao consultar cotações", ex);
        }
    }
}
