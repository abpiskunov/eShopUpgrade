using System.IO;
#if NETFRAMEWORK
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#else
using System.Text.Json;
#endif

namespace eShopLegacy.Utilities
{
    // net472 uses the Newtonsoft.Json 12.0.1 that the unchanged net472 hosts already ship, because
    // System.Text.Json's dependency set conflicts with their pinned assemblies. net10.0 uses System.Text.Json.
    public class Serializing
    {
        public Stream SerializeBinary(object input)
        {
            var stream = new MemoryStream();
#if NETFRAMEWORK
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, true))
            {
                new JsonSerializer().Serialize(writer, input);
            }
#else
            JsonSerializer.Serialize(stream, input, input?.GetType() ?? typeof(object));
#endif
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        public object DeserializeBinary(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
#if NETFRAMEWORK
            using (var reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true))
            {
                return JToken.ReadFrom(new JsonTextReader(reader));
            }
#else
            return JsonSerializer.Deserialize<JsonElement>(stream);
#endif
        }

        public T DeserializeBinary<T>(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
#if NETFRAMEWORK
            using (var reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true))
            {
                return new JsonSerializer().Deserialize<T>(new JsonTextReader(reader));
            }
#else
            return JsonSerializer.Deserialize<T>(stream);
#endif
        }
    }
}
