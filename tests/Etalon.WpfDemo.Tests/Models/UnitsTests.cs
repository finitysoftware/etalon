using Etalon.Quantities;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.Tests.Models;

[TestFixture]
[SetCulture("")]
public class UnitsTests
{
    [Test]
    public void Catalog_ListsEveryTypedQuantityInAlphabeticalOrder()
    {
        var names = QuantityCatalog.All.Select(quantity => quantity.Type.Name).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(names, Has.Length.EqualTo(Enum.GetValues<PhysicalQuantityType>().Length - 1));
            Assert.That(names, Does.Contain(nameof(Voltage)).And.Not.Contain(nameof(PhysicalQuantity)));
            Assert.That(names, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
        });
    }

    [Test]
    public void Catalog_FindsTheQuantitiesWhoseTitleHoldsAText()
    {
        var found = QuantityCatalog.Matching(" veloc ").Select(quantity => quantity.Title).ToArray();

        Assert.That(found, Is.EqualTo(new[] { "Angular Velocity", "Velocity" }));
    }

    [Test]
    public void Quantity_HasItsPrefixedAndAlternateUnitsWithTheirSymbols()
    {
        var units = QuantityCatalog.Of(typeof(Length)).Units;

        Assert.That(units, Does.Contain(new Unit(nameof(Length.Millimeters), "mm")).And.Contain(new Unit(nameof(Length.Miles), "mi")));
    }

    [Test]
    public void Quantity_ListsItsUnitsFromTheSmallestToTheLargest()
    {
        var length = QuantityCatalog.Of(typeof(Length)).Units.Select(unit => unit.Name).ToList();
        var charge = QuantityCatalog.Of(typeof(Charge)).Units.Select(unit => unit.Name).ToList();
        string[] someLengths =
        [
            nameof(Length.Millimeters), nameof(Length.Centimeters), nameof(Length.Inches), nameof(Length.Decimeters), nameof(Length.Feet),
            nameof(Length.Yards), nameof(Length.Meters), nameof(Length.Decameters), nameof(Length.Kilometers), nameof(Length.Miles),
        ];
        string[] someCharges =
        [
            nameof(Charge.Millicoulombs), nameof(Charge.Coulombs), nameof(Charge.MilliampereHours), nameof(Charge.Decacoulombs),
            nameof(Charge.Kilocoulombs), nameof(Charge.AmpereHours), nameof(Charge.Megacoulombs),
        ];

        Assert.Multiple(() =>
        {
            Assert.That((length[0], length[^1]), Is.EqualTo((nameof(Length.Quectometers), nameof(Length.Quettameters))));
            Assert.That(someLengths.Select(name => length.IndexOf(name)), Is.Ordered);
            Assert.That(someCharges.Select(name => charge.IndexOf(name)), Is.Ordered);
        });
    }

    [Test]
    public void Quantity_ListsAUnitWithAnOffsetByTheSizeOfItsStep()
    {
        var temperature = QuantityCatalog.Of(typeof(Temperature)).Units.Select(unit => unit.Name).ToList();
        string[] some =
        [
            nameof(Temperature.Decikelvins), nameof(Temperature.DegreesFahrenheit), nameof(Temperature.DegreesRankine),
            nameof(Temperature.Kelvins), nameof(Temperature.DegreesCelsius), nameof(Temperature.Decakelvins),
        ];

        Assert.That(some.Select(name => temperature.IndexOf(name)), Is.Ordered);
    }

    [Test]
    public void Quantity_SaysWhatItIsStoredIn()
    {
        var mass = QuantityCatalog.Of(typeof(Mass));

        Assert.That((mass.Title, mass.Symbol, mass.BaseFormula, mass.SIUnit), Is.EqualTo(("Mass", "kg", "kg", new Unit(nameof(Mass.Kilograms), "kg"))));
    }

    [Test]
    public void Quantity_ReadsATextWithOneOfItsUnitSymbols()
    {
        var voltage = QuantityCatalog.Of(typeof(Voltage));

        Assert.That((voltage.Parse("500 mV"), voltage.Parse("500 kg")), Is.EqualTo(((IPhysicalQuantity?)Voltage.FromVolts(0.5), (IPhysicalQuantity?)null)));
    }

    [TestCase(typeof(Length), "12.5 m")]
    [TestCase(typeof(Area), "12.5 ac")]
    [TestCase(typeof(MolarVolume), "12.5 L/mol")]
    [TestCase(typeof(Resistance), "12.5 Ω")]
    public void Quantity_GivesAnExampleOfATextItReads_WithASymbolThatCanBeTypedWhereItHasOne(Type type, string expected)
    {
        var quantity = QuantityCatalog.Of(type);

        Assert.That((quantity.Example, quantity.Parse(quantity.Example) is not null), Is.EqualTo((expected, true)));
    }

    [Test]
    public void Quantity_WithoutAUnit_IsMadeAndReadInItsSIUnit_ForEveryQuantity()
    {
        var others = QuantityCatalog.All
            .Where(quantity => quantity.Of(2.5, "").Value != 2.5 || quantity.In(quantity.Of(2.5, ""), "") != 2.5)
            .Select(quantity => quantity.Title);

        Assert.That(others, Is.Empty);
    }

    [Test]
    public void Quantity_IsMadeAndReadInAUnitByItsName()
    {
        var voltage = QuantityCatalog.Of(typeof(Voltage));

        var made = voltage.Of(250, nameof(Voltage.Millivolts));

        Assert.That((made, voltage.In(made, nameof(Voltage.Kilovolts))), Is.EqualTo(((IPhysicalQuantity)Voltage.FromVolts(0.25), 0.00025)));
    }

    [Test]
    public void Unit_SeparatesTheWordsOfItsName()
    {
        var celsius = new Unit(nameof(Temperature.DegreesCelsius), "°C");

        Assert.That((celsius.Title, celsius.Caption), Is.EqualTo(("Degrees Celsius", "°C  ·  Degrees Celsius")));
    }

    [Test]
    public void QuantityText_WritesAQuantityAsANumberInAUnit()
    {
        var text = QuantityText.Number(Voltage.FromVolts(3.3), nameof(Voltage.Millivolts));

        Assert.That(text, Is.EqualTo("3300"));
    }

    [Test]
    public void QuantityText_ReadsANumberInAUnitAsThatQuantity()
    {
        var read = QuantityText.Read("250", typeof(Voltage), nameof(Voltage.Millivolts));
        var rejected = QuantityText.Read("abc", typeof(Voltage), nameof(Voltage.Millivolts));

        Assert.That((read, rejected), Is.EqualTo(((IPhysicalQuantity?)Voltage.FromMillivolts(250), (IPhysicalQuantity?)null)));
    }
}
