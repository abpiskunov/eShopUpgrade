using System;
using System.Collections.Generic;
using System.Data.Entity;
using Microsoft.AspNetCore.Localization;
using eShopLegacy.Utilities;
using eShopLegacyMVC.Logging;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using log4net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var useMockData = configuration.GetValue<bool>("UseMockData");

// The SDK throws at startup without a connection string, so telemetry is opt-in through configuration.
if (!string.IsNullOrEmpty(builder.Configuration["ApplicationInsights:ConnectionString"])
    || !string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews()
    // Keep the PascalCase property names that Web API 2 and MVC 5 produced.
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddResponseCaching();

// Catalog (Entity Framework 6) and application services
if (useMockData)
{
    builder.Services.AddSingleton<ICatalogService, CatalogServiceMock>();
}
else
{
    builder.Services.AddScoped<ICatalogService, CatalogService>();
}

builder.Services.AddScoped(_ => new CatalogDBContext(configuration.GetConnectionString("CatalogDBContext")));
builder.Services.AddScoped<CatalogDBInitializer>();
builder.Services.AddSingleton<CatalogItemHiLoGenerator>();
builder.Services.AddSingleton<INewItemQueue, MsmqNewItemQueue>();
builder.Services.AddSingleton(configuration.GetSection("Files").Get<FileServiceConfiguration>() ?? new FileServiceConfiguration());
builder.Services.AddScoped<FileService>();

// Identity (ASP.NET Core Identity over the existing IdentityDb tables)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("IdentityDBContext")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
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
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options => options.LoginPath = "/Account/Login");
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(30));

var app = builder.Build();

WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (!useMockData)
{
    using var scope = app.Services.CreateScope();
    Database.SetInitializer<CatalogDBContext>(scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

var log = LogManager.GetLogger(typeof(Program));

// Web.config fixed both cultures to en-US.
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = new[] { new System.Globalization.CultureInfo("en-US") },
    SupportedUICultures = new[] { new System.Globalization.CultureInfo("en-US") },
    RequestCultureProviders = new List<IRequestCultureProvider>()
});
app.UseStaticFiles();
app.UseRouting();
app.UseResponseCaching();
app.UseSession();

// Session start: record the machine name and the start time inside the current session
app.Use(async (context, next) =>
{
    var session = context.Session;
    if (session.GetString("MachineName") == null)
    {
        session.SetString("MachineName", Environment.MachineName);
        session.SetString("SessionStartTime", DateTime.Now.ToString());
    }

    await next();
});

// Logging context (replaces Application_BeginRequest)
app.Use(async (context, next) =>
{
    LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();
    LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context.Request);

    log.Debug("WebApplication_BeginRequest");
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();
