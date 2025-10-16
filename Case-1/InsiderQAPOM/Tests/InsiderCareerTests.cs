using InsiderQAPOM.Core;
using InsiderQAPOM.Pages;
using NUnit.Framework;

namespace InsiderQAPOM.Tests
{
    public class InsiderCareerTests : BaseTest
    {
        [Test]
        [Category("Insider")]
        public void Insider_Career_QA_Flow_EndToEnd()
        {
            // 1) Visit https://useinsider.com/ and check Insider home page is opened or not
            var home = new HomePage(Driver).Go();
            Assert.IsTrue(home.IsLoaded(), "Home page did not load correctly");

            // 2) Select the “Company” menu in the navigation bar, select “Careers” and check Career
            var careers = home.OpenCareersViaCompany();
            Assert.Multiple(() =>
            {
                Assert.IsTrue(careers.HasLocations(), "Locations block missing on Careers page");
                Assert.IsTrue(careers.HasTeams(), "Teams block missing on Careers page");
                Assert.IsTrue(careers.HasLifeAtInsider(), "Life at Insider block missing on Careers page");
            });

            // 3) Go to https://useinsider.com/careers/quality-assurance/, click “See all QA jobs”, filter jobs by Location: “Istanbul, Turkey”, and Department: “Quality Assurance”, check the presence of the job list
            var qa = careers.OpenQaCareers()
            .ClickSeeAllJobsIfVisible()
            .ApplyFilters("Istanbul, Turkiye", "Quality Assurance");

            // 4) Check that all jobs’ Position contains “Quality Assurance”, Department contains “Quality Assurance”, and Location contains “Istanbul, Turkey”
            var jobDetails = qa.GetAllJobDetails();
            Assert.IsTrue(jobDetails.Any(), "No job details found after filtering");
            foreach (var jd in jobDetails)
            {
                Assert.AreEqual(jd.Title, "Software Quality Assurance Engineer (Remote)");
                Assert.AreEqual(jd.Department, "Quality Assurance");
                Assert.AreEqual(jd.Location, "Istanbul, Turkiye");
            }

            // 5) Click View Role and ensure Lever application page is opened
            string newUrl = qa.ClickFirstViewRoleAndGetNewUrl();
            StringAssert.Contains("lever.co", newUrl, "Not redirected to Lever domain");
        }
    }
}