using NUnit.Framework;
using Petstore.ApiTests.src.Models;

namespace Petstore.ApiTests.src.Assertions
{
    public static class PetAssertions
    {
        public static void ShouldBe(this Pet? actual, Pet expected)
        {
            Assert.That(actual, Is.Not.Null, "Pet null döndü");
            Assert.Multiple(() =>
            {
                Assert.That(actual!.id, Is.EqualTo(expected.id));
                Assert.That(actual.name, Is.EqualTo(expected.name));
                Assert.That(actual.status, Is.EqualTo(expected.status));
            });
        }
    }
}
