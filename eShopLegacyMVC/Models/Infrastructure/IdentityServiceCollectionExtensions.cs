using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eShopLegacyMVC.Models.Infrastructure
{
    public static class IdentityServiceCollectionExtensions
    {
        // ASP.NET Core Identity on its own EF Core context; the catalog stays on EF6.
        public static IServiceCollection AddEShopIdentity(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.User.AllowedUserNameCharacters = null;
                    options.User.RequireUniqueEmail = true;

                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    options.Lockout.MaxFailedAccessAttempts = 5;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddUserStore<ApplicationUserStore>()
                .AddRoleStore<ApplicationRoleStore>()
                .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options => options.LoginPath = "/Account/Login");
            services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.FromMinutes(30));

            return services;
        }

        // The original app let EF6 create the Identity database on first use; keep that behavior.
        public static void EnsureIdentityDatabase(this IServiceProvider services, ILogger logger)
        {
            try
            {
                using var scope = services.CreateScope();
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not create or reach the Identity database; Login and Register will fail until it is available.");
            }
        }
    }
}
