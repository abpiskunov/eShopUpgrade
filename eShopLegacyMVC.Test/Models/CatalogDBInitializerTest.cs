using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;

namespace eShopLegacyMVC.Test.Models
{
    [TestClass]
    public class CatalogDBInitializerTest
    {
        private class ScratchCatalogDBContext : CatalogDBContext
        {
            public ScratchCatalogDBContext(string connectionString) : base(connectionString) { }
        }

        // Runs against a throwaway LocalDB database (developer/CI machines only; never the deployed app).
        [TestMethod]
        public void Initializer_CreatesAndSeedsEmptyDatabase()
        {
            var dbName = "eShopInitializerTest_" + Guid.NewGuid().ToString("N");
            var connectionString = $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={dbName};Integrated Security=True;MultipleActiveResultSets=True";

            // Create the initializer first so EF loads the web assembly's DbConfiguration before any context.
            var initializer = new CatalogDBInitializer(new CatalogItemHiLoGenerator());
            try
            {
                using (var probe = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Connection Timeout=15"))
                {
                    try { probe.Open(); }
                    catch (SqlException) { Assert.Inconclusive("LocalDB is not available on this machine."); }
                }

                using (var context = new ScratchCatalogDBContext(connectionString))
                {
                    Assert.IsFalse(context.Database.Exists());

                    initializer.InitializeDatabase(context);

                    Assert.IsTrue(context.Database.Exists());
                    Assert.IsTrue(context.CatalogTypes.Any());
                    Assert.IsTrue(context.CatalogBrands.Any());
                    Assert.IsTrue(context.CatalogItems.Any());
                }
            }
            finally
            {
                SqlConnection.ClearAllPools();
                using (var context = new ScratchCatalogDBContext(connectionString))
                {
                    try { context.Database.Delete(); } catch (SqlException) { }
                }
            }
        }
    }
}
