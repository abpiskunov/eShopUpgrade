namespace eShopLegacyMVC.Services
{
    public interface IQueueMessageSender
    {
        // Sends one message to the configured queue. Implementations may skip the send when no queue is configured.
        void Send(string subject, string contentType, string body);
    }
}
