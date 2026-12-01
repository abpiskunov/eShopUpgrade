using log4net;
using log4net.Appender;
using System;
using System.IO;
using System.Linq;

namespace eShopLegacyMVC
{
    /// <summary>
    /// Lets the log4net file location be overridden with the LOG_DIRECTORY setting
    /// (app setting or environment variable); the log4Net.xml default is unchanged.
    /// </summary>
    public static class LogConfiguration
    {
        public const string SettingName = "LOG_DIRECTORY";

        public static string ResolveLogFile(string logDirectory, string configuredFile)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                return configuredFile;
            }

            return Path.Combine(Environment.ExpandEnvironmentVariables(logDirectory.Trim()), Path.GetFileName(configuredFile));
        }

        public static void Apply(string logDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                return;
            }

            var appender = LogManager.GetRepository().GetAppenders().OfType<FileAppender>().FirstOrDefault();
            if (appender == null)
            {
                return;
            }

            appender.File = ResolveLogFile(logDirectory, appender.File);
            appender.ActivateOptions();
        }
    }
}
