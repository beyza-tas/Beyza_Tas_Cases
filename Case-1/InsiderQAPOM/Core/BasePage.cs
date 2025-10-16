using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace InsiderQAPOM.Core
{
    public abstract class BasePage(IWebDriver driver)
    {
        protected readonly IWebDriver Driver = driver;
        protected readonly WebDriverWait Wait = new(driver, TestSettings.DefaultTimeout);

        protected IWebElement El(By by) => Wait.Until(ExpectedConditions.ElementExists(by));
        protected IWebElement Visible(By by) => Wait.Until(ExpectedConditions.ElementIsVisible(by));
        protected IReadOnlyCollection<IWebElement> Els(By by) => Driver.FindElements(by);
        protected void Click(By by) => Visible(by).Click();
        protected void Type(By by, string text)
        {
            var e = Visible(by);
            e.Clear();
            e.SendKeys(text);
        }

        public bool UrlContains(string fragment)
        => Wait.Until(d => d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }
}