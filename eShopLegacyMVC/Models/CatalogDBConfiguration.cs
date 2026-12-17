using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models
{
    // EF6 on .NET has no Web.config entityFramework section, so the SQL Server provider is registered in code.
    public class CatalogDBConfiguration : DbConfiguration
    {
        public CatalogDBConfiguration()
        {
            SetProviderServices(SqlProviderServices.ProviderInvariantName, SqlProviderServices.Instance);
        }
    }
}
