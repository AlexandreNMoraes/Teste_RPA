using OpenQA.Selenium;
using System.Globalization;
using Teste_MOL.Core.Driver;
using Teste_MOL.Core.Logging;
using Teste_MOL.Services;

Console.WriteLine("Iniciando RPA...");

try
{
    using IWebDriver driver = WebDriverFactory.CreateChrome();
    var logger = new ConsoleLogger();

    var service = new CotacaoMoedaService(driver, logger);
    var cotacoes = service.Executar();

    const int larguraLinha = 104;

    Console.WriteLine();
    Console.WriteLine(new string('=', larguraLinha));

    Console.WriteLine(
        $"{"MOEDA",-12} | " +
        $"{"COTAÇÃO COMPRA (R$)",20} | " +
        $"{"COTAÇÃO VENDA (R$)",20} | " +
        $"{"PARIDADE COMPRA",20} | " +
        $"{"PARIDADE VENDA",20}"
    );

    Console.WriteLine(new string('-', larguraLinha));

    foreach (var item in cotacoes)
    {
        Console.WriteLine(
            $"{item.Moeda,-12} | " +
            $"{item.CotacaoCompra.ToString("N6", CultureInfo.InvariantCulture),20} | " +
            $"{item.CotacaoVenda.ToString("N6", CultureInfo.InvariantCulture),20} | " +
            $"{item.ParidadeCompra.ToString("N6", CultureInfo.InvariantCulture),20} | " +
            $"{item.ParidadeVenda.ToString("N6", CultureInfo.InvariantCulture),20}"
        );
    }

    Console.WriteLine(new string('=', larguraLinha));

}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(ex.Message);
    Console.ResetColor();
}
finally
{
    Console.WriteLine("Execução finalizada.");
    Console.WriteLine("Pressione qualquer tecla para sair...");
    Console.ReadKey();
}
