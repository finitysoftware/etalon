using System.Globalization;
using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Breadth;

/// <summary>Writing a quantity as text and reading it back.</summary>
[TestFixture]
public class TextTests
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    [Test]
    public void DefaultText_EtalonKeepsSixSignificantDigits_UnitsNetTwoDecimals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMeters(1.23456789).ToString(null, Invariant), Is.EqualTo("1.23457 m"));
            Assert.That(Un.Length.FromMeters(1.23456789).ToString(Invariant), Is.EqualTo("1.23 m"));
        });
    }

    [Test]
    public void ACulture_SetsTheDecimalSeparatorInBoth_AndOnlyUnitsNetGroupsDigitsAndTranslatesSymbols()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMeters(1234.5).ToString(null, German), Is.EqualTo("1234,5 m"));
            Assert.That(Un.Length.FromMeters(1234.5).ToString(German), Is.EqualTo("1.234,5 m"));
            Assert.That(Length.FromMeters(1234.5).ToString(null, Russian), Is.EqualTo("1234,5 m"));
            Assert.That(Un.Length.FromMeters(1234.5).ToString(Russian), Is.EqualTo("1 234,5 м"));
        });
    }

    [Test]
    public void ParsingInACulture_ReadsTheDecimalSeparatorInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.Parse("1,5 km", German).Meters, Is.EqualTo(1500.0));
            Assert.That(Un.Length.Parse("1,5 km", German).Meters, Is.EqualTo(1500.0));
        });
    }

    [Test]
    public void ParsingATranslatedSymbol_OnlyUnitsNetReadsIt()
    {
        var etalon = () => Length.Parse("5 м", Russian);

        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.Parse("5 м", Russian).Meters, Is.EqualTo(5.0));
            Assert.That(etalon, Throws.TypeOf<FormatException>());
        });
    }

    [Test]
    public void ParsingAGroupSeparator_OnlyUnitsNetReadsIt()
    {
        var etalon = () => Length.Parse("1,000 m", Invariant);

        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.Parse("1,000 m", Invariant).Meters, Is.EqualTo(1000.0));
            Assert.That(etalon, Throws.TypeOf<FormatException>());
        });
    }

    [Test]
    public void ParsingKilowattHours_EtalonReadsOnlyItsOwnSymbol_UnitsNetOnlyKWh()
    {
        var etalonKWh = () => Energy.Parse("2 kWh", Invariant);
        var unitsNetDot = () => Un.Energy.Parse("2 kW·h", Invariant);

        Assert.Multiple(() =>
        {
            Assert.That(Energy.Parse("2 kW·h", Invariant).Joules, Is.EqualTo(7.2e6));
            Assert.That(etalonKWh, Throws.TypeOf<FormatException>());
            Assert.That(Un.Energy.Parse("2 kWh", Invariant).Joules, Is.EqualTo(7.2e6));
            Assert.That(unitsNetDot, Throws.TypeOf<FormatException>());
        });
    }

    [Test]
    public void ParsingASquareMeter_BothReadTheSuperscript_UnitsNetAlsoTheCaret()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.Parse("3 m²", Invariant).SquareMeters, Is.EqualTo(3.0));
            Assert.That(Un.Area.Parse("3 m²", Invariant).SquareMeters, Is.EqualTo(3.0));
            Assert.That(Un.Area.Parse("3 m^2", Invariant).SquareMeters, Is.EqualTo(3.0));
        });
    }

    [Test]
    public void ParsingMicro_EtalonReadsBothCharactersExactly_UnitsNetReadsTheMicroSignOnlyAndMissesTheNearestDouble()
    {
        var unitsNetGreekMu = () => Un.Length.Parse("5 μm", Invariant);

        Assert.Multiple(() =>
        {
            Assert.That(Length.Parse("5 µm", Invariant).Meters, Is.EqualTo(5e-6));
            Assert.That(Length.Parse("5 μm", Invariant).Meters, Is.EqualTo(5e-6));
            Assert.That(Un.Length.Parse("5 µm", Invariant).Meters, Is.EqualTo(4.9999999999999996e-6));
            Assert.That(unitsNetGreekMu, Throws.TypeOf<FormatException>());
        });
    }

    [Test]
    public void ParsingTheOhm_EtalonReadsBothCharacters_UnitsNetOnlyTheGreekOmega()
    {
        var unitsNetOhmSign = () => Un.ElectricResistance.Parse("2 Ω", Invariant);

        Assert.Multiple(() =>
        {
            Assert.That(Resistance.Parse("2 Ω", Invariant).Ohms, Is.EqualTo(2.0));
            Assert.That(Resistance.Parse("2 Ω", Invariant).Ohms, Is.EqualTo(2.0));
            Assert.That(Un.ElectricResistance.Parse("2 Ω", Invariant).Ohms, Is.EqualTo(2.0));
            Assert.That(unitsNetOhmSign, Throws.Exception);
        });
    }

    [Test]
    public void ParsingFeetAndInches_IsInUnitsNetOnly()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.ParseFeetInches("5' 3\"", Invariant).Meters, Is.EqualTo(1.6002).Within(1e-12));
            Assert.That(typeof(Length).GetMethod("ParseFeetInches"), Is.Null);
        });
    }

    [Test]
    public void ParsingADifferenceOfTemperature_EtalonWritesAndReadsADelta_UnitsNetWritesOne()
    {
        var difference = Temperature.FromDegreesCelsius(30) - Temperature.FromDegreesCelsius(20);
        var unitsNetDifference = Un.Temperature.FromDegreesCelsius(30) - Un.Temperature.FromDegreesCelsius(20);

        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesFahrenheit(9).ToString(null, Invariant), Does.Contain("K"));
            Assert.That(UnitConversion.GetUnits(typeof(TemperatureDifference)).Select(unit => unit.Symbol), Does.Contain("Δ°F"));
            Assert.That(difference.ToString(null, Invariant), Is.EqualTo("10 K"));
            Assert.That(unitsNetDifference.ToString(Invariant), Is.EqualTo("10 ∆K"));
        });
    }
}
