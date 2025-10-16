using InsiderQAPOM.Core;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace InsiderQAPOM.Pages
{
    public class QaJobsPage(IWebDriver driver) : BasePage(driver)
    {
        private readonly By SeeAllQaJobs = By.XPath("//a[contains(., 'See all QA jobs')]");
        private readonly By AllOpenPositions = By.XPath(" //h3[text()='All open positions']");
        private readonly By LocationFilter = By.XPath("//*[@name='filter-by-location']");
        private readonly By DepartmentFilter = By.XPath("//*[@name='filter-by-department']");
        private readonly By JobCards = By.XPath("//*[@id='jobs-list']/div/div");
        private readonly By ViewRoleButton = By.XPath("//*[@id='jobs-list']/div/div/a");

        public QaJobsPage WaitUntilLoaded()
        {
            Wait.Until(d => d.Url.Contains("/careers/quality-assurance"));
            return this;
        }

        public QaJobsPage ClickSeeAllJobsIfVisible()
        {
            Click(SeeAllQaJobs);
            Visible(AllOpenPositions);
            return this;
        }

        public QaJobsPage ApplyFilters(string location, string department)
        {
            Thread.Sleep(10000);
            Visible(LocationFilter);
            var selectElementLocationFilter = new SelectElement(Driver.FindElement(LocationFilter));
            Thread.Sleep(10000);
            selectElementLocationFilter.SelectByText(location);
            Visible(DepartmentFilter);
            var selectElementDepartmentFilter = new SelectElement(Driver.FindElement(DepartmentFilter));
            Thread.Sleep(1000);
            selectElementDepartmentFilter.SelectByText(department);
            Thread.Sleep(1000);
            return this;
        }

        public record JobDetails(string Title, string Department, string Location);

        public IReadOnlyList<JobDetails> GetAllJobDetails()
        {
            Thread.Sleep(30000);
            Driver.FindElements(JobCards);
            Visible(JobCards);
            Thread.Sleep(5000);
            var cards = Els(JobCards).Where(e => e.Displayed).ToList();
            Thread.Sleep(5000);
            var details = cards.Select(card =>
            {
                var title = card.FindElements(By.XPath(".//p")).FirstOrDefault()?.Text.Trim() ?? string.Empty;
                var dept = card.FindElements(By.XPath(".//span")).FirstOrDefault()?.Text.Trim() ?? string.Empty;
                var loc = card.FindElements(By.XPath(".//div")).FirstOrDefault()?.Text.Trim() ?? string.Empty;

                return new JobDetails(title, dept, loc);
            }).ToList();

            return details;
        }

        public string ClickFirstViewRoleAndGetNewUrl()
        {
            Visible(JobCards);
            var cards = Els(JobCards).Where(e => e.Displayed).ToList();
            if (!cards.Any()) throw new NoSuchElementException("No job cards found to click View Role.");

            IWebElement btn = cards
                .SelectMany(c => c.FindElements(ViewRoleButton))
                .FirstOrDefault(e => e.Displayed && e.Enabled);

            if (btn == null)
            {
                btn = cards.First().FindElements(ViewRoleButton).FirstOrDefault();
                if (btn == null) throw new NoSuchElementException("ViewRole button not found in any job card.");
            }

            try
            {
                var actions = new Actions(Driver);
                actions.MoveToElement(btn).Perform();
            }
            catch
            {
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'auto',block:'center'});", btn);
            }

            Wait.Until(d => btn.Displayed && btn.Enabled);

            var currentHandles = new HashSet<string>(Driver.WindowHandles);
            btn.Click();

            Wait.Until(d => d.WindowHandles.Count > currentHandles.Count || d.Url.Contains("lever.co"));

            var target = Driver.WindowHandles.Except(currentHandles).FirstOrDefault();
            if (target != null)
            {
                Driver.SwitchTo().Window(target);
            }

            Wait.Until(d => d.Url.Contains("lever.co"));
            return Driver.Url;
        }
    }
}