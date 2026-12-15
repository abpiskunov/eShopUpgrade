using System;
using System.Data.Entity;
using System.IO;
using System.Net;

namespace eShopLegacyMVC.Models
{
    // Maps the ASP.NET Identity v2 AspNetUsers table as is: no Core-only columns are required.
    public class ApplicationUser
    {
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

        public int? ZipCode
        {
            get
            {
                if (_zipCode is null)
                {
                    var uri = string.Format("http://10.0.0.42/UserLookup.svc/zipCode?id={0}", Id);
                    var req = HttpWebRequest.Create(uri) as HttpWebRequest;
                    req.Method = "GET";
                    req.ServicePoint.Expect100Continue = false;

                    var response = req.GetResponse();
                    var responseStream = response.GetResponseStream();
                    using (var reader = new StreamReader(responseStream))
                    {
                        var zipCode = reader.ReadToEnd();
                        _zipCode = int.Parse(zipCode);
                    }
                }
                return _zipCode;
            }
        }
    }

    // EF6 context over the existing Identity v2 user table. It never creates or migrates the schema.
    public class ApplicationDbContext : DbContext
    {
        static ApplicationDbContext()
        {
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public ApplicationDbContext(string connectionString)
            : base(connectionString)
        {
        }

        public DbSet<ApplicationUser> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).HasMaxLength(128);
            user.Property(u => u.UserName).IsRequired().HasMaxLength(256);
            user.Property(u => u.Email).HasMaxLength(256);
            user.Ignore(u => u.ZipCode);
        }
    }
}
