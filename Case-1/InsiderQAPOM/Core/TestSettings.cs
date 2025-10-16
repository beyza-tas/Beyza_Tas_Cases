using NUnit.Framework;

namespace InsiderQAPOM.Core
{
    public enum BrowserType { CHROME, FIREFOX }

    public static class TestSettings
    {
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(20);
        public static readonly string BaseUrl = "https://useinsider.com/";
        public static readonly string QaBaseUrl = "https://useinsider.com/careers/quality-assurance/";

        public static BrowserType Browser
        {
            get
            {
                // Env var BROWSER takes precedence; fallback to CHROME
                var raw = Environment.GetEnvironmentVariable("BROWSER")?.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(raw)) return BrowserType.CHROME;
                return Enum.TryParse<BrowserType>(raw, out var b) ? b : BrowserType.CHROME;
            }
        }

        public static string ArtifactsRoot
        {
            get
            {
                var root = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                Directory.CreateDirectory(root);
                return root;
            }
        }
    }
}