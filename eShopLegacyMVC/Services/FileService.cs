using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32.SafeHandles;

namespace eShopLegacyMVC.Services
{
    public class InvalidFilenameException : Exception
    {
        public InvalidFilenameException(string message) : base(message) { }
    }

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

        public static FileService Create(IConfiguration config) =>
            new FileService(new FileServiceConfiguration
            {
                BasePath = config["Files:BasePath"],
                ServiceAccountUsername = config["Files:ServiceAccountUsername"],
                ServiceAccountDomain = config["Files:ServiceAccountDomain"],
                ServiceAccountPassword = config["Files:ServiceAccountPassword"]
            });

        public IEnumerable<string> ListFiles()
        {            return RunImpersonated(() => Directory.GetFiles(configuration.BasePath).Select(Path.GetFileName).ToList());
        }

        public byte[] DownloadFile(string filename)
        {            return RunImpersonated(() =>
            {
                if (string.IsNullOrEmpty(filename))
                {
                    throw new InvalidFilenameException("A file name is required.");
                }

                var root = Path.GetFullPath(configuration.BasePath);
                if (!root.EndsWith(Path.DirectorySeparatorChar))
                {
                    root += Path.DirectorySeparatorChar;
                }

                var path = Path.GetFullPath(Path.Combine(root, filename));
                var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                if (!path.StartsWith(root, comparison))
                {
                    throw new InvalidFilenameException("The file is outside the allowed directory.");
                }

                return File.ReadAllBytes(path);
            });
        }

        public void UploadFile(IFormFileCollection files)
        {            RunImpersonated(() =>
            {
                for (var i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var filename = Path.GetFileName(file.FileName);
                    var path = Path.Combine(configuration.BasePath, filename);

                    using (var fs = File.Create(path))
                    {
                        file.CopyTo(fs);
                    }
                }
                return true;
            });
        }

        private T RunImpersonated<T>(Func<T> action)
        {
            if (!OperatingSystem.IsWindows())
            {
                if (!string.IsNullOrEmpty(configuration.ServiceAccountUsername))
                {
                    throw new PlatformNotSupportedException("Impersonating a service account requires Windows.");
                }

                return action();
            }

            if (string.IsNullOrEmpty(configuration.ServiceAccountUsername))
            {
                using (var current = WindowsIdentity.GetCurrent())
                {
                    return WindowsIdentity.RunImpersonated(current.AccessToken, action);
                }
            }

            var token = GetAuthToken(configuration.ServiceAccountUsername, configuration.ServiceAccountDomain, configuration.ServiceAccountPassword);
            using (var handle = new SafeAccessTokenHandle(token))
            {
                return WindowsIdentity.RunImpersonated(handle, action);
            }
        }
        private IntPtr GetAuthToken(string username, string domain, string password)
        {
            if (!LogonUser(username, domain, password, LOGON32_LOGON_NEWCREDENTIALS, LOGON32_PROVIDER_DEFAULT, out IntPtr authToken))
            {
                throw new InvalidOperationException($"Unable to get auth token for service account {username} in domain {domain}");
            }

            return authToken;
        }
    }
}