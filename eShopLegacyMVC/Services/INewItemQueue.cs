using System;
using System.Collections.Generic;
using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    public interface INewItemQueue
    {
        void SendItemCreated(CatalogItem catalogItem);
    }

    // Used where MSMQ is unavailable (non-Windows hosts).
    public class NullNewItemQueue : INewItemQueue
    {
        public void SendItemCreated(CatalogItem catalogItem)
        {
        }
    }
}
