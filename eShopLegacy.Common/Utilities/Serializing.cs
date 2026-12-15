using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

// BinaryFormatter is kept via System.Runtime.Serialization.Formatters per the
// user decision "binaryformatter-replacement"; the entry app must set
// EnableUnsafeBinaryFormatterSerialization=true.
#pragma warning disable SYSLIB0011, SYSLIB0050
namespace eShopLegacy.Utilities
{
    public class Serializing
    {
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
            return binaryFormatter.Deserialize(stream);
        }
    }
}
