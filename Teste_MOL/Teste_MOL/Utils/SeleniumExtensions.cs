using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace Teste_MOL.Utils;
public static class SeleniumExtensions
{
    public static void SafeClick(this IWebDriver driver, By by, int timeout = 15)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));
        var element = wait.Until(ExpectedConditions.ElementToBeClickable(by));

        try
        {
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            ((IJavaScriptExecutor)driver)
                .ExecuteScript("arguments[0].click();", element);
        }
    }
}
