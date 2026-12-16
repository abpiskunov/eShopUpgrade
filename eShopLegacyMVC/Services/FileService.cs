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

        public async Task UploadFileAsync(IFormFileCollection files)
        {
            // Async I/O cannot run under RunImpersonated's synchronous callback, so buffer the uploads first.
            var buffered = new List<(string Name, byte[] Content)>();
            foreach (var file in files)
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                buffered.Add((Path.GetFileName(file.FileName), ms.ToArray()));
            }

            Run(() =>
            {
                foreach (var (name, content) in buffered)
                {
                    File.WriteAllBytes(Path.Combine(configuration.BasePath, name), content);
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