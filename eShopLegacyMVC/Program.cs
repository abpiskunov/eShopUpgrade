using eShopLegacy.Utilities;
using eShopLegacyMVC;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

XmlConfigurator.Configure(
    LogManager.GetRepository(Assembly.GetEntryAssembly()),
    new FileInfo(Path.Combine(builder.Environment.ContentRootPath, "log4Net.xml")));

var configuration = builder.Configuration;
var mockData = bool.Parse(configuration["UseMockData"]);

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationInsightsTelemetry();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddOutputCache();

if (mockData)
{
    builder.Services.AddSingleton<ICatalogService, CatalogServiceMock>();
}
else
{
    builder.Services.AddScoped<ICatalogService, CatalogService>();
}

builder.Services.AddScoped(sp => new CatalogDBContext(configuration.GetConnectionString("CatalogDBContext")));
builder.Services.AddScoped<CatalogDBInitializer>();
builder.Services.AddSingleton<CatalogItemHiLoGenerator>();

var app = builder.Build();

WebHelper.HttpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();

if (!mockData)
{
    using var scope = app.Services.CreateScope();
    Database.SetInitializer<CatalogDBContext>(scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>());
}

var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.UseOutputCache();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<SessionStartMiddleware>();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();
