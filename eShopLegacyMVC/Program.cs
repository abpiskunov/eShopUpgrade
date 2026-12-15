using Autofac;
using Autofac.Extensions.DependencyInjection;
using eShopLegacyMVC.Infrastructure;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

var log4netRepository = LogManager.GetRepository(Assembly.GetExecutingAssembly());
XmlConfigurator.Configure(log4netRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4Net.xml")));
builder.Logging.AddProvider(new Log4NetLoggerProvider());

var configuration = builder.Configuration;
var useMockData = configuration.GetValue<bool>("UseMockData");

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule(new ApplicationModule(useMockData)));

builder.Services.AddDbContext<CatalogDBContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("CatalogDBContext")));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("IdentityDBContext")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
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

        options.Stores.SchemaVersion = IdentitySchemaVersions.Version2;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options => options.LoginPath = "/Account/Login");

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddOutputCache();
builder.Services.AddApplicationInsightsTelemetry();

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

var app = builder.Build();

if (!useMockData)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>();
        initializer.Initialize(scope.ServiceProvider.GetRequiredService<CatalogDBContext>());
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Catalog database initialization failed");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

var enUs = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(enUs),
    SupportedCultures = new[] { enUs },
    SupportedUICultures = new[] { enUs },
    RequestCultureProviders = { }
});

app.UseRouting();
app.UseSession();

app.Use(async (context, next) =>
{
    log4net.LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();
    log4net.LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context.Request);

    // Equivalent of Global.asax Session_Start.
    if (context.Session.GetString("MachineName") == null)
    {
        context.Session.SetObject("MachineName", Environment.MachineName);
        context.Session.SetObject("SessionStartTime", DateTime.Now);
    }

    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();

app.MapControllers();
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();

public partial class Program
{
}
