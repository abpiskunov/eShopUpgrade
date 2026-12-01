using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    public interface ICatalogItemMessageSender
    {
        void SendItemCreated(CatalogItem catalogItem);
    }
}
