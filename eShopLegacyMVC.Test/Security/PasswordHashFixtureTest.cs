using System;
using System.IO;
using System.Text.Json;
using eShopLegacyMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Security
{
    // Existing Identity v2 hashes must verify under ASP.NET Core Identity and be flagged for rehash.
    [TestClass]
    public class PasswordHashFixtureTest
    {
        private static readonly ApplicationUser User = new ApplicationUser();

        private static (string hash, string password) Fixture()
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", "identity-v2-password-hash.json")));
            return (doc.RootElement.GetProperty("hash").GetString(), doc.RootElement.GetProperty("password").GetString());
        }

        [TestMethod]
        public void CommittedV2Hash_VerifiesForKnownPassword_AndRequestsRehash()
        {
            var (hash, password) = Fixture();

            var result = new PasswordHasher<ApplicationUser>().VerifyHashedPassword(User, hash, password);

            Assert.AreEqual(PasswordVerificationResult.SuccessRehashNeeded, result);
        }

        [TestMethod]
        public void CommittedV2Hash_FailsForWrongPassword()
        {
            var result = new PasswordHasher<ApplicationUser>().VerifyHashedPassword(User, Fixture().hash, "not-the-password");

            Assert.AreEqual(PasswordVerificationResult.Failed, result);
        }

        [TestMethod]
        public void V2Hash_HasVersionByteZeroAndExpectedLength()
        {
            var bytes = Convert.FromBase64String(Fixture().hash);

            Assert.AreEqual(0x00, bytes[0]);
            Assert.AreEqual(49, bytes.Length);
        }

        [TestMethod]
        public void FreshHash_IsV3AndVerifiesWithoutRehash()
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var (hash, password) = Fixture();

            var fresh = hasher.HashPassword(User, password);

            Assert.AreNotEqual(hash, fresh);
            Assert.AreEqual(0x01, Convert.FromBase64String(fresh)[0]);
            Assert.AreEqual(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(User, fresh, password));
        }
    }
}
