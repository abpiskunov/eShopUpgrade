using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models.Infrastructure
{
    // Replaces the entityFramework section of Web.config, which is not read on .NET Core.
    public class CatalogDbConfiguration : DbConfiguration
    {
        public CatalogDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb"));
        }
    }
}
