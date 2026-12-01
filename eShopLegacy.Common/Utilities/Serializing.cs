using System.IO;
using System.Text.Json;
#if NETFRAMEWORK
using System.Runtime.Serialization.Formatters.Binary;
#endif

namespace eShopLegacy.Utilities
{
    public class Serializing
    {
        public Stream SerializeJson<T>(T input)
        {
            var stream = new MemoryStream();
            JsonSerializer.Serialize(stream, input);
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        public T DeserializeJson<T>(Stream stream)
        {
            stream.Seek(0, SeekOrigin.Begin);
            return JsonSerializer.Deserialize<T>(stream);
        }

#if NETFRAMEWORK
        public Stream SerializeBinary(object input)
        {
            var stream = new MemoryStream();
            var binaryFormatter = new BinaryFormatter();
            binaryFormatter.Serialize(stream, input);
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

        public object DeserializeBinary(Stream stream)
        {
            var binaryFormatter = new BinaryFormatter();
            stream.Seek(0, SeekOrigin.Begin);
            return binaryFormatter.UnsafeDeserialize(stream, null);
        }
#endif
    }
}
