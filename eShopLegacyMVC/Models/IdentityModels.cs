using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        private int? _zipCode = null;

        [NotMapped]
        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    using (var client = new HttpClient())
                    {
                        var zipCode = client.GetStringAsync(uri).GetAwaiter().GetResult();
                        _zipCode = int.Parse(zipCode);
                    }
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

    // Identity 2 created its database on first use; EF Core needs it done explicitly.
    public class IdentityDatabaseInitializer
    {
        private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        private bool created;

        public async Task EnsureCreatedAsync(ApplicationDbContext db)
        {
            if (created)
            {
                return;
            }

            await gate.WaitAsync();
            try
            {
                if (!created)
                {
                    await db.Database.EnsureCreatedAsync();
                    created = true;
                }
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
