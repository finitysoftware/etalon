using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Conversion;

/// <summary>
/// One unit in SI units, in each library, against the value that defines the unit. The distance is counted in
/// doubles (ulp): 0 means the library holds the double nearest to the definition, which is the best any double
/// can do. Each case states the distance measured for each library.
/// </summary>
[TestFixture]
public class UnitDefinitionTests
{
    public sealed record Definition(
        string Unit, string Exact, string Source, Func<double> Etalon, Func<double> UnitsNet, long EtalonUlps, long UnitsNetUlps)
    {
        public override string ToString() => Unit;
    }

    private const string International1959 = "International yard and pound agreement, 1959";
    private const string Nist811 = "NIST SP 811 (2008), appendix B";

    private static readonly Definition[] Definitions =
    [
        new("inch = 0.0254 m", "0.0254", International1959,
            () => Length.FromInches(1).Meters, () => Un.Length.FromInches(1).Meters, 0, 0),
        new("foot = 0.3048 m", "0.3048", International1959,
            () => Length.FromFeet(1).Meters, () => Un.Length.FromFeet(1).Meters, 0, 0),
        new("yard = 0.9144 m", "0.9144", International1959,
            () => Length.FromYards(1).Meters, () => Un.Length.FromYards(1).Meters, 0, 0),
        new("mile = 1609.344 m", "1609.344", International1959,
            () => Length.FromMiles(1).Meters, () => Un.Length.FromMiles(1).Meters, 0, 0),
        new("mile = 5280 ft", "5280", International1959,
            () => Length.FromMiles(1).Feet, () => Un.Length.FromMiles(1).Feet, 0, 0),
        new("1 m in inches = 1/0.0254", "39.370078740157480314960629921259842519685", International1959,
            () => Length.FromMeters(1).Inches, () => Un.Length.FromMeters(1).Inches, 0, 0),
        new("nautical mile = 1852 m", "1852", "International Hydrographic Conference, 1929",
            () => Length.FromNauticalMiles(1).Meters, () => Un.Length.FromNauticalMiles(1).Meters, 0, 0),
        new("angstrom = 1e-10 m", "1e-10", Nist811,
            () => Length.FromAngstroms(1).Meters, () => Un.Length.FromAngstroms(1).Meters, 0, 0),

        new("pound = 0.453 592 37 kg", "0.45359237", International1959,
            () => Mass.FromPounds(1).Kilograms, () => Un.Mass.FromPounds(1).Kilograms, 0, 0),
        new("pound = 16 oz", "16", International1959,
            () => Mass.FromPounds(1).Ounces, () => Un.Mass.FromPounds(1).Ounces, 0, 0),
        new("ounce = 0.028 349 523 125 kg", "0.028349523125", International1959,
            () => Mass.FromOunces(1).Kilograms, () => Un.Mass.FromOunces(1).Kilograms, 0, 0),
        new("grain = 64.798 91 mg", "6.479891e-5", International1959,
            () => Mass.FromGrains(1).Kilograms, () => Un.Mass.FromGrains(1).Kilograms, 0, 0),
        new("stone = 14 lb = 6.350 293 18 kg", "6.35029318", International1959,
            () => Mass.FromStones(1).Kilograms, () => Un.Mass.FromStone(1).Kilograms, 0, 5832161517),
        new("slug = 1 lbf·s²/ft", "14.593902937206364829396325459317585301837270341207", Nist811 + ", from lbf and ft",
            () => Mass.FromSlugs(1).Kilograms, () => Un.Mass.FromSlugs(1).Kilograms, 0, 35349675),

        new("US gallon = 231 in³", "0.003785411784", Nist811,
            () => Volume.FromUSGallons(1).CubicMeters, () => Un.Volume.FromUsGallons(1).CubicMeters, 0, 0),
        new("US gallon in cubic inches = 231", "231", Nist811,
            () => Volume.FromUSGallons(1).CubicInches, () => Un.Volume.FromUsGallons(1).CubicInches, 1, 1),
        new("imperial gallon = 4.546 09 L", "0.00454609", "UK Weights and Measures Act 1985",
            () => Volume.FromImperialGallons(1).CubicMeters, () => Un.Volume.FromImperialGallons(1).CubicMeters, 0, 0),
        new("cubic inch = 0.0254³ m³", "1.6387064e-5", International1959,
            () => Volume.FromCubicInches(1).CubicMeters, () => Un.Volume.FromCubicInches(1).CubicMeters, 0, 0),
        new("cubic foot = 0.3048³ m³", "0.028316846592", International1959,
            () => Volume.FromCubicFeet(1).CubicMeters, () => Un.Volume.FromCubicFeet(1).CubicMeters, 0, 0),

        new("calorie (thermochemical) = 4.184 J", "4.184", Nist811,
            () => Energy.FromCalories(1).Joules, () => Un.Energy.FromCalories(1).Joules, 0, 0),
        new("kilocalorie (thermochemical) = 4184 J", "4184", Nist811,
            () => Energy.FromKilocalories(1).Joules, () => Un.Energy.FromKilocalories(1).Joules, 0, 0),
        new("British thermal unit (IT) = 1055.055 852 62 J", "1055.05585262", Nist811,
            () => Energy.FromBritishThermalUnits(1).Joules, () => Un.Energy.FromBritishThermalUnits(1).Joules, 0, 0),
        new("kilowatt hour = 3.6 MJ", "3600000", Nist811,
            () => Energy.FromKilowattHours(1).Joules, () => Un.Energy.FromKilowattHours(1).Joules, 0, 0),
        new("electronvolt = 1.602 176 634e-19 J", "1.602176634e-19", "SI 2019, exact; CODATA 2018 and 2022",
            () => Energy.FromElectronvolts(1).Joules, () => Un.Energy.FromElectronVolts(1).Joules, 0, 286614786),
        new("1 J in electronvolts = 1/e", "6241509074460762607.77624098093044589988696589617097112152742", "SI 2019, exact",
            () => Energy.FromJoules(1).Electronvolts, () => Un.Energy.FromJoules(1).ElectronVolts, 1, 262499431),

        new("horsepower (mechanical) = 550 ft·lbf/s", "745.69987158227022", Nist811 + ", from ft and lbf",
            () => Power.FromHorsepower(1).Watts, () => (double)Un.Power.FromMechanicalHorsepower(1).Watts, 0, 86831355925),
        new("horsepower (metric) = 75 kgf·m/s", "735.49875", Nist811,
            () => Power.FromMetricHorsepower(1).Watts, () => (double)Un.Power.FromMetricHorsepower(1).Watts, 0, 0),
        new("BTU (IT) per hour", "0.29307107017222222222222222222", Nist811,
            () => Power.FromBritishThermalUnitsPerHour(1).Watts, () => (double)Un.Power.FromBritishThermalUnitsPerHour(1).Watts, 0, 40032),

        new("pound-force = 4.448 221 615 260 5 N", "4.4482216152605", Nist811,
            () => Force.FromPoundsForce(1).Newtons, () => Un.Force.FromPoundsForce(1).Newtons, 0, 0),
        new("kilogram-force = 9.806 65 N", "9.80665", Nist811,
            () => Force.FromKilogramsForce(1).Newtons, () => Un.Force.FromKilogramsForce(1).Newtons, 0, 0),
        new("dyne = 1e-5 N", "1e-5", Nist811,
            () => Force.FromDynes(1).Newtons, () => Un.Force.FromDyne(1).Newtons, 0, 0),

        new("psi = 1 lbf/in²", "6894.7572931683613367226734453468906937813875627751", Nist811 + ", from lbf and in",
            () => Pressure.FromPsi(1).Pascals, () => Un.Pressure.FromPoundsForcePerSquareInch(1).Pascals, 0, 1),
        new("bar = 100 000 Pa", "100000", Nist811,
            () => Pressure.FromBars(1).Pascals, () => Un.Pressure.FromBars(1).Pascals, 0, 0),
        new("standard atmosphere = 101 325 Pa", "101325", Nist811,
            () => Pressure.FromAtmospheres(1).Pascals, () => Un.Pressure.FromAtmospheres(1).Pascals, 0, 0),
        new("atmosphere in psi", "14.695948775513449", Nist811 + ", from atm and psi",
            () => Pressure.FromAtmospheres(1).Psi, () => Un.Pressure.FromAtmospheres(1).PoundsForcePerSquareInch, 0, 1),
        new("torr = 101 325/760 Pa", "133.32236842105263157894736842105", Nist811,
            () => Pressure.FromTorr(1).Pascals, () => Un.Pressure.FromTorrs(1).Pascals, 0, 10523608655),
        new("millimeter of mercury (conventional) = 133.322 387 415 Pa", "133.322387415", "ISO 80000-4; BIPM SI brochure, 9th ed., table 8",
            () => Pressure.FromMillimetersOfMercury(1).Pascals, () => Un.Pressure.FromMillimetersOfMercury(1).Pascals, 0, 90951607),

        new("degree = π/180 rad", "0.017453292519943295769236907684886", "SI brochure, 9th ed., table 8",
            () => Angle.FromDegrees(1).Radians, () => Un.Angle.FromDegrees(1).Radians, 0, 0),
        new("revolution = 2π rad", "6.2831853071795864769252867665590", "Definition",
            () => Angle.FromRevolutions(1).Radians, () => Un.Angle.FromRevolutions(1).Radians, 0, 0),
        new("revolution = 360°", "360", "Definition",
            () => Angle.FromRevolutions(1).Degrees, () => Un.Angle.FromRevolutions(1).Degrees, 0, 0),
        new("degree per second = π/180 rad/s", "0.017453292519943295769236907684886", "SI brochure, 9th ed., table 8",
            () => AngularVelocity.FromDegreesPerSecond(1).RadiansPerSecond, () => Un.RotationalSpeed.FromDegreesPerSecond(1).RadiansPerSecond, 0, 0),
        new("revolution per minute = π/30 rad/s", "0.10471975511965977461542144610932", "Definition",
            () => AngularVelocity.FromRevolutionsPerMinute(1).RadiansPerSecond, () => Un.RotationalSpeed.FromRevolutionsPerMinute(1).RadiansPerSecond, 0, 24516),
        new("1 Hz as an angular velocity = 2π rad/s", "6.2831853071795864769252867665590", "ω = 2π·f",
            () => Frequency.FromHertz(1).ToAngularVelocity().RadiansPerSecond, () => Un.Frequency.FromHertz(1).RadiansPerSecond, 0, 22984),

        new("mile per hour = 0.447 04 m/s", "0.44704", International1959,
            () => Velocity.FromMilesPerHour(1).MetersPerSecond, () => Un.Speed.FromMilesPerHour(1).MetersPerSecond, 0, 0),
        new("knot = 1852/3600 m/s", "0.51444444444444444444444", Nist811,
            () => Velocity.FromKnots(1).MetersPerSecond, () => Un.Speed.FromKnots(1).MetersPerSecond, 0, 0),
        new("kilometer per hour = 1/3.6 m/s", "0.27777777777777777777777", "Definition",
            () => Velocity.FromKilometersPerHour(1).MetersPerSecond, () => Un.Speed.FromKilometersPerHour(1).MetersPerSecond, 0, 0),

        new("day = 86 400 s", "86400", "SI brochure, 9th ed., table 8",
            () => Time.FromDays(1).Seconds, () => Un.Duration.FromDays(1).Seconds, 0, 0),
        new("Julian year = 365.25 d", "31557600", "IAU",
            () => Time.FromYears(1).Seconds, () => Un.Duration.FromJulianYears(1).Seconds, 0, 0),

        new("0 °C = 273.15 K", "273.15", "ITS-90; SI brochure, 9th ed.",
            () => Temperature.FromDegreesCelsius(0).Kelvins, () => Un.Temperature.FromDegreesCelsius(0).Kelvins, 0, 0),
        new("100 °F = 340/9 °C", "37.777777777777777777777777", "t(°C) = (t(°F) − 32)·5/9",
            () => Temperature.FromDegreesFahrenheit(100).DegreesCelsius, () => Un.Temperature.FromDegreesFahrenheit(100).DegreesCelsius, 1, 1),
        new("100 °F in kelvins", "310.92777777777777777777777", "T = (t(°F) + 459.67)·5/9",
            () => Temperature.FromDegreesFahrenheit(100).Kelvins, () => Un.Temperature.FromDegreesFahrenheit(100).Kelvins, 1, 1),
        new("98.6 °F = 37 °C", "37", "t(°C) = (t(°F) − 32)·5/9",
            () => Temperature.FromDegreesFahrenheit(98.6).DegreesCelsius, () => Un.Temperature.FromDegreesFahrenheit(98.6).DegreesCelsius, 0, 0),
        new("−40 °C = −40 °F", "-40", "t(°F) = t(°C)·9/5 + 32",
            () => Temperature.FromDegreesCelsius(-40).DegreesFahrenheit, () => Un.Temperature.FromDegreesCelsius(-40).DegreesFahrenheit, 0, 2),
        new("491.67 °R = 273.15 K", "273.15", "T = T(°R)·5/9",
            () => Temperature.FromDegreesRankine(491.67).Kelvins, () => Un.Temperature.FromDegreesRankine(491.67).Kelvins, 0, 0),
        new("20 °C = 527.67 °R", "527.67", "T(°R) = (t(°C) + 273.15)·9/5",
            () => Temperature.FromDegreesCelsius(20).DegreesRankine, () => Un.Temperature.FromDegreesCelsius(20).DegreesRankine, 0, 0),
        new("difference of 1 °F = 5/9 K", "0.55555555555555555555555", "ΔT = Δt(°F)·5/9",
            () => TemperatureDifference.FromDegreesFahrenheit(1).Kelvins, () => Un.TemperatureDelta.FromDegreesFahrenheit(1).Kelvins, 0, 0),
        new("difference of 1 K = 1.8 °F", "1.8", "Δt(°F) = ΔT·9/5",
            () => TemperatureDifference.FromKelvins(1).DegreesFahrenheit, () => Un.TemperatureDelta.FromKelvins(1).DegreesFahrenheit, 0, 0),
        new("difference of 1 °R = 5/9 K", "0.55555555555555555555555", "ΔT = ΔT(°R)·5/9",
            () => TemperatureDifference.FromDegreesRankine(1).Kelvins, () => Un.TemperatureDelta.FromDegreesRankine(1).Kelvins, 0, 0),
    ];

    private static IEnumerable<TestCaseData> Cases() =>
        Definitions.Select(definition => new TestCaseData(definition).SetArgDisplayNames(definition.Unit));

    [TestCaseSource(nameof(Cases))]
    public void OneUnit_IsTheDefiningValue_ToTheMeasuredNumberOfUlps(Definition definition)
    {
        var exact = Precision.Exact(definition.Exact);

        Assert.Multiple(() =>
        {
            Assert.That(Precision.UlpsBetween(definition.Etalon(), exact), Is.EqualTo(definition.EtalonUlps), "Etalon");
            Assert.That(Precision.UlpsBetween(definition.UnitsNet(), exact), Is.EqualTo(definition.UnitsNetUlps), "UnitsNet");
        });
    }

    [Test]
    public void UnitsThatUnitsNetHoldsRoughly_AreOffByTheseRelativeErrors_WhileEtalonIsExact()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Precision.RelativeError((double)Un.Power.FromMechanicalHorsepower(1).Watts, 745.69987158227022), Is.EqualTo(1.32e-5).Within(0.01e-5), "hp: 745.69 W");
            Assert.That(Precision.RelativeError(Un.Mass.FromStone(1).Kilograms, 6.35029318), Is.EqualTo(8.16e-7).Within(0.01e-7), "stone: 6.350288 kg");
            Assert.That(Precision.RelativeError(Un.Pressure.FromTorrs(1).Pascals, 101325.0 / 760), Is.EqualTo(2.24e-6).Within(0.01e-6), "torr: 133.32266752 Pa");
            Assert.That(Precision.RelativeError(Un.Energy.FromElectronVolts(1).Joules, 1.602176634e-19), Is.EqualTo(4.31e-8).Within(0.01e-8), "eV: 1.602176565e-19 J, CODATA 2010");
            Assert.That(Precision.RelativeError(Un.Pressure.FromMillimetersOfMercury(1).Pascals, 133.322387415), Is.EqualTo(1.94e-8).Within(0.01e-8), "mmHg: 133.32239 Pa");
            Assert.That(Precision.RelativeError(Un.Mass.FromSlugs(1).Kilograms, 14.593902937206364), Is.EqualTo(4.30e-9).Within(0.01e-9), "slug: 14.593903 kg");
            Assert.That(Precision.RelativeError(Un.Frequency.FromHertz(1).RadiansPerSecond, 2 * Math.PI), Is.EqualTo(3.25e-12).Within(0.01e-12), "2π: 6.2831853072");
            Assert.That(Precision.RelativeError(Un.RotationalSpeed.FromRevolutionsPerMinute(1).RadiansPerSecond, Math.PI / 30), Is.EqualTo(3.25e-12).Within(0.01e-12), "rpm");
            Assert.That(Precision.RelativeError((double)Un.Power.FromBritishThermalUnitsPerHour(1).Watts, 1055.05585262 / 3600), Is.EqualTo(7.58e-12).Within(0.01e-12), "BTU/h: 0.29307107017 W");

            Assert.That(Power.FromHorsepower(1).Watts, Is.EqualTo(745.69987158227022));
            Assert.That(Mass.FromStones(1).Kilograms, Is.EqualTo(6.35029318));
            Assert.That(Pressure.FromTorr(1).Pascals, Is.EqualTo(101325.0 / 760));
            Assert.That(Energy.FromElectronvolts(1).Joules, Is.EqualTo(1.602176634e-19));
        });
    }

    [Test]
    public void Calorie_IsTheThermochemicalOneInBoth_AndOnlyEtalonHasTheOneOfTheInternationalTable()
    {
        var etalonCalories = UnitConversion.GetUnits(typeof(Energy))
            .Where(unit => unit.Name.Contains("calorie", StringComparison.OrdinalIgnoreCase))
            .Select(unit => unit.From(1).Value)
            .ToArray();
        var unitsNetCalories = Un.Energy.Info.UnitInfos
            .Where(unit => unit.Name.Contains("calorie", StringComparison.OrdinalIgnoreCase))
            .Select(unit => Un.Energy.From(1, unit.Value).Joules)
            .ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(etalonCalories, Is.EquivalentTo(new[] { 4.184, 4.1868, 4184.0 }));
            Assert.That(unitsNetCalories, Is.EquivalentTo(new[] { 4.184, 4184.0, 4184000.0 }));
        });
    }

    [Test]
    public void Horsepower_BothHaveTheMechanicalTheMetricAndTheElectrical_UnitsNetAlsoTheBoilerAndTheHydraulic()
    {
        var etalon = UnitConversion.GetUnits(typeof(Power)).Select(unit => unit.Name).Where(name => name.Contains("Horsepower", StringComparison.Ordinal));
        var unitsNet = Un.Power.Info.UnitInfos.Select(unit => unit.Name).Where(name => name.Contains("Horsepower", StringComparison.Ordinal));

        Assert.Multiple(() =>
        {
            Assert.That(etalon, Is.EquivalentTo(new[] { "Horsepower", "MetricHorsepower", "ElectricalHorsepower" }));
            Assert.That(unitsNet, Is.EquivalentTo(new[] { "BoilerHorsepower", "ElectricalHorsepower", "HydraulicHorsepower", "MechanicalHorsepower", "MetricHorsepower" }));
            Assert.That((double)Un.Power.FromElectricalHorsepower(1).Watts, Is.EqualTo(746.0), "exact, NIST SP 811");
            Assert.That(Power.FromElectricalHorsepower(1).Watts, Is.EqualTo(746.0));
            // NIST SP 811 gives 9 809.50 W for the boiler horsepower; UnitsNet is 3 W, 3·10⁻⁴, above it.
            Assert.That((double)Un.Power.FromBoilerHorsepower(1).Watts, Is.EqualTo(9812.5));
        });
    }
}
