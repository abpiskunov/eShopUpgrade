using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models.Infrastructure
{
    // Code-based replacement for the <entityFramework> section that used to live in Web.config.
    public class CatalogDbConfiguration : DbConfiguration
    {
        public CatalogDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new SqlConnectionFactory());
        }
    }
}
