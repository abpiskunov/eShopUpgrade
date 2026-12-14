using System.IO;
#if NETFRAMEWORK
using System.Text;
using System.Web.Script.Serialization;
#else
using System.Text.Json;
#endif

namespace eShopLegacy.Utilities
{
    public class Serializing
    {
        // Name kept for source compatibility; the payload is now UTF-8 JSON.
        public Stream SerializeBinary(object input)
        {
#if NETFRAMEWORK
            // The temporary net472 leg avoids System.Text.Json: its dependency chain needs binding
            // redirects the legacy MVC host does not have. JavaScriptSerializer is in-framework
            // and emits the same property-name JSON for the DTOs used here.
            var bytes = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(input));
            return new MemoryStream(bytes);
#else
            var stream = new MemoryStream();
            JsonSerializer.Serialize(stream, input, input?.GetType() ?? typeof(object));
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
#endif
        }

        public T Deserialize<T>(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
#if NETFRAMEWORK
            using (var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, true))
            {
                return new JavaScriptSerializer().Deserialize<T>(reader.ReadToEnd());
            }
#else
            return JsonSerializer.Deserialize<T>(stream);
#endif
        }
    }
}
