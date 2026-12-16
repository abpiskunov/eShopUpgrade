using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net.Http;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        private static readonly HttpClient client = new HttpClient();

        private int? _zipCode = null;

        [NotMapped]
        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    using (var request = new HttpRequestMessage(HttpMethod.Get, uri))
                    using (var response = client.Send(request))
                    using (var reader = new StreamReader(response.Content.ReadAsStream()))
                    {
                        var zipCode = reader.ReadToEnd();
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

        // Maps ASP.NET Core Identity onto the ASP.NET Identity 2 tables that already exist in IdentityDb.
        // See Setup/IdentityCoreSchema.sql for the additive columns and tables Core Identity needs on top of them.
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(b =>
            {
                b.ToTable("AspNetUsers");
                b.Property(u => u.LockoutEnd)
                    .HasColumnName("LockoutEndDateUtc")
                    .HasColumnType("datetime")
                    .HasConversion(
                        v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
                        v => v.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : (DateTimeOffset?)null);
            });
            builder.Entity<IdentityRole>().ToTable("AspNetRoles");
            builder.Entity<IdentityUserRole<string>>().ToTable("AspNetUserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("AspNetUserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("AspNetUserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("AspNetRoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("AspNetUserTokens");
        }
    }
}