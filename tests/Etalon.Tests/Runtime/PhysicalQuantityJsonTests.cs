using System.Text.Json;
using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityJsonTests
{
    [Test]
    public void Quantity_IsWrittenWithItsValueTypeAndExponent()
    {
        var squaredPower = new PhysicalQuantity(8, PhysicalQuantityType.Power, exponent: 2);

        var json = JsonSerializer.Serialize(squaredPower);

        Assert.That(json, Is.EqualTo("{\"Value\":8,\"Type\":\"Power\",\"Exponent\":2}"));
    }

    [Test]
    public void Quantity_IsReadWithItsValueTypeAndExponent()
    {
        var json = "{\"Value\":8,\"Type\":\"Power\",\"Exponent\":2}";

        var quantity = JsonSerializer.Deserialize<PhysicalQuantity>(json);

        Assert.That((quantity.Value, quantity.Type, quantity.Exponent), Is.EqualTo((8.0, PhysicalQuantityType.Power, 2)));
    }

    [Test]
    public void Quantity_IsNotReadWithATypeThatIsNotAQuantity()
    {
        var json = "{\"Value\":8,\"Type\":999,\"Exponent\":1}";

        var read = () => JsonSerializer.Deserialize<PhysicalQuantity>(json);

        Assert.That(read, Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
