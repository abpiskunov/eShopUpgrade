using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace eShopLegacyMVC.Services
{
    public class FileService
    {
        private const int LOGON32_PROVIDER_DEFAULT = 0;
        private const int LOGON32_LOGON_NEWCREDENTIALS = 9;

        private readonly FileServiceConfiguration configuration;

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, out IntPtr phToken);

        public FileService(FileServiceConfiguration configuration)
        {
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static FileService Create(IConfiguration configuration) =>
            new FileService(new FileServiceConfiguration
            {
                BasePath = configuration["Files:BasePath"],
                ServiceAccountUsername = configuration["Files:ServiceAccountUsername"],
                ServiceAccountDomain = configuration["Files:ServiceAccountDomain"],
                ServiceAccountPassword = configuration["Files:ServiceAccountPassword"]
            });

        public IEnumerable<string> ListFiles() =>
            RunImpersonated(() => Directory.GetFiles(configuration.BasePath).Select(Path.GetFileName).ToList());

        public byte[] DownloadFile(string filename) =>
            RunImpersonated(() => File.ReadAllBytes(Path.Combine(configuration.BasePath, filename)));

        public void UploadFile(IFormFileCollection files) =>
            RunImpersonated(() =>
            {
                foreach (var file in files)
                {
                    var filename = Path.GetFileName(file.FileName);
                    var path = Path.Combine(configuration.BasePath, filename);

                    using (var fs = File.Create(path))
                    {
                        file.CopyTo(fs);
                    }
                }

                return true;
            });

        // Without a service account the work runs as the current identity, which needs no impersonation
        private T RunImpersonated<T>(Func<T> action)
        {
            if (string.IsNullOrEmpty(configuration.ServiceAccountUsername))
            {
                return action();
            }

            if (!OperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException("Impersonating a service account is only supported on Windows.");
            }

            using (var authToken = GetAuthToken(configuration.ServiceAccountUsername, configuration.ServiceAccountDomain, configuration.ServiceAccountPassword))
            {
                return WindowsIdentity.RunImpersonated(authToken, action);
            }
        }

        [System.Runtime.Versioning.SupportedOSPlatform("windows")]
        private static SafeAccessTokenHandle GetAuthToken(string username, string domain, string password)
        {
            if (!LogonUser(username, domain, password, LOGON32_LOGON_NEWCREDENTIALS, LOGON32_PROVIDER_DEFAULT, out IntPtr authToken))
            {
                throw new InvalidOperationException($"Unable to get auth token for service account {username} in domain {domain}");
            }

            return new SafeAccessTokenHandle(authToken);
        }
    }
}
