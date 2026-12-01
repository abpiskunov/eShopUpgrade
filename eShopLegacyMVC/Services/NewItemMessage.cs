using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using eShopLegacyMVC.Models;

namespace eShopLegacyMVC.Services
{
    /// <summary>
    /// Wire contract of the new-item notification: an XML-serialized CatalogItem body
    /// (as the former MSMQ XmlMessageFormatter produced) plus a label, carried as the Service Bus Subject.
    /// </summary>
    public class NewItemMessage
    {
        public const string DefaultLabel = "New catalog item";
        public const string ContentType = "application/xml";

        public NewItemMessage(string label, string body)
        {
            Label = label;
            Body = body;
        }

        public string Label { get; }

        public string Body { get; }

        public static NewItemMessage From(CatalogItem catalogItem)
        {
            var serializer = new XmlSerializer(typeof(CatalogItem));
            using (var stream = new MemoryStream())
            {
                using (var writer = new XmlTextWriter(stream, new UTF8Encoding(false)))
                {
                    serializer.Serialize(writer, catalogItem);
                }

                return new NewItemMessage(DefaultLabel, Encoding.UTF8.GetString(stream.ToArray()));
            }
        }
    }
}
