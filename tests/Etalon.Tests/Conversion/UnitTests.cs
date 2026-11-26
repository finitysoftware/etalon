using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Conversion;

[TestFixture]
public class UnitTests
{
    [Test]
    public void Unit_HasTheNameOfItsReadbackPropertyAndItsSymbol()
    {
        var feet = Length.Units.Feet;

        Assert.That((feet.Name, feet.Symbol), Is.EqualTo((nameof(Length.Feet), "ft")));
    }

    [Test]
    public void Symbol_OfATemperatureDifference_HasADelta()
    {
        var symbols = new[] { TemperatureDifference.Units.DegreesCelsius.Symbol, TemperatureDifference.Units.DegreesFahrenheit.Symbol };

        Assert.That(symbols, Is.EqualTo(new[] { "Δ°C", "Δ°F" }));
    }

    [Test]
    public void Symbol_OfAMass_PutsThePrefixOnTheGram()
    {
        var symbols = new[] { Mass.Units.Milligrams.Symbol, Mass.Units.Grams.Symbol, Mass.Units.Kilograms.Symbol };

        Assert.That(symbols, Is.EqualTo(new[] { "mg", "g", "kg" }));
    }

    [Test]
    public void From_MakesTheQuantityThatIsSoManyOfTheUnit()
    {
        var kilometers = Length.Units.Kilometers;

        var length = kilometers.From(1.5);

        Assert.That(length, Is.EqualTo(Length.FromMeters(1500)));
    }

    [Test]
    public void Of_ReadsTheQuantityInTheUnit()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);

        var value = TemperatureDifference.Units.DegreesFahrenheit.Of(temperatureDifference);

        Assert.That(value, Is.EqualTo(18.0).Within(1e-9));
    }

    [Test]
    public void In_ReadsTheQuantityInTheUnit()
    {
        var length = Length.FromMeters(1500);

        var value = length.In(Length.Units.Kilometers);

        Assert.That(value, Is.EqualTo(1.5));
    }

    [Test]
    public void In_ThrowsForNoUnitAndNamesTheParameter()
    {
        var length = Length.FromMeters(1500);

        var read = () => length.In(null!);

        Assert.That(read, Throws.ArgumentNullException.With.Property("ParamName").EqualTo("unit"));
    }

    [Test]
    public void ToString_WithAUnit_WritesTheNumberInThatUnitWithItsSymbol()
    {
        var length = Length.FromFeet(6.5);

        var text = length.ToString(Length.Units.Feet, formatProvider: CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("6.5 ft"));
    }

    [Test]
    public void ToString_WithAUnit_KeepsSixSignificantDigitsAsTheDefaultTextDoes()
    {
        var length = Length.FromMeters(5000);

        var text = length.ToString(Length.Units.Feet, formatProvider: CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("16404.2 ft"));
    }

    [Test]
    public void ToString_WithAUnit_TakesAFormatAndACulture()
    {
        var length = Length.FromMeters(5000);

        var text = length.ToString(Length.Units.Kilometers, "F2", new CultureInfo("de-DE"));

        Assert.That(text, Is.EqualTo("5,00 km"));
    }

    [Test]
    public void ToString_WithAUnitThatHasNoSymbol_IsTheNumberAlone()
    {
        var ratio = Ratio.FromDecimalFractions(0.25);

        var text = ratio.ToString(Ratio.Units.DecimalFractions, formatProvider: CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("0.25"));
    }

    [Test]
    public void ToString_ThrowsForNoUnitAndNamesTheParameter()
    {
        var length = Length.FromMeters(1500);

        var write = () => length.ToString((Unit<Length>)null!);

        Assert.That(write, Throws.ArgumentNullException.With.Property("ParamName").EqualTo("unit"));
    }

    [Test]
    public void All_NamesEveryUnitOfTheQuantity()
    {
        var units = Length.Units.All;

        Assert.That(units, Does.Contain(Length.Units.Meters).And.Contain(Length.Units.Millimeters).And.Contain(Length.Units.Miles));
    }

    [Test]
    public void All_GoesFromTheSmallestUnitToTheLargest()
    {
        var names = Length.Units.All.Select(unit => unit.Name).ToList();
        string[] some = ["Millimeters", "Centimeters", "Inches", "Decimeters", "Feet", "Yards", "Meters", "Decameters", "Kilometers", "Miles"];

        Assert.Multiple(() =>
        {
            Assert.That((names[0], names[^1]), Is.EqualTo(("Quectometers", "Quettameters")));
            Assert.That(some.Select(name => names.IndexOf(name)), Is.Ordered);
        });
    }

    [Test]
    public void All_PlacesAUnitWithAnOffsetByTheSizeOfItsStep()
    {
        var names = Temperature.Units.All.Select(unit => unit.Name).ToList();
        string[] some = ["Decikelvins", "DegreesFahrenheit", "DegreesRankine", "Kelvins", "DegreesCelsius", "Decakelvins"];

        Assert.That(some.Select(name => names.IndexOf(name)), Is.Ordered);
    }

    [Test]
    public void AUnitWhoseQuantityIsKnownOnlyAtRunTime_MakesTheQuantityAndReadsIt()
    {
        IUnit psi = Pressure.Units.Psi;

        var quantity = psi.From(32);

        Assert.Multiple(() =>
        {
            Assert.That(quantity, Is.EqualTo(Pressure.FromPsi(32)));
            Assert.That(psi.Of(quantity), Is.EqualTo(Pressure.FromPsi(32).Psi));
        });
    }

    [Test]
    public void Of_ThrowsForAQuantityOfAnotherType()
    {
        IUnit feet = Length.Units.Feet;

        var read = () => feet.Of(Pressure.FromPascals(1));

        Assert.That(read, Throws.ArgumentException
            .With.Message.StartsWith("A unit of Length cannot read a Pressure.").And.Property("ParamName").EqualTo("quantity"));
    }

    [Test]
    public void Of_ThrowsForAPhysicalQuantity_WhichHasNoUnitsOfItsOwn()
    {
        IUnit feet = Length.Units.Feet;

        var read = () => feet.Of(new PhysicalQuantity(1, PhysicalQuantityType.Length));

        Assert.That(read, Throws.ArgumentException.With.Message.StartsWith("A unit of Length cannot read a PhysicalQuantity."));
    }

    [Test]
    public void Of_ThrowsForNoQuantityAndNamesTheParameter()
    {
        IUnit feet = Length.Units.Feet;

        var read = () => feet.Of(null!);

        Assert.That(read, Throws.ArgumentNullException.With.Property("ParamName").EqualTo("quantity"));
    }
}
