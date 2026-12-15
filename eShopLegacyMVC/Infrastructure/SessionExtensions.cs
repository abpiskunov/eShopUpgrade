using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace eShopLegacyMVC.Infrastructure
{
    // Session values are stored as JSON strings (ASP.NET Core session only stores bytes).
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T GetObject<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}
