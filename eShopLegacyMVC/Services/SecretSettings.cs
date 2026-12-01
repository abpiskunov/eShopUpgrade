using System;
using System.Configuration;

namespace eShopLegacyMVC.Services
{
    // Resolves secrets that are kept empty in Web.config and supplied at deploy time
    // (App Service App Settings backed by Key Vault references).
    public static class SecretSettings
    {
        public static string Get(string configKey, string appServiceSettingName)
        {
            return FirstNonEmpty(
                ConfigurationManager.AppSettings[configKey],
                ConfigurationManager.AppSettings[appServiceSettingName],
                Environment.GetEnvironmentVariable("APPSETTING_" + appServiceSettingName),
                Environment.GetEnvironmentVariable(appServiceSettingName));
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }

            return null;
        }
    }
}
