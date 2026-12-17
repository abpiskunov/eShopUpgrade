using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        private static readonly HttpClient LookupClient = new HttpClient();

        private int? _zipCode = null;

        [NotMapped]
        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    var zipCode = LookupClient.GetStringAsync(uri).GetAwaiter().GetResult();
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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Keeps the Identity 2 lockout data: LockoutEndDateUtc is a UTC datetime column.
            builder.Entity<ApplicationUser>()
                .Property(u => u.LockoutEnd)
                .HasColumnName("LockoutEndDateUtc")
                .HasColumnType("datetime")
                .HasConversion(
                    v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
                    v => v.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : (DateTimeOffset?)null);
        }
    }
}
