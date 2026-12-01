using System;
using System.Globalization;
using System.IO;
using System.Net;
using Newtonsoft.Json.Linq;

namespace eShopLegacyMVC.Models.Infrastructure
{
    public interface IAccessTokenProvider
    {
        string GetAccessToken();
    }

    // Acquires a Microsoft Entra token for Azure SQL from the App Service managed identity endpoint
    // (IDENTITY_ENDPOINT / IDENTITY_HEADER), so no extra packages or secrets are needed on net472.
    public class ManagedIdentityTokenProvider : IAccessTokenProvider
    {
        public const string SqlResource = "https://database.windows.net/";
        private static readonly TimeSpan RefreshSkew = TimeSpan.FromMinutes(5);

        private readonly string clientId;
        private readonly object tokenLock = new object();
        private string cachedToken;
        private DateTimeOffset cachedExpiry = DateTimeOffset.MinValue;

        public ManagedIdentityTokenProvider(string clientId = null)
        {
            this.clientId = clientId;
        }

        public string GetAccessToken()
        {
            lock (tokenLock)
            {
                if (cachedToken == null || DateTimeOffset.UtcNow >= cachedExpiry - RefreshSkew)
                {
                    FetchToken();
                }
                return cachedToken;
            }
        }

        private void FetchToken()
        {
            var endpoint = Environment.GetEnvironmentVariable("IDENTITY_ENDPOINT");
            var header = Environment.GetEnvironmentVariable("IDENTITY_HEADER");
            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(header))
            {
                throw new InvalidOperationException(
                    "Managed identity is not available (IDENTITY_ENDPOINT/IDENTITY_HEADER not set). " +
                    "Enable the App Service managed identity, or set appSetting 'Sql:UseManagedIdentity' to false for local use.");
            }

            var uri = endpoint + "?api-version=2019-08-01&resource=" + Uri.EscapeDataString(SqlResource);
            if (!string.IsNullOrEmpty(clientId))
            {
                uri += "&client_id=" + Uri.EscapeDataString(clientId);
            }

            var request = (HttpWebRequest)WebRequest.Create(uri);
            request.Method = "GET";
            request.Headers["X-IDENTITY-HEADER"] = header;

            using (var response = request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                var json = JObject.Parse(reader.ReadToEnd());
                cachedToken = (string)json["access_token"];
                cachedExpiry = ParseExpiry((string)json["expires_on"]);
            }
        }

        // expires_on is epoch seconds on older endpoints and "MM/dd/yyyy HH:mm:ss +00:00" on 2019-08-01.
        public static DateTimeOffset ParseExpiry(string expiresOn)
        {
            if (long.TryParse(expiresOn, NumberStyles.Integer, CultureInfo.InvariantCulture, out var epoch))
            {
                return DateTimeOffset.FromUnixTimeSeconds(epoch);
            }
            if (DateTimeOffset.TryParse(expiresOn, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
            {
                return parsed;
            }
            return DateTimeOffset.UtcNow.AddMinutes(30);
        }
    }
}
