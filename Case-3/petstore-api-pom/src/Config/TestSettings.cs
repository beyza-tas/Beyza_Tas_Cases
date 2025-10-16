using System;

namespace Petstore.ApiTests.src.Config
{
    public static class TestSettings
    {
        public static readonly string BaseUrl =
            Environment.GetEnvironmentVariable("PETSTORE_BASEURL") ?? "https://petstore.swagger.io/v2";

        public const int DefaultTimeoutMs = 30000;
    }
}
