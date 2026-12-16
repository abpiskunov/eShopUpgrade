using System.IO;
using System.Text.Json;

namespace eShopLegacy.Utilities
{
    // JSON serialization using System.Text.Json.
    public class Serializing
    {
        // Serializes the runtime type as JSON; the stream is returned at position 0.
        public Stream SerializeBinary(object input)
        {
            var stream = new MemoryStream();
            JsonSerializer.Serialize(stream, input, input.GetType());
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        // Returns the parsed JSON: a JsonElement. No type information is preserved.
        public object DeserializeBinary(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
            return JsonSerializer.Deserialize<JsonElement>(stream);
        }
    }
}