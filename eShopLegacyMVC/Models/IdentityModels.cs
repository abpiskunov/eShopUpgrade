using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eShopLegacyMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
    }

    // EF Core context for ASP.NET Core Identity; the catalog stays on EF6 (CatalogDBContext).
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
