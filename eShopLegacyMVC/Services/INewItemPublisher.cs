using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    public interface INewItemPublisher
    {
        void Publish(CatalogItem catalogItem);
    }
}
