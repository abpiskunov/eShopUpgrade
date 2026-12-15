using Microsoft.AspNetCore.Identity;
using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration;
using System.IO;
using System.Net.Http;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Identity 2 stores the lockout end as a UTC DateTime in this column
        public DateTime? LockoutEndDateUtc { get; set; }

        private int? _zipCode = null;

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

    // Maps the existing ASP.NET Identity 2 tables. The schema is owned elsewhere and is never created or altered from here.
    [DbConfigurationType(typeof(EntityFrameworkConfiguration))]
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(string connectionString) : base(connectionString)
        {
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public DbSet<ApplicationUser> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<ApplicationUser>();
            user.ToTable("AspNetUsers");
            user.HasKey(u => u.Id);
            user.Property(u => u.UserName).IsRequired().HasMaxLength(256);
            user.Property(u => u.Email).HasMaxLength(256);
            user.Ignore(u => u.NormalizedUserName);
            user.Ignore(u => u.NormalizedEmail);
            user.Ignore(u => u.ConcurrencyStamp);
            user.Ignore(u => u.LockoutEnd);
            user.Ignore(u => u.ZipCode);

            base.OnModelCreating(modelBuilder);
        }
    }
}
