using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models
{
    // Code-based replacement for the <entityFramework> section of Web.config.
    public class CatalogDBConfiguration : DbConfiguration
    {
        public CatalogDBConfiguration()
        {
            SetProviderServices(SqlProviderServices.ProviderInvariantName, SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new SqlConnectionFactory());
        }
    }
}
