using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eShopLegacyMVC.Modules
{
    public static class ApplicationModule
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration, bool useMockData)
        {
            if (useMockData)
            {
                services.AddSingleton<ICatalogService, CatalogServiceMock>();
            }
            else
            {
                services.AddScoped<ICatalogService, CatalogService>();
            }

            services.AddScoped(_ => new CatalogDBContext(configuration.GetConnectionString("CatalogDBContext")));

            services.AddScoped<CatalogDBInitializer>();

            services.AddSingleton<CatalogItemHiLoGenerator>();

            services.AddSingleton(_ => FileService.Create(configuration));

            return services;
        }
    }
}
