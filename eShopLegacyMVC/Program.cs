using Autofac;
using Autofac.Extensions.DependencyInjection;
using eShopLegacy.Utilities;
using eShopLegacyMVC;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

var log4netConfig = new FileInfo(Path.Combine(builder.Environment.ContentRootPath, "log4net.xml"));
XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()), log4netConfig);

var useMockData = builder.Configuration.GetValue<bool>("UseMockData");

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
    container.RegisterModule(new ApplicationModule(useMockData)));

builder.Services
    .AddControllersWithViews()
    // Web API and MVC 5 serialized JSON with the property names as declared.
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddResponseCaching();
builder.Services.AddHttpContextAccessor();

// No-op when no connection string is configured.
builder.Services.AddApplicationInsightsTelemetry();

// ASP.NET Core Identity over the existing Identity v2 schema (EF6, no schema updater).
var identityConnectionString = builder.Configuration.GetConnectionString("IdentityDBContext");
builder.Services.AddScoped(_ => new ApplicationDbContext(identityConnectionString));
builder.Services.Configure<PasswordHasherOptions>(options =>
    options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2);
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        // The email is the user name; v2 had AllowOnlyAlphanumericUserNames = false.
        options.User.AllowedUserNameCharacters = null;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options => options.LoginPath = "/Account/Login");
builder.Services.AddAuthorization();

var app = builder.Build();

WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (!useMockData)
{
    Database.SetInitializer<CatalogDBContext>(app.Services.GetRequiredService<CatalogDBInitializer>());
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseResponseCaching();
app.UseAuthentication();
app.UseAuthorization();

// Track the machine name and the start time inside the current session.
app.Use(async (context, next) =>
{
    var session = context.Session;
    if (session.GetString("MachineName") == null)
    {
        session.SetString("MachineName", Environment.MachineName);
        session.SetString("SessionStartTime", DateTime.Now.ToString());
    }

    LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();
    LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context);

    await next();
});

app.MapControllers();
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();

namespace eShopLegacyMVC
{
    public class ActivityIdHelper
    {
        public override string ToString()
        {
            if (Trace.CorrelationManager.ActivityId == Guid.Empty)
            {
                Trace.CorrelationManager.ActivityId = Guid.NewGuid();
            }

            return Trace.CorrelationManager.ActivityId.ToString();
        }
    }

    public class WebRequestInfo
    {
        private readonly HttpContext context;

        public WebRequestInfo(HttpContext context)
        {
            this.context = context;
        }

        public override string ToString()
        {
            return context.Request.Path + context.Request.QueryString + ", " + context.Request.Headers["User-Agent"];
        }
    }
}
