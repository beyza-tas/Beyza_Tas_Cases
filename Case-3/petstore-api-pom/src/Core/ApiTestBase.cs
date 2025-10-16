using NUnit.Framework;
using Petstore.ApiTests.src.Clients;
using System;

namespace Petstore.ApiTests.src.Core
{
    public abstract class ApiTestBase
    {
        protected PetClient Pets = null!;
        protected static readonly Random Rng = new();

        [SetUp]
        public void BaseSetup()
        {
            Pets = new PetClient();
        }

        protected static long NewId() =>
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() * 1000 + Rng.Next(1000, 9999);
    }
}
