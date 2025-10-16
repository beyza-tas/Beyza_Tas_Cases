using System.Text.Json;

namespace Petstore.ApiTests.src.Utils
{
    public static class Json
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };
    }
}
