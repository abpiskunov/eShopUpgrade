using System.Collections.Generic;
using System.IO;

namespace eShopLegacyMVC.Services
{
    public interface IBlobStore
    {
        IEnumerable<string> ListNames();

        // Throws FileNotFoundException when the blob does not exist.
        byte[] Download(string name);

        void Upload(string name, Stream content);
    }
}
