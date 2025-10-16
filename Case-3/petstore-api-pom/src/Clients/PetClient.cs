using System.Text.Json;
using RestSharp;
using System.Threading.Tasks;
using Petstore.ApiTests.src.Core;
using Petstore.ApiTests.src.Models;

namespace Petstore.ApiTests.src.Clients
{
    public class PetClient
    {
        private readonly RestClient _client;
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public PetClient(RestClient? client = null)
        {
            _client = client ?? ApiClientFactory.Create();
        }

        public async Task<RestResponse> CreateAsync(Pet pet)
        {
            var req = new RestRequest("/pet", Method.POST).AddJsonBody(pet);
            return (RestResponse)await _client.ExecuteAsync(req);
        }

        public async Task<(IRestResponse resp, Pet? data)> GetAsync(long id)
        {
            var req = new RestRequest($"/pet/{id}", Method.GET);
            var resp = await _client.ExecuteAsync(req);
            Pet? pet = null;
            if (resp.IsSuccessful && resp.Content is not null)
                pet = JsonSerializer.Deserialize<Pet>(resp.Content, JsonOpts);
            return (resp, pet);
        }

        public async Task<RestResponse> UpdateAsync(Pet pet)
        {
            var req = new RestRequest("/pet", Method.PUT).AddJsonBody(pet);
            return (RestResponse)await _client.ExecuteAsync(req);
        }

        public async Task<RestResponse> DeleteAsync(long id)
        {
            var req = new RestRequest($"/pet/{id}", Method.DELETE);
            return (RestResponse)await _client.ExecuteAsync(req);
        }
    }
}
