using Autofac;
using Autofac.Core;
using Autofac.Core.Lifetime;
using System.Linq;
using eShopLegacyMVC.Models;
using eShopLegacyMVC.Models.Infrastructure;
using eShopLegacyMVC.Modules;
using eShopLegacyMVC.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eShopLegacyMVC.Test.Modules
{
    [TestClass]
    public class ApplicationModuleTest
    {
        private static IContainer Build(bool useMockData)
        {
            var builder = new ContainerBuilder();
            builder.RegisterModule(new ApplicationModule(useMockData));
            return builder.Build();
        }

        private static IComponentRegistration Registration<TService>(IContainer container) =>
            container.ComponentRegistry.RegistrationsFor(new TypedService(typeof(TService))).Single();

        [TestMethod]
        public void UseMockDataTrue_RegistersCatalogServiceMockAsSingleInstance()
        {
            using var container = Build(true);
            var registration = Registration<ICatalogService>(container);

            Assert.AreEqual(typeof(CatalogServiceMock), registration.Activator.LimitType);
            Assert.AreEqual(InstanceSharing.Shared, registration.Sharing);
            Assert.IsInstanceOfType(registration.Lifetime, typeof(RootScopeLifetime));
            Assert.AreSame(container.Resolve<ICatalogService>(), container.Resolve<ICatalogService>());
        }

        [TestMethod]
        public void UseMockDataFalse_RegistersCatalogServicePerLifetimeScope()
        {
            using var container = Build(false);
            var registration = Registration<ICatalogService>(container);

            Assert.AreEqual(typeof(CatalogService), registration.Activator.LimitType);
            Assert.AreEqual(InstanceSharing.Shared, registration.Sharing);
            Assert.IsInstanceOfType(registration.Lifetime, typeof(CurrentScopeLifetime));
        }

        [TestMethod]
        public void BothModes_RegisterInitializerPerScope_AndHiLoGeneratorAsSingleton()
        {
            foreach (var useMock in new[] { true, false })
            {
                using var container = Build(useMock);
                Assert.IsInstanceOfType(Registration<CatalogDBInitializer>(container).Lifetime, typeof(CurrentScopeLifetime));
                Assert.IsInstanceOfType(Registration<CatalogItemHiLoGenerator>(container).Lifetime, typeof(RootScopeLifetime));
            }
        }

        [TestMethod]
        public void NewItemQueue_IsNoOpInMockMode_AndMsmqOtherwise()
        {
            using (var mock = Build(true))
            {
                Assert.AreEqual(typeof(NoOpNewItemQueue), Registration<INewItemQueue>(mock).Activator.LimitType);
            }
            using (var real = Build(false))
            {
                Assert.AreEqual(typeof(MsmqNewItemQueue), Registration<INewItemQueue>(real).Activator.LimitType);
            }
        }
    }
}
