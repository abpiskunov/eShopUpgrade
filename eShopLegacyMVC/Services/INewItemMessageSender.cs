namespace eShopLegacyMVC.Services
{
    public interface INewItemMessageSender
    {
        void Send(NewItemMessage message);
    }
}
