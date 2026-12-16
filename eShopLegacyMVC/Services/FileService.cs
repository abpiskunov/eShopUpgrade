using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Threading.Tasks;

namespace eShopLegacyMVC.Services
{
    public class FileService
    {
        private const int LOGON32_PROVIDER_DEFAULT = 0;
        private const int LOGON32_LOGON_NEWCREDENTIALS = 9;

        private readonly FileServiceConfiguration configuration;

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, out IntPtr phToken);

        public FileService(IOptions<FileServiceConfiguration> options)
        {
            this.configuration = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        public IEnumerable<string> ListFiles()
        {
            return Run(() => Directory.GetFiles(configuration.BasePath).Select(Path.GetFileName).ToList());
        }

        public byte[] DownloadFile(string filename)
        {
            return Run(() =>
            {
                var path = Path.Combine(configuration.BasePath, Path.GetFileName(filename));
                return File.ReadAllBytes(path);
            });
        }

        public Task UploadFileAsync(IFormFileCollection files)
        {
            return RunAsync(async () =>
            {
                foreach (var file in files)
                {
                    var path = Path.Combine(configuration.BasePath, Path.GetFileName(file.FileName));
                    using var fs = File.Create(path);
                    await file.CopyToAsync(fs);
                }

                return 0;
            });
        }

        private T Run<T>(Func<T> action)
        {
            if (string.IsNullOrEmpty(configuration.ServiceAccountUsername))
            {
                // The original impersonated the current identity, which is the process identity.
                return action();
            }

            if (!OperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException("Service account impersonation is only supported on Windows.");
            }

            return RunAsServiceAccount(action);
        }

        private Task<T> RunAsync<T>(Func<Task<T>> action)
        {
            if (string.IsNullOrEmpty(configuration.ServiceAccountUsername))
            {
                return action();
            }

            if (!OperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException("Service account impersonation is only supported on Windows.");
            }

            return RunAsServiceAccountAsync(action);
        }

        [SupportedOSPlatform("windows")]
        private async Task<T> RunAsServiceAccountAsync<T>(Func<Task<T>> action)
        {
            using var token = GetAuthToken(configuration.ServiceAccountUsername, configuration.ServiceAccountDomain, configuration.ServiceAccountPassword);
            return await WindowsIdentity.RunImpersonatedAsync(token, action);
        }

        [SupportedOSPlatform("windows")]
        private T RunAsServiceAccount<T>(Func<T> action)
        {
            using var token = GetAuthToken(configuration.ServiceAccountUsername, configuration.ServiceAccountDomain, configuration.ServiceAccountPassword);
            return WindowsIdentity.RunImpersonated(token, action);
        }
        [SupportedOSPlatform("windows")]
        private SafeAccessTokenHandle GetAuthToken(string username, string domain, string password)
        {
            if (!LogonUser(username, domain, password, LOGON32_LOGON_NEWCREDENTIALS, LOGON32_PROVIDER_DEFAULT, out IntPtr authToken))
            {
                throw new InvalidOperationException($"Unable to get auth token for service account {username} in domain {domain}");
            }

            return new SafeAccessTokenHandle(authToken);
        }
    }
}