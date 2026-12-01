using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure.Interception;
using System.Data.SqlClient;

namespace eShopLegacyMVC.Models.Infrastructure
{
    // Sets SqlConnection.AccessToken just before EF opens a connection, unless the connection string
    // already carries its own credentials (Integrated Security, User ID or Authentication).
    public class SqlAccessTokenInterceptor : IDbConnectionInterceptor
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<SqlConnection, object> OwnedTokens =
            new System.Runtime.CompilerServices.ConditionalWeakTable<SqlConnection, object>();

        private readonly IAccessTokenProvider tokenProvider;

        public SqlAccessTokenInterceptor(IAccessTokenProvider tokenProvider)
        {
            this.tokenProvider = tokenProvider;
        }

        public void Opening(DbConnection connection, DbConnectionInterceptionContext interceptionContext)
        {
            if (connection is SqlConnection sqlConnection && NeedsAccessToken(sqlConnection))
            {
                sqlConnection.AccessToken = tokenProvider.GetAccessToken();
                OwnedTokens.GetValue(sqlConnection, _ => new object());
            }
        }

        public void BeginningTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext) { }
        public void BeganTransaction(DbConnection connection, BeginTransactionInterceptionContext interceptionContext) { }
        public void Closing(DbConnection connection, DbConnectionInterceptionContext interceptionContext) { }
        public void Closed(DbConnection connection, DbConnectionInterceptionContext interceptionContext) { }
        public void ConnectionStringGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void ConnectionStringGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void ConnectionStringSetting(DbConnection connection, DbConnectionPropertyInterceptionContext<string> interceptionContext) { }
        public void ConnectionStringSet(DbConnection connection, DbConnectionPropertyInterceptionContext<string> interceptionContext) { }
        public void ConnectionTimeoutGetting(DbConnection connection, DbConnectionInterceptionContext<int> interceptionContext) { }
        public void ConnectionTimeoutGot(DbConnection connection, DbConnectionInterceptionContext<int> interceptionContext) { }
        public void DatabaseGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void DatabaseGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void DataSourceGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void DataSourceGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void Disposing(DbConnection connection, DbConnectionInterceptionContext interceptionContext) { }
        public void Disposed(DbConnection connection, DbConnectionInterceptionContext interceptionContext) { }
        public void EnlistingTransaction(DbConnection connection, EnlistTransactionInterceptionContext interceptionContext) { }
        public void EnlistedTransaction(DbConnection connection, EnlistTransactionInterceptionContext interceptionContext) { }
        public void Opened(DbConnection connection, DbConnectionInterceptionContext interceptionContext) { }
        public void ServerVersionGetting(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void ServerVersionGot(DbConnection connection, DbConnectionInterceptionContext<string> interceptionContext) { }
        public void StateGetting(DbConnection connection, DbConnectionInterceptionContext<ConnectionState> interceptionContext) { }
        public void StateGot(DbConnection connection, DbConnectionInterceptionContext<ConnectionState> interceptionContext) { }

        public static bool NeedsAccessToken(SqlConnection connection)
        {
            // Tokens we set are refreshed on every open (the provider caches); tokens set by others are left alone.
            if (!string.IsNullOrEmpty(connection.AccessToken) && !OwnedTokens.TryGetValue(connection, out _))
            {
                return false;
            }
            var builder = new SqlConnectionStringBuilder(connection.ConnectionString);
            return !builder.IntegratedSecurity
                && string.IsNullOrEmpty(builder.UserID)
                && builder.Authentication == SqlAuthenticationMethod.NotSpecified;
        }
    }

    // EF6 discovers this configuration automatically because it lives in the same assembly as the contexts.
    // Settings: Sql:UseManagedIdentity (true/false), Sql:ManagedIdentityClientId (user-assigned identity only).
    public class AppDbConfiguration : DbConfiguration
    {
        public AppDbConfiguration()
        {
            if (bool.TryParse(ConfigurationManager.AppSettings["Sql:UseManagedIdentity"], out var useManagedIdentity) && useManagedIdentity)
            {
                var clientId = ConfigurationManager.AppSettings["Sql:ManagedIdentityClientId"];
                AddInterceptor(new SqlAccessTokenInterceptor(new ManagedIdentityTokenProvider(clientId)));
            }
        }
    }
}
