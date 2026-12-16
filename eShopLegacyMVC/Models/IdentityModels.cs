using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.Infrastructure.Annotations;
using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace eShopLegacyMVC.Models
{
    // POCO over the ASP.NET Identity 2 AspNetUsers table.
    public class ApplicationUser
    {
        private static readonly HttpClient ZipCodeClient = new HttpClient();

        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PasswordHash { get; set; }
        public string SecurityStamp { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTime? LockoutEndDateUtc { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }

        private int? _zipCode = null;

        [NotMapped]
        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    var zipCode = ZipCodeClient.GetStringAsync(uri).GetAwaiter().GetResult();
                    _zipCode = int.Parse(zipCode);
                }
                return _zipCode;
            }
        }
    }

    public class IdentityRoleRow
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class IdentityUserRoleRow
    {
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public ApplicationUser User { get; set; }
        public IdentityRoleRow Role { get; set; }
    }

    public class IdentityUserClaimRow
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ClaimType { get; set; }
        public string ClaimValue { get; set; }
        public ApplicationUser User { get; set; }
    }

    public class IdentityUserLoginRow
    {
        public string LoginProvider { get; set; }
        public string ProviderKey { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }

    // EF6 context mapped to the Identity 2 schema, so existing users and password hashes keep working.
    [DbConfigurationType(typeof(CatalogDBConfiguration))]
    public class ApplicationDbContext : DbContext
    {
        static ApplicationDbContext()
        {
            Database.SetInitializer(new CreateIfMissingInitializer());
        }

        public ApplicationDbContext(IConfiguration configuration)
            : base(configuration.GetConnectionString("IdentityDBContext"))
        {
        }

        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<IdentityRoleRow> Roles { get; set; }
        public DbSet<IdentityUserRoleRow> UserRoles { get; set; }
        public DbSet<IdentityUserClaimRow> UserClaims { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).HasMaxLength(128);
            user.Property(u => u.UserName).IsRequired().HasMaxLength(256)
                .HasColumnAnnotation("Index", new IndexAnnotation(
                    new IndexAttribute("UserNameIndex") { IsUnique = true }));
            user.Property(u => u.Email).HasMaxLength(256);

            var role = modelBuilder.Entity<IdentityRoleRow>().ToTable("AspNetRoles");
            role.HasKey(r => r.Id);
            role.Property(r => r.Id).HasMaxLength(128);
            role.Property(r => r.Name).IsRequired().HasMaxLength(256)
                .HasColumnAnnotation("Index", new IndexAnnotation(
                    new IndexAttribute("RoleNameIndex") { IsUnique = true }));

            var userRole = modelBuilder.Entity<IdentityUserRoleRow>().ToTable("AspNetUserRoles");
            userRole.HasKey(r => new { r.UserId, r.RoleId });
            userRole.HasRequired(r => r.User).WithMany().HasForeignKey(r => r.UserId);
            userRole.HasRequired(r => r.Role).WithMany().HasForeignKey(r => r.RoleId);

            var claim = modelBuilder.Entity<IdentityUserClaimRow>().ToTable("AspNetUserClaims");
            claim.HasKey(c => c.Id);
            claim.HasRequired(c => c.User).WithMany().HasForeignKey(c => c.UserId);

            var login = modelBuilder.Entity<IdentityUserLoginRow>().ToTable("AspNetUserLogins");
            login.HasKey(l => new { l.LoginProvider, l.ProviderKey, l.UserId });
            login.HasRequired(l => l.User).WithMany().HasForeignKey(l => l.UserId);
        }

        // Creates the schema when the database is missing. An existing Identity 2 database is used as is,
        // without the model-compatibility check, because its __MigrationHistory hash comes from the old context.
        private class CreateIfMissingInitializer : IDatabaseInitializer<ApplicationDbContext>
        {
            public void InitializeDatabase(ApplicationDbContext context)
            {
                if (!context.Database.Exists())
                {
                    context.Database.Create();
                }
            }
        }
    }
}
