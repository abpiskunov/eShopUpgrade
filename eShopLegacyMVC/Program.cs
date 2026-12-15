using Autofac;
using Autofac.Extensions.DependencyInjection;
using eShopLegacy.Utilities;
using eShopLegacyMVC;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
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

// STUB:package Microsoft.AspNet.Identity | types: cookie authentication placeholder | task: tsk_01M9W7CBX69W6E3Z3N7ESGX7XB
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Account/Login");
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
