using InsiderQAPOM.Core;
using OpenQA.Selenium;

namespace InsiderQAPOM.Pages
{
    public class HomePage(IWebDriver driver) : BasePage(driver)
    {
        private readonly By HeaderLogo = By.XPath("//*[@id=\"navigation\"]/div[2]/a[1]/img");
        private readonly By HomeLogoReel = By.Id("home_logo_reel");
        private readonly By WtCliAcceptBtn = By.Id("wt-cli-accept-btn");
        private readonly By CompanyMenu = By.XPath("//nav//a[contains(., 'Company')]");
        private readonly By CareersLink = By.XPath("//nav//a[contains(., 'Careers')]");

        public HomePage Go()
        {
            Driver.Navigate().GoToUrl(TestSettings.BaseUrl);
            Visible(HomeLogoReel); //Sadece ana sayfada var olan element
            Click(WtCliAcceptBtn);
            return this;
        }

        public bool IsLoaded() => Driver.Title.Contains("Insider", StringComparison.OrdinalIgnoreCase) || Els(HeaderLogo).Any();

        public CareersPage OpenCareersViaCompany()
        {
            Visible(CompanyMenu).Click();
            Click(CareersLink);
            return new CareersPage(Driver).WaitUntilLoaded();
        }
    }
}