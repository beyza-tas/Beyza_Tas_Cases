using NUnit.Framework;
using RestSharp;
using Petstore.ApiTests.src.Core;
using System.Threading.Tasks;

namespace Petstore.ApiTests.Tests
{
    [TestFixture]
    [Category("Petstore")]
    public class PetCrudNegativeTests : ApiTestBase
    {
        [Test]
        public async Task Get_NonExisting_Should_404()
        {
            var nonExistingId = NewId();
            var (resp, _) = await Pets.GetAsync(nonExistingId);
            Assert.That((int)resp.StatusCode, Is.AnyOf(404, 400), $"Expected 404/400, got {(int)resp.StatusCode}: {resp.Content}");
        }

        [Test]
        public async Task Delete_NonExisting_Should_404()
        {
            var nonExistingId = NewId();
            var resp = await Pets.DeleteAsync(nonExistingId);
            Assert.That((int)resp.StatusCode, Is.AnyOf(404, 400), $"Expected 404/400, got {(int)resp.StatusCode}: {resp.Content}");
        }

        [Test]
        public async Task Create_InvalidBody_Should_400_Or_405_Or_415()
        {
            var client = ApiClientFactory.Create();
            var req = new RestRequest("/pet", Method.POST);

            req.AddHeader("Content-Type", "application/json");
            req.AddParameter("{ invalid-json ", "application/json");

            var resp = await client.ExecuteAsync(req);

            Assert.That((int)resp.StatusCode, Is.AnyOf(400, 405, 415),
                $"Expected 400/405/415, got {(int)resp.StatusCode}: {resp.Content}");
        }
    }
}
