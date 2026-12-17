using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models
{
    // Replaces the <entityFramework> section of the old Web.config.
    public class CatalogDbConfiguration : DbConfiguration
    {
        public CatalogDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new System.Data.Entity.Infrastructure.SqlConnectionFactory());
        }
    }
}
