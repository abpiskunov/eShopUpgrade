using System.IO;
using System.Text;
#if !NET472
using System.Text.Json;
#endif

namespace eShopLegacy.Utilities
{
    // JSON serialization. net10.0 uses System.Text.Json; net472 uses the inbox JavaScriptSerializer
    // because System.Text.Json's dependency set conflicts with the unchanged packages.config-based MVC app.
    public class Serializing
    {
        // Serializes the runtime type as JSON; the stream is returned at position 0.
        public Stream SerializeBinary(object input)
        {
            var stream = new MemoryStream();
#if NET472
            var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(input);
            var bytes = new UTF8Encoding(false).GetBytes(json);
            stream.Write(bytes, 0, bytes.Length);
#else
            JsonSerializer.Serialize(stream, input, input.GetType());
#endif
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        // Returns the parsed JSON: a JsonElement on net10.0, dictionaries/lists/primitives on net472. No type information is preserved.
        public object DeserializeBinary(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
#if NET472
            using (var reader = new StreamReader(stream, new UTF8Encoding(false), true, 1024, true))
            {
                return new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(reader.ReadToEnd());
            }
#else
            return JsonSerializer.Deserialize<JsonElement>(stream);
#endif
        }
    }
}