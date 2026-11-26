using System.Runtime.Serialization;
using System.Text;

namespace Etalon.Tests.Shared;

internal static class DataContractXml
{
    public const string Namespaces =
        "xmlns=\"http://schemas.datacontract.org/2004/07/Etalon.Quantities\" xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\"";

    public static string Write<T>(T value)
    {
        using var stream = new MemoryStream();
        new DataContractSerializer(typeof(T)).WriteObject(stream, value);

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    public static T Read<T>(string xml)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        return (T)new DataContractSerializer(typeof(T)).ReadObject(stream)!;
    }
}
