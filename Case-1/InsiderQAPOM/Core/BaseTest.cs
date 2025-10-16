using NUnit.Framework;
using OpenQA.Selenium;

namespace InsiderQAPOM.Core
{
    [TestFixture]
    [Category("Insider")]
    public abstract class BaseTest
    {
        protected IWebDriver Driver;
        protected string ArtifactDir;

        [SetUp]
        public void SetUp()
        {
            Driver = DriverFactory.Create(TestSettings.Browser);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
            ArtifactDir = TestSettings.ArtifactsRoot;
        }

        [TearDown]
        public void TearDown()
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            if (outcome == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                try
                {
                    var path = Path.Combine(ArtifactDir, SafeFile(TestContext.CurrentContext.Test.Name) + ".png");
                    var ss = ((ITakesScreenshot)Driver).GetScreenshot();
                    File.WriteAllBytes(path, ss.AsByteArray);             // <- PNG baytlarını yaz
                    TestContext.AddTestAttachment(path, "Failure screenshot");

                }
                catch { /* ignore */ }
            }
            Driver?.Quit();
        }

        private static string SafeFile(string name)
        => string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
    }
}