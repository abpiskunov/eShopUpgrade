using System.IO;
#if NETFRAMEWORK
using System.Runtime.Serialization.Formatters.Binary;
#else
using System.Text.Json;
#endif

namespace eShopLegacy.Utilities
{
    public class Serializing
    {
        public Stream SerializeBinary(object input)
        {
            var stream = new MemoryStream();
#if NETFRAMEWORK
            var binaryFormatter = new BinaryFormatter();
            binaryFormatter.Serialize(stream, input);
#else
            JsonSerializer.Serialize(stream, input, input.GetType());
#endif
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }

#if NETFRAMEWORK
        public object DeserializeBinary(Stream stream)
        {
            var binaryFormatter = new BinaryFormatter();
            stream.Seek(0, SeekOrigin.Begin);
            return binaryFormatter.UnsafeDeserialize(stream, null);
        }
#endif
    }
}
