using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Etalon.Quantities;
using Etalon.Tests.Shared;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityDataContractTests
{
    [Test]
    public void Quantity_IsWrittenWithItsValueTypeAndExponent()
    {
        var squaredPower = new PhysicalQuantity(8, PhysicalQuantityType.Power, exponent: 2);

        var xml = DataContractXml.Write(squaredPower);

        Assert.That(xml, Is.EqualTo(
            $"<PhysicalQuantity {DataContractXml.Namespaces}><Exponent>2</Exponent><Type>Power</Type><Value>8</Value></PhysicalQuantity>"));
    }

    [Test]
    public void Quantity_IsReadWithItsValueTypeAndExponent()
    {
        var xml = $"<PhysicalQuantity {DataContractXml.Namespaces}><Exponent>2</Exponent><Type>Power</Type><Value>8</Value></PhysicalQuantity>";

        var quantity = DataContractXml.Read<PhysicalQuantity>(xml);

        Assert.That((quantity.Value, quantity.Type, quantity.Exponent), Is.EqualTo((8.0, PhysicalQuantityType.Power, 2)));
    }

    [TestCase("<Type>Power</Type><Value>8</Value>")]
    [TestCase("<Exponent>2</Exponent><Value>8</Value>")]
    [TestCase("<Exponent>2</Exponent><Type>Power</Type>")]
    public void Quantity_IsNotReadWithoutOneOfItsMembers(string members)
    {
        var xml = $"<PhysicalQuantity {DataContractXml.Namespaces}>{members}</PhysicalQuantity>";

        var read = () => DataContractXml.Read<PhysicalQuantity>(xml);

        Assert.That(read, Throws.TypeOf<SerializationException>());
    }

    [Test]
    public void Quantity_IsNotReadWithAnExponentOfZero()
    {
        var xml = $"<PhysicalQuantity {DataContractXml.Namespaces}><Exponent>0</Exponent><Type>Power</Type><Value>8</Value></PhysicalQuantity>";

        var read = () => DataContractXml.Read<PhysicalQuantity>(xml);

        Assert.That(read, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void Quantity_IsNotReadFromDataContractJsonWithATypeThatIsNotAQuantity()
    {
        var json = "{\"Exponent\":1,\"Type\":999,\"Value\":8}";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var read = () => new DataContractJsonSerializer(typeof(PhysicalQuantity)).ReadObject(stream);

        Assert.That(read, Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
