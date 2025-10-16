using RestSharp;
using Petstore.ApiTests.src.Config;

namespace Petstore.ApiTests.src.Core
{
    public static class ApiClientFactory
    {
        public static RestClient Create(string? baseUrl = null, int timeoutMs = TestSettings.DefaultTimeoutMs)
        {
            RestClient client = new RestClient(baseUrl ?? TestSettings.BaseUrl);
            client.Timeout = timeoutMs;
            return client;
        }
    }
}