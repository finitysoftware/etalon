using System.Globalization;
using System.Text.Json;
using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixtureSource(typeof(QuantityTypes), nameof(QuantityTypes.All))]
public class EveryQuantityTests<T> where T : struct, IPhysicalQuantity<T>, IParsable<T>, IFormattable
{
    [Test]
    public void Text_SurvivesToStringAndParse()
    {
        var quantity = T.FromSI(2.5);

        var text = quantity.ToString(null, CultureInfo.InvariantCulture);
        var parsed = T.Parse(text, CultureInfo.InvariantCulture);

        Assert.That(parsed, Is.EqualTo(quantity));
    }

    [Test]
    public void Value_SurvivesJson()
    {
        var quantity = T.FromSI(1.0 / 3);

        var json = JsonSerializer.Serialize(quantity);
        var read = JsonSerializer.Deserialize<T>(json);

        Assert.That(read, Is.EqualTo(quantity));
    }

    [Test]
    public void Value_SurvivesADataContract()
    {
        var quantity = T.FromSI(1.0 / 3);

        var read = DataContractXml.Read<T>(DataContractXml.Write(quantity));

        Assert.That(read, Is.EqualTo(quantity));
    }

    [Test]
    public void FromSI_KeepsTheValueItIsGiven()
    {
        var quantity = T.FromSI(2.5);

        var value = quantity.Value;

        Assert.That(value, Is.EqualTo(2.5));
    }

    [Test]
    public void EveryUnit_MakesWhatItsFactoryMakes()
    {
        var mismatched = Units
            .Where(unit => !unit.From(1.0 / 3).Equals(typeof(T).GetMethod("From" + unit.Name, [typeof(double)])!.Invoke(null, [1.0 / 3])))
            .Select(unit => unit.Name);

        Assert.That(mismatched, Is.Empty);
    }

    [Test]
    public void EveryUnit_ReadsWhatItsPropertyReads()
    {
        var quantity = T.FromSI(1.0 / 3);

        var mismatched = Units
            .Where(unit => !unit.Of(quantity).Equals(typeof(T).GetProperty(unit.Name)!.GetValue(quantity)))
            .Select(unit => unit.Name);

        Assert.That(mismatched, Is.Empty);
    }

    [Test]
    public void EveryUnit_IsAMemberOfUnitsUnderItsName()
    {
        var members = typeof(T).GetNestedType("Units")!.GetProperties()
            .Where(property => property.PropertyType == typeof(Unit<T>))
            .Select(property => (property.Name, Unit: (Unit<T>)property.GetValue(null)!));

        Assert.That(members, Is.EquivalentTo(Units.Select(unit => (unit.Name, Unit: unit))));
    }

    private static IReadOnlyList<Unit<T>> Units =>
        (IReadOnlyList<Unit<T>>)typeof(T).GetNestedType("Units")!.GetProperty("All")!.GetValue(null)!;
}
