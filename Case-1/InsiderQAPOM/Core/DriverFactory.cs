using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace InsiderQAPOM.Core
{
    public static class DriverFactory
    {
        public static IWebDriver Create(BrowserType browser)
        {
            switch (browser)
            {
                case BrowserType.FIREFOX:
                    new DriverManager().SetUpDriver(new FirefoxConfig());
                    var ffOpts = new FirefoxOptions();
                    ffOpts.AcceptInsecureCertificates = true;
                    return new FirefoxDriver(ffOpts);
                case BrowserType.CHROME:
                default:
                    new DriverManager().SetUpDriver(new ChromeConfig());
                    var chOpts = new ChromeOptions();
                    chOpts.AddArgument("--start-maximized");
                    chOpts.AddArgument("--disable-gpu");
                    chOpts.AddArgument("--no-sandbox");
                    chOpts.AcceptInsecureCertificates = true;
                    return new ChromeDriver(chOpts);
            }
        }
    }
}