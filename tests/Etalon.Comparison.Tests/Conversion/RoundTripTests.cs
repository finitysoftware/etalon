using System.Globalization;
using Etalon.Quantities;
using Un = UnitsNet;
using UnUnits = UnitsNet.Units;

namespace Etalon.Comparison.Tests.Conversion;

/// <summary>
/// What a value goes through on its way in and out. Etalon holds every quantity in SI units, so a value read back in
/// the unit it was made in has been multiplied and divided. UnitsNet holds the value with its unit, and converts only
/// when another unit is read.
/// </summary>
[TestFixture]
public class RoundTripTests
{
    // 0.1, 0.2 … 100.0: a thousand values as people type them.
    private static readonly double[] Values = Enumerable.Range(1, 1000).Select(step => step / 10.0).ToArray();

    // 1, 2 … 1000: whole numbers of a prefixed unit.
    private static readonly double[] WholeNumbers = Enumerable.Range(1, 1000).Select(number => (double)number).ToArray();

    private static int CountChanged(Func<double, double> roundTrip) => Values.Count(value => roundTrip(value) != value);

    [Test]
    public void ReadInTheUnitItWasMadeIn_UnitsNetReturnsEveryValue_EtalonChangesSomeInTheLastBit()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CountChanged(value => Un.Length.FromFeet(value).Feet), Is.Zero);
            Assert.That(CountChanged(value => Un.Pressure.FromPoundsForcePerSquareInch(value).PoundsForcePerSquareInch), Is.Zero);
            Assert.That(CountChanged(value => Un.Temperature.FromDegreesFahrenheit(value).DegreesFahrenheit), Is.Zero);

            Assert.That(CountChanged(value => Length.FromFeet(value).Feet), Is.EqualTo(101));
            Assert.That(CountChanged(value => Length.FromMiles(value).Miles), Is.EqualTo(135));
            Assert.That(CountChanged(value => Pressure.FromPsi(value).Psi), Is.EqualTo(103));
            Assert.That(CountChanged(value => Volume.FromUSGallons(value).USGallons), Is.EqualTo(29));
            Assert.That(CountChanged(value => Angle.FromDegrees(value).Degrees), Is.EqualTo(61));
            Assert.That(CountChanged(value => Energy.FromElectronvolts(value).Electronvolts), Is.EqualTo(142));
            Assert.That(CountChanged(value => Power.FromHorsepower(value).Horsepower), Is.EqualTo(181));
            Assert.That(CountChanged(value => Temperature.FromDegreesFahrenheit(value).DegreesFahrenheit), Is.EqualTo(884));
        });
    }

    [Test]
    public void ReadInTheUnitItWasMadeIn_EtalonIsOffByAtMostOneUlp_ExceptOnAScaleWithAnOffset()
    {
        long WorstUlps(Func<double, double> roundTrip) => Values.Max(value => Precision.UlpsBetween(roundTrip(value), value));
        double WorstDegrees(Func<double, double> roundTrip) => Values.Max(value => Math.Abs(roundTrip(value) - value));

        Assert.Multiple(() =>
        {
            Assert.That(WorstUlps(value => Length.FromFeet(value).Feet), Is.EqualTo(1));
            Assert.That(WorstUlps(value => Power.FromHorsepower(value).Horsepower), Is.EqualTo(1));
            Assert.That(WorstUlps(value => Mass.FromSlugs(value).Slugs), Is.EqualTo(1));
            Assert.That(WorstDegrees(value => Temperature.FromDegreesFahrenheit(value).DegreesFahrenheit), Is.LessThan(2e-13));
        });
    }

    [Test]
    public void ThroughTheSIUnitAndBack_BothChangeSomeValues_UnitsNetMoreOftenForDegreesAndPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CountChanged(value => Un.Length.FromFeet(value).ToUnit(UnUnits.LengthUnit.Meter).Feet), Is.EqualTo(101));
            Assert.That(CountChanged(value => Length.FromMeters(Length.FromFeet(value).Meters).Feet), Is.EqualTo(101));

            Assert.That(CountChanged(value => Un.Length.FromMiles(value).ToUnit(UnUnits.LengthUnit.Meter).Miles), Is.EqualTo(135));
            Assert.That(CountChanged(value => Length.FromMeters(Length.FromMiles(value).Meters).Miles), Is.EqualTo(135));

            Assert.That(CountChanged(value => Un.Angle.FromDegrees(value).ToUnit(UnUnits.AngleUnit.Radian).Degrees), Is.EqualTo(262));
            Assert.That(CountChanged(value => Angle.FromRadians(Angle.FromDegrees(value).Radians).Degrees), Is.EqualTo(61));

            Assert.That(CountChanged(value => Un.Pressure.FromPoundsForcePerSquareInch(value).ToUnit(UnUnits.PressureUnit.Pascal).PoundsForcePerSquareInch), Is.EqualTo(128));
            Assert.That(CountChanged(value => Pressure.FromPascals(Pressure.FromPsi(value).Pascals).Psi), Is.EqualTo(103));

            Assert.That(CountChanged(value => Un.Temperature.FromDegreesFahrenheit(value).ToUnit(UnUnits.TemperatureUnit.Kelvin).DegreesFahrenheit), Is.EqualTo(873));
            Assert.That(CountChanged(value => Temperature.FromKelvins(Temperature.FromDegreesFahrenheit(value).Kelvins).DegreesFahrenheit), Is.EqualTo(884));

            Assert.That(CountChanged(value => Un.Temperature.FromDegreesCelsius(value).ToUnit(UnUnits.TemperatureUnit.Kelvin).DegreesCelsius), Is.EqualTo(800));
            Assert.That(CountChanged(value => Temperature.FromKelvins(Temperature.FromDegreesCelsius(value).Kelvins).DegreesCelsius), Is.EqualTo(800));
        });
    }

    [Test]
    public void TwelveInches_AreNotExactlyOneFoot_InEitherLibrary()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromInches(12).Feet, Is.EqualTo(0.9999999999999998));
            Assert.That(Un.Length.FromInches(12).Feet, Is.EqualTo(0.9999999999999998));
        });
    }

    [Test]
    public void APrefixBelowOne_EtalonDividesAndIsExact_UnitsNetMultipliesByAFractionAndMissesTheNearestDouble()
    {
        int CountInexact(string exponent, Func<double, double> toSI) => WholeNumbers.Count(number =>
            toSI(number) != Precision.Exact(number.ToString(CultureInfo.InvariantCulture) + "e" + exponent));

        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.FromMicrometers(5).Meters, Is.EqualTo(4.9999999999999996e-6));
            Assert.That(Length.FromMicrometers(5).Meters, Is.EqualTo(5e-6));

            Assert.That(CountInexact("-2", number => Un.Length.FromCentimeters(number).Meters), Is.EqualTo(129));
            Assert.That(CountInexact("-3", number => Un.Length.FromMillimeters(number).Meters), Is.EqualTo(144));
            Assert.That(CountInexact("-6", number => Un.Length.FromMicrometers(number).Meters), Is.EqualTo(300));
            Assert.That(CountInexact("-9", number => Un.Length.FromNanometers(number).Meters), Is.EqualTo(415));
            Assert.That(CountInexact("-6", number => Un.Mass.FromMilligrams(number).Kilograms), Is.EqualTo(271));
            Assert.That(CountInexact("-3", number => Un.ElectricCurrent.FromMilliamperes(number).Amperes), Is.EqualTo(144));
            Assert.That(CountInexact("-6", number => Un.ElectricCapacitance.FromMicrofarads(number).Farads), Is.EqualTo(300));
            Assert.That(CountInexact("-9", number => Un.Duration.FromNanoseconds(number).Seconds), Is.EqualTo(415));

            Assert.That(CountInexact("-2", number => Length.FromCentimeters(number).Meters), Is.Zero);
            Assert.That(CountInexact("-3", number => Length.FromMillimeters(number).Meters), Is.Zero);
            Assert.That(CountInexact("-6", number => Length.FromMicrometers(number).Meters), Is.Zero);
            Assert.That(CountInexact("-9", number => Length.FromNanometers(number).Meters), Is.Zero);
            Assert.That(CountInexact("-6", number => Mass.FromMilligrams(number).Kilograms), Is.Zero);
            Assert.That(CountInexact("-3", number => ElectricCurrent.FromMilliamperes(number).Amperes), Is.Zero);
            Assert.That(CountInexact("-6", number => Capacitance.FromMicrofarads(number).Farads), Is.Zero);
            Assert.That(CountInexact("-9", number => Time.FromNanoseconds(number).Seconds), Is.Zero);
        });
    }

    [Test]
    public void APrefixAboveOne_IsExactInBoth()
    {
        int CountInexact(Func<double, double> toSI) => WholeNumbers.Count(number => toSI(number) != number * 1000);

        Assert.Multiple(() =>
        {
            Assert.That(CountInexact(number => Un.Length.FromKilometers(number).Meters), Is.Zero);
            Assert.That(CountInexact(number => Length.FromKilometers(number).Meters), Is.Zero);
        });
    }
}
