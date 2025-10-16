using System.Net;
using NUnit.Framework;
using Petstore.ApiTests.src.Models;
using Petstore.ApiTests.src.Assertions;
using System.Threading.Tasks;
using Petstore.ApiTests.src.Core;

namespace Petstore.ApiTests.Tests
{
    [TestFixture]
    [Category("Petstore")]
    public class PetCrudPositiveTests : ApiTestBase
    {
        private static Pet NewPet(long? id = null, string name = "beyza-kedisi", string status = "available")
            => new(id ?? NewId(), new Category(10, "cat"), name, new[] { "https://img" }, new[] { new Tag(1, "cute") }, status);

        [Test]
        public async Task Create_Then_Get_Should_Persist()
        {
            var pet = NewPet();
            var create = await Pets.CreateAsync(pet);
            Assert.That(create.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Create failed: {create.Content}");

            var (resp, data) = await Pets.GetAsync(pet.id);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Get failed: {resp.Content}");
            data.ShouldBe(pet);
        }

        [Test]
        public async Task Update_Should_Change_Name_And_Status()
        {
            var pet = NewPet(name: "n11-doggo", status: "available");
            var create = await Pets.CreateAsync(pet);
            Assert.That(create.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var updated = pet with { name = "n11-doggo-updated", status = "sold" };
            var put = await Pets.UpdateAsync(updated);
            Assert.That(put.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Update failed: {put.Content}");

            var (resp, data) = await Pets.GetAsync(pet.id);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            data.ShouldBe(updated);
        }

        [Test]
        public async Task Delete_Should_Remove_Resource()
        {
            var pet = NewPet(name: "to-be-deleted");
            var create = await Pets.CreateAsync(pet);
            Assert.That(create.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var del = await Pets.DeleteAsync(pet.id);
            Assert.That(del.StatusCode, Is.EqualTo(HttpStatusCode.OK), $"Delete failed: {del.Content}");
        }
    }
}
