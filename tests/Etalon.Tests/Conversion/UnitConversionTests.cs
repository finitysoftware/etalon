using System.Globalization;
using Etalon.Quantities;
using Etalon.Tests.Shared;

namespace Etalon.Tests.Conversion;

[TestFixture]
public class UnitConversionTests
{
    [Test]
    public void GetUnits_AreTheUnitsOfTheQuantity()
    {
        var units = UnitConversion.GetUnits(typeof(Length));

        Assert.That(units, Is.SameAs(Length.Units.All));
    }

    [Test]
    public void GetUnits_OfEveryQuantity_AreItsFactoriesWithAReadbackOfTheSameName()
    {
        var mismatched = QuantityTypes.All
            .Where(type => !UnitConversion.GetUnits(type).Select(unit => unit.Name).Order().SequenceEqual(FactoriesWithAReadback(type).Order()))
            .Select(type => type.Name)
            .ToArray();

        Assert.That(mismatched, Is.Empty);
    }

    [Test]
    public void GetUnits_OfANullableQuantityType_AreTheUnitsOfTheQuantity()
    {
        var units = UnitConversion.GetUnits(typeof(Length?));

        Assert.That(units, Is.SameAs(Length.Units.All));
    }

    [Test]
    public void GetUnits_ThrowsForNoTypeAndNamesTheParameter()
    {
        var list = () => UnitConversion.GetUnits(null!);

        Assert.That(list, Throws.ArgumentNullException.With.Property("ParamName").EqualTo("type"));
    }

    [Test]
    public void GetUnits_ThrowsForATypeThatIsNotAQuantity()
    {
        var list = () => UnitConversion.GetUnits(typeof(string));

        Assert.That(list, Throws.TypeOf<ArgumentException>()
            .With.Message.StartsWith("Unknown quantity type: String").And.Property("ParamName").EqualTo("type"));
    }

    [Test]
    public void QuantityTypes_AreTheTypedQuantities()
    {
        var types = UnitConversion.QuantityTypes;

        Assert.That(types, Is.EquivalentTo(QuantityTypes.All));
    }

    [Test]
    public void QuantityTypes_AreInAlphabeticalOrder()
    {
        var names = UnitConversion.QuantityTypes.Select(type => type.Name);

        Assert.That(names, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
    }

    [Test]
    public void TryParse_ReadsATextAsTheQuantityOfTheType()
    {
        var read = UnitConversion.TryParse(typeof(Voltage), "500 mV", CultureInfo.InvariantCulture, out var quantity);

        Assert.That((read, quantity), Is.EqualTo((true, (IPhysicalQuantity?)Voltage.FromVolts(0.5))));
    }

    [Test]
    public void TryParse_OfATextInAUnitOfAnotherQuantity_ReadsNothing()
    {
        var read = UnitConversion.TryParse(typeof(Voltage), "500 kg", CultureInfo.InvariantCulture, out var quantity);

        Assert.That((read, quantity), Is.EqualTo((false, (IPhysicalQuantity?)null)));
    }

    [Test]
    public void TryParse_OfEveryQuantity_ReadsTheTextTheQuantityWrites()
    {
        var unread = QuantityTypes.All
            .Where(type =>
            {
                var written = (IFormattable)UnitConversion.GetUnits(type)[0].From(1.5);
                var read = UnitConversion.TryParse(type, written.ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, out var quantity);
                return !read || !written.Equals(quantity);
            })
            .Select(type => type.Name)
            .ToArray();

        Assert.That(unread, Is.Empty);
    }

    [Test]
    public void TryParse_OfANullableQuantityType_ReadsTheQuantity()
    {
        var read = UnitConversion.TryParse(typeof(Voltage?), "500 mV", CultureInfo.InvariantCulture, out var quantity);

        Assert.That((read, quantity), Is.EqualTo((true, (IPhysicalQuantity?)Voltage.FromVolts(0.5))));
    }

    [Test]
    public void TryParse_ThrowsForNoTypeAndNamesTheParameter()
    {
        var parse = () => UnitConversion.TryParse(null!, "500 mV", CultureInfo.InvariantCulture, out _);

        Assert.That(parse, Throws.ArgumentNullException.With.Property("ParamName").EqualTo("type"));
    }

    [Test]
    public void TryParse_ThrowsForATypeThatIsNotAQuantity()
    {
        var parse = () => UnitConversion.TryParse(typeof(string), "500 mV", CultureInfo.InvariantCulture, out _);

        Assert.That(parse, Throws.TypeOf<ArgumentException>()
            .With.Message.StartsWith("Unknown quantity type: String").And.Property("ParamName").EqualTo("type"));
    }

    // A unit is a factory From…(double) with a readback property of the same name.
    private static IEnumerable<string> FactoriesWithAReadback(Type type) =>
        type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(method => method.Name.StartsWith("From", StringComparison.Ordinal) && method.ReturnType == type)
            .Where(method => method.GetParameters() is [{ } parameter] && parameter.ParameterType == typeof(double))
            .Select(method => method.Name["From".Length..])
            .Where(name => type.GetProperty(name)?.PropertyType == typeof(double));
}
