using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        private static readonly HttpClient httpClient = new HttpClient();

        private int? _zipCode = null;

        // Looked up on demand from a service, not a column of the Identity schema.
        [NotMapped]
        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    var zipCode = httpClient.GetStringAsync(uri).GetAwaiter().GetResult();
                    _zipCode = int.Parse(zipCode);
                }
                return _zipCode;
            }
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
