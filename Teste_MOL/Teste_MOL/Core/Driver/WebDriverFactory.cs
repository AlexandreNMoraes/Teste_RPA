using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager;

namespace Teste_MOL.Core.Driver;
public static class WebDriverFactory
{
    public static IWebDriver CreateChrome()
    {
        new DriverManager().SetUpDriver(new ChromeConfig());

        var options = new ChromeOptions();

        options.AddArgument("--start-maximized");
        options.AddArgument("--headless=new");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        return new ChromeDriver(options);
    }
}
