using System;
using System.IO;
using System.Reflection;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using System.Data.Entity;
using eShopLegacyMVC.Infrastructure;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
XmlConfigurator.Configure(logRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4Net.xml")));

var useMockData = bool.Parse(builder.Configuration["UseMockData"]);

builder.Services.AddControllersWithViews(options => options.Filters.Add<GlobalExceptionFilter>());

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

if (useMockData)
{
    builder.Services.AddSingleton<ICatalogService, CatalogServiceMock>();
}
else
{
    builder.Services.AddScoped<ICatalogService, CatalogService>();
}

builder.Services.AddScoped<CatalogDBContext>();
builder.Services.AddScoped<CatalogDBInitializer>();
builder.Services.AddSingleton<CatalogItemHiLoGenerator>();
builder.Services.AddSingleton<ICatalogItemQueue, InMemoryCatalogItemQueue>();

var app = builder.Build();

if (!useMockData)
{
    using var scope = app.Services.CreateScope();
    Database.SetInitializer<CatalogDBContext>(scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>());
}

app.UseStaticFiles();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = new[] { new CultureInfo("en-US") },
    SupportedUICultures = new[] { new CultureInfo("en-US") },
    RequestCultureProviders = new IRequestCultureProvider[0]
});
app.UseRouting();
app.UseSession();
app.UseMiddleware<SessionStartMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();
app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Catalog}/{action=Index}/{id?}");

app.Run();
