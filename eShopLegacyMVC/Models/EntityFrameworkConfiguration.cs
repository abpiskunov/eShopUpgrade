using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace eShopLegacyMVC.Models
{
    // EF6 cannot read Web.config on .NET, so the provider is configured in code
    public class EntityFrameworkConfiguration : DbConfiguration
    {
        public EntityFrameworkConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new System.Data.Entity.Infrastructure.SqlConnectionFactory());
        }
    }
}
