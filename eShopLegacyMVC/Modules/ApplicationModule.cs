using System;
using Autofac;
using Microsoft.Extensions.Configuration;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Services;

namespace eShopLegacyMVC.Modules
{
    public class ApplicationModule : Module
    {
        private readonly bool useMockData;
        private readonly string catalogConnectionString;

        public ApplicationModule(bool useMockData, string catalogConnectionString = null)
        {
            this.useMockData = useMockData;
            this.catalogConnectionString = catalogConnectionString;
        }
        protected override void Load(ContainerBuilder builder)
        {
            if (this.useMockData)
            {
                builder.RegisterType<CatalogServiceMock>()
                    .As<ICatalogService>()
                    .SingleInstance();
            }
            else
            {
                builder.RegisterType<CatalogService>()
                    .As<ICatalogService>()
                    .InstancePerLifetimeScope();
            }

            builder.Register(c => string.IsNullOrEmpty(catalogConnectionString)
                    ? new CatalogDBContext()
                    : new CatalogDBContext(catalogConnectionString))
                .AsSelf()
                .InstancePerLifetimeScope();

            builder.Register(c =>
                {
                    var section = c.Resolve<IConfiguration>().GetSection("Files");
                    return new FileServiceConfiguration
                    {
                        BasePath = section["BasePath"],
                        ServiceAccountUsername = section["ServiceAccountUsername"],
                        ServiceAccountDomain = section["ServiceAccountDomain"],
                        ServiceAccountPassword = section["ServiceAccountPassword"]
                    };
                })
                .AsSelf()
                .SingleInstance();

            builder.RegisterType<FileService>()
                .AsSelf()
                .InstancePerLifetimeScope();

            if (OperatingSystem.IsWindows())
            {
                builder.RegisterType<MsmqNewItemQueue>().As<INewItemQueue>().SingleInstance();
            }
            else
            {
                builder.RegisterType<NullNewItemQueue>().As<INewItemQueue>().SingleInstance();
            }

            builder.RegisterType<CatalogDBInitializer>()
                .InstancePerLifetimeScope();

            builder.RegisterType<CatalogItemHiLoGenerator>()
                .SingleInstance();
        }
    }
}