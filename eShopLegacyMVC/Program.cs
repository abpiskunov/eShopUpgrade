using System.Globalization;
using System.Reflection;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using eShopLegacy.Utilities;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;

var builder = WebApplication.CreateBuilder(args);

var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
XmlConfigurator.Configure(logRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.xml")));
var log = LogManager.GetLogger(typeof(Program));

var useMockData = builder.Configuration.GetValue<bool>("UseMockData");
var catalogConnectionString = builder.Configuration.GetConnectionString("CatalogDBContext");

// http://docs.autofac.org/en/latest/integration/aspnetcore.html
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container =>
    container.RegisterModule(new ApplicationModule(useMockData, catalogConnectionString)));

builder.Services.AddControllersWithViews()
    .AddControllersAsServices()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddResponseCaching();
// Application Insights throws at startup without a connection string, so enable it only when configured.
if (!string.IsNullOrWhiteSpace(builder.Configuration["ApplicationInsights:ConnectionString"])
    || !string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}

// STUB:api OWIN Identity | replacement: ASP.NET Core Identity | task: tsk_01M9VYTH4TQBMX3Y9WYRTEKZS2
// Placeholder cookie authentication so [Authorize] challenges to /Account/Login; the Identity port replaces it.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Account/Login");

var app = builder.Build();

WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (!useMockData)
{
    Database.SetInitializer<CatalogDBContext>(app.Services.GetRequiredService<CatalogDBInitializer>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

var enUs = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(enUs, enUs),
    SupportedCultures = new List<CultureInfo> { enUs },
    SupportedUICultures = new List<CultureInfo> { enUs },
    RequestCultureProviders = new List<Microsoft.AspNetCore.Localization.IRequestCultureProvider>()
});

app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseResponseCaching();

// Tracks the machine name and the start time for the session inside the current session.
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

public partial class Program
{
}
