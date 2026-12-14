using System;
using System.IO;
using Microsoft.AspNet.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace eShopLegacyMVC.Test.Security
{
    // Locks the Identity v2 hash format so the port can prove existing hashes still verify.
    [TestClass]
    public class PasswordHashFixtureTest
    {
        private static JObject Fixture() =>
            JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "identity-v2-password-hash.json")));

        [TestMethod]
        public void CommittedV2Hash_VerifiesForKnownPassword()
        {
            var fixture = Fixture();

            var result = new PasswordHasher().VerifyHashedPassword((string)fixture["hash"], (string)fixture["password"]);

            Assert.AreEqual(PasswordVerificationResult.Success, result);
        }

        [TestMethod]
        public void CommittedV2Hash_FailsForWrongPassword()
        {
            var result = new PasswordHasher().VerifyHashedPassword((string)Fixture()["hash"], "not-the-password");

            Assert.AreEqual(PasswordVerificationResult.Failed, result);
        }

        [TestMethod]
        public void V2Hash_HasVersionByteZeroAndExpectedLength()
        {
            var bytes = Convert.FromBase64String((string)Fixture()["hash"]);

            Assert.AreEqual(0x00, bytes[0]);
            Assert.AreEqual(49, bytes.Length);
        }

        [TestMethod]
        public void FreshHash_ProducesDifferentSaltedHashThatStillVerifies()
        {
            var hasher = new PasswordHasher();
            var fixture = Fixture();

            var fresh = hasher.HashPassword((string)fixture["password"]);

            Assert.AreNotEqual((string)fixture["hash"], fresh);
            Assert.AreEqual(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(fresh, (string)fixture["password"]));
        }
    }
}
