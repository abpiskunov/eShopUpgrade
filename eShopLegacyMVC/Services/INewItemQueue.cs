using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    public interface INewItemQueue
    {
        void SendItemCreated(CatalogItem catalogItem);
    }
}
