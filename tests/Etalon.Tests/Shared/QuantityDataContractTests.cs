using System.Runtime.Serialization;
using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityDataContractTests
{
    [Test]
    public void Quantity_IsWrittenAsAnElementWithItsSIValue()
    {
        var length = Length.FromMillimeters(500);

        var xml = DataContractXml.Write(length);

        Assert.That(xml, Is.EqualTo($"<Length {DataContractXml.Namespaces}><Value>0.5</Value></Length>"));
    }

    [Test]
    public void Quantity_IsReadFromItsSIValue()
    {
        var xml = $"<Length {DataContractXml.Namespaces}><Value>0.5</Value></Length>";

        var length = DataContractXml.Read<Length>(xml);

        Assert.That(length.Meters, Is.EqualTo(0.5));
    }

    [Test]
    public void Quantity_IsNotReadFromAnElementWithoutItsValue()
    {
        var xml = $"<Length {DataContractXml.Namespaces}/>";

        var read = () => DataContractXml.Read<Length>(xml);

        Assert.That(read, Throws.TypeOf<SerializationException>());
    }
}
