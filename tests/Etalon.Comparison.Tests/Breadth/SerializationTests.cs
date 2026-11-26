using System.Runtime.Serialization;
using System.Text.Json;
using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Breadth;

/// <summary>
/// Serialization with what .NET ships. UnitsNet publishes a JSON converter for Newtonsoft.Json as the separate package
/// UnitsNet.Serialization.JsonNet, which is not referenced here and not compared.
/// </summary>
[TestFixture]
public class SerializationTests
{
    [Test]
    public void SystemTextJson_EtalonWritesTheSIValueAndReadsItBack_UnitsNetCannotWriteAQuantity()
    {
        var json = JsonSerializer.Serialize(Length.FromFeet(2));
        var unitsNet = () => JsonSerializer.Serialize(Un.Length.FromFeet(2));

        Assert.Multiple(() =>
        {
            Assert.That(json, Is.EqualTo("0.6096"));
            Assert.That(JsonSerializer.Deserialize<Length>(json).Feet, Is.EqualTo(2.0));
            Assert.That(unitsNet, Throws.TypeOf<JsonException>().With.Message.Contains("object cycle"));
        });
    }

    [Test]
    public void DataContract_BothKeepTheValue_UnitsNetAlsoTheUnitItWasMadeIn()
    {
        Assert.Multiple(() =>
        {
            Assert.That(RoundTrip(Un.Length.FromFeet(2)), Is.EqualTo(Un.Length.FromFeet(2)));
            Assert.That(RoundTrip(Un.Length.FromFeet(2)).Unit, Is.EqualTo(Un.Units.LengthUnit.Foot));
            Assert.That(RoundTrip(Length.FromFeet(2)), Is.EqualTo(Length.FromFeet(2)));
        });
    }

    private static T RoundTrip<T>(T value)
    {
        var serializer = new DataContractSerializer(typeof(T));
        using var stream = new MemoryStream();
        serializer.WriteObject(stream, value);
        stream.Position = 0;

        return (T)serializer.ReadObject(stream)!;
    }
}
