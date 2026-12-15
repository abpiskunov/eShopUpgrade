using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
    }

    // EF Core context for ASP.NET Core Identity; the catalog stays on EF6 (CatalogDBContext).
    // The model is mapped onto the existing ASP.NET Identity 2 tables (AspNetUsers, AspNetRoles, ...),
    // so a database created by the legacy app keeps working without schema changes.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Identity 2 stores LockoutEndDateUtc as a UTC datetime.
            var lockoutEnd = new ValueConverter<DateTimeOffset?, DateTime?>(
                v => v.HasValue ? v.Value.UtcDateTime : null,
                v => v.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : null);

            builder.Entity<ApplicationUser>(b =>
            {
                b.Property(u => u.LockoutEnd).HasColumnName("LockoutEndDateUtc").HasColumnType("datetime").HasConversion(lockoutEnd);
                b.Property(u => u.Id).HasMaxLength(128);
                b.Property(u => u.UserName).HasMaxLength(256).IsRequired();
                b.Property(u => u.Email).HasMaxLength(256);
                // Identity 2 has no normalized columns; ApplicationUserStore looks users up by UserName and Email instead.
                b.Ignore(u => u.NormalizedUserName);
                b.Ignore(u => u.NormalizedEmail);
                b.Ignore(u => u.ConcurrencyStamp);
                b.HasIndex(u => u.UserName).HasDatabaseName("UserNameIndex").IsUnique();
                b.HasIndex(u => u.Email).HasDatabaseName("EmailIndex");
            });

            builder.Entity<IdentityRole>(b =>
            {
                b.Property(r => r.Id).HasMaxLength(128);
                b.Property(r => r.Name).HasMaxLength(256).IsRequired();
                b.Ignore(r => r.NormalizedName);
                b.Ignore(r => r.ConcurrencyStamp);
                b.HasIndex(r => r.Name).HasDatabaseName("RoleNameIndex").IsUnique();
            });

            builder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.Property(l => l.LoginProvider).HasMaxLength(128);
                b.Property(l => l.ProviderKey).HasMaxLength(128);
                b.Property(l => l.UserId).HasMaxLength(128);
                b.Ignore(l => l.ProviderDisplayName);
            });
            builder.Entity<IdentityUserRole<string>>(b =>
            {
                b.Property(r => r.UserId).HasMaxLength(128);
                b.Property(r => r.RoleId).HasMaxLength(128);
            });
            builder.Entity<IdentityUserClaim<string>>(b => b.Property(c => c.UserId).HasMaxLength(128));
            // Identity 2 has no token, passkey or role-claim tables and the app uses none of them.
            builder.Ignore<IdentityRoleClaim<string>>();
            builder.Ignore<IdentityUserToken<string>>();
            builder.Ignore<IdentityUserPasskey<string>>();
        }
    }

    // The Identity 2 tables have no normalized columns, so lookups compare the stored names;
    // the database collation is case-insensitive, as it was for the legacy app.
    public class ApplicationUserStore : UserStore<ApplicationUser>
    {
        public ApplicationUserStore(ApplicationDbContext context, IdentityErrorDescriber describer = null)
            : base(context, describer)
        {
        }

        public override Task<ApplicationUser> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Users.FirstOrDefaultAsync(u => u.UserName == normalizedUserName, cancellationToken);
        }

        public override Task<ApplicationUser> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
        }
    }

    public class ApplicationRoleStore : RoleStore<IdentityRole>
    {
        public ApplicationRoleStore(ApplicationDbContext context, IdentityErrorDescriber describer = null)
            : base(context, describer)
        {
        }

        public override Task<IdentityRole> FindByNameAsync(string normalizedName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Roles.FirstOrDefaultAsync(r => r.Name == normalizedName, cancellationToken);
        }

        // Identity 2 has no role-claims table, so roles carry no claims.
        public override Task<IList<System.Security.Claims.Claim>> GetClaimsAsync(IdentityRole role, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IList<System.Security.Claims.Claim>>(new List<System.Security.Claims.Claim>());
        }
    }
}
