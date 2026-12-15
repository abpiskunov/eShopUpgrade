using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using eShopLegacyMVC.Services;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

XmlConfigurator.Configure(
    LogManager.GetRepository(Assembly.GetEntryAssembly()),
    new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4Net.xml")));
var log = LogManager.GetLogger(typeof(Program));

var configuration = builder.Configuration;
var useMockData = configuration.GetValue<bool>("UseMockData");

// Application Insights 3.x refuses to start without a connection string
if (!string.IsNullOrEmpty(builder.Configuration["ApplicationInsights:ConnectionString"])
    || !string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null)
    .AddXmlDataContractSerializerFormatters();

// Web.config pinned both culture and UI culture to en-US
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = new[] { new CultureInfo("en-US") };
    options.SupportedUICultures = new[] { new CultureInfo("en-US") };
    options.RequestCultureProviders.Clear();
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddOutputCache();

builder.Services.AddApplicationModule(configuration, useMockData);
builder.Services.AddScoped(sp => FileService.Create(sp.GetRequiredService<IConfiguration>()));
builder.Services.AddScoped(_ => new ApplicationDbContext(configuration.GetConnectionString("IdentityDBContext")));

// Keeps the Identity 2 password hashes and the old password, lockout and user name rules working
builder.Services.Configure<PasswordHasherOptions>(options =>
    options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2);
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.AllowedUserNameCharacters = string.Empty;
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
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies(cookies =>
        cookies.ApplicationCookie.Configure(options => options.LoginPath = "/Account/Login"));

var app = builder.Build();

if (!useMockData)
{
    using var scope = app.Services.CreateScope();
    Database.SetInitializer<CatalogDBContext>(scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRequestLocalization();
app.UseRouting();
app.UseSession();

app.Use(async (context, next) =>
{
    // Track the machine name and the start time for the session inside the current session
    if (context.Session.GetString("MachineName") is null)
    {
        context.Session.SetString("MachineName", Environment.MachineName);
        context.Session.SetString("SessionStartTime", DateTime.Now.ToString());
    }

    LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();
    LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context);
    log.Debug("WebApplication_BeginRequest");

    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();
