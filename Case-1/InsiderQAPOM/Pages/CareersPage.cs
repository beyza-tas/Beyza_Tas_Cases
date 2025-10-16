using InsiderQAPOM.Core;
using OpenQA.Selenium;

namespace InsiderQAPOM.Pages
{
    public class CareersPage(IWebDriver driver) : BasePage(driver)
    {
        private readonly By LocationsBlock = By.Id("career-our-location");
        private readonly By TeamsBlock = By.Id("career-find-our-calling");
        private readonly By LifeAtInsiderBlock = By.XPath(" //h2[text()='Life at Insider']");

        public CareersPage WaitUntilLoaded()
        {
            Wait.Until(d => d.Url.Contains("/careers"));
            return this;
        }

        public bool HasLocations()
        {
            return Els(LocationsBlock).Any();
        }

        public bool HasTeams()
        {
            return Els(TeamsBlock).Any();
        }

        public bool HasLifeAtInsider()
        {
            return Els(LifeAtInsiderBlock).Any();
        }

        public QaJobsPage OpenQaCareers()
        {
            Driver.Navigate().GoToUrl(TestSettings.QaBaseUrl);
            return new QaJobsPage(Driver).WaitUntilLoaded();
        }
    }
}
