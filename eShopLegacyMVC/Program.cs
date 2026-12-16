using System;
using System.IO;
using System.Reflection;
using eShopLegacy.Utilities;
using eShopLegacyMVC;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var log = LogManager.GetLogger(typeof(Program));
XmlConfigurator.Configure(
    LogManager.GetRepository(Assembly.GetEntryAssembly()),
    new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var useMockData = configuration.GetValue<bool>("UseMockData");

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddOutputCache();

builder.Services.AddControllersWithViews()
    // Web API 2 serialized property names as declared (PascalCase)
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);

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

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("IdentityDBContext")));
builder.Services.AddSingleton<IdentityDatabaseInitializer>();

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
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(30);
});

var app = builder.Build();

WebHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

if (!useMockData)
{
    using var scope = app.Services.CreateScope();
    System.Data.Entity.Database.SetInitializer<CatalogDBContext>(
        scope.ServiceProvider.GetRequiredService<CatalogDBInitializer>());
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
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Pics")),
    RequestPath = "/Pics"
});
app.UseRouting();
app.UseSession();

// Replaces Global.asax Session_Start and Application_BeginRequest
app.Use(async (context, next) =>
{
    var session = context.Session;
    await session.LoadAsync();
    if (session.GetString("MachineName") is null)
    {
        session.SetString("MachineName", Environment.MachineName);
        session.SetString("SessionStartTime", DateTime.Now.ToString());
    }

    LogicalThreadContext.Properties["activityid"] = new ActivityIdHelper();
    LogicalThreadContext.Properties["requestinfo"] = new WebRequestInfo(context.Request);

    log.Debug("WebApplication_BeginRequest");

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
