using System.Text.RegularExpressions;
using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Breadth;

/// <summary>
/// Which quantities and units each library has. The pairing of a quantity of one library with that of the other is by
/// physical meaning, made by hand; the tests hold it to both libraries as they are.
/// </summary>
[TestFixture]
public partial class CoverageTests
{
    // Etalon's name, UnitsNet's name, for the same physical quantity where the two names differ.
    private static readonly Dictionary<string, string> Renamed = new()
    {
        ["AbsorbedDose"] = "AbsorbedDoseOfIonizingRadiation",
        ["AngularAcceleration"] = "RotationalAcceleration",
        ["AngularVelocity"] = "RotationalSpeed",
        ["Charge"] = "ElectricCharge",
        ["ChargeDensity"] = "ElectricChargeDensity",
        ["Conductance"] = "ElectricConductance",
        ["Conductivity"] = "ElectricConductivity",
        ["CurrentChangeRate"] = "ElectricCurrentGradient",
        ["CurrentDensity"] = "ElectricCurrentDensity",
        ["DoseEquivalent"] = "RadiationEquivalentDose",
        ["DoseEquivalentRate"] = "RadiationEquivalentDoseRate",
        ["Inductance"] = "ElectricInductance",
        ["LinearMassDensity"] = "LinearDensity",
        ["MassFlowRate"] = "MassFlow",
        ["MolarConcentration"] = "Molarity",
        ["MomentOfInertia"] = "MassMomentOfInertia",
        ["Momentum"] = "Impulse",
        ["PowerPerArea"] = "HeatFlux",
        ["RadiantExposure"] = "Irradiation",
        ["RadioactiveActivity"] = "Radioactivity",
        ["Reactance"] = "ElectricReactance",
        ["Resistance"] = "ElectricResistance",
        ["Resistivity"] = "ElectricResistivity",
        ["SecondMomentOfArea"] = "AreaMomentOfInertia",
        ["SpecificHeatCapacity"] = "SpecificEntropy",
        ["Susceptance"] = "ElectricSusceptance",
        ["TemperatureDifference"] = "TemperatureDelta",
        ["ThermalExpansionCoefficient"] = "CoefficientOfThermalExpansion",
        ["Time"] = "Duration",
        ["TorsionalStiffness"] = "RotationalStiffness",
        ["Velocity"] = "Speed",
        ["Voltage"] = "ElectricPotential",
        ["VoltageChangeRate"] = "ElectricPotentialChangeRate",
        ["VolumeFlowRate"] = "VolumeFlow",
        ["Wavenumber"] = "ReciprocalLength",
    };

    // Etalon types that UnitsNet folds into a quantity of the same units.
    private static readonly Dictionary<string, string> FoldedInUnitsNet = new()
    {
        ["BulkModulus"] = "Pressure",
        ["Curvature"] = "ReciprocalLength",
        ["DecayConstant"] = "Frequency",
        ["Heat"] = "Energy",
        ["HeatCapacity"] = "Entropy",
        ["MolarHeatCapacity"] = "MolarEntropy",
        ["Period"] = "Duration",
        ["ShearModulus"] = "Pressure",
        ["Stress"] = "Pressure",
        ["Wavelength"] = "Length",
        ["Work"] = "Energy",
        ["YoungModulus"] = "Pressure",
    };

    private static readonly string[] OnlyInEtalon =
    [
        "AbsorbedDoseRate", "AngularMomentum", "AngularWavenumber", "DampingCoefficient", "ElectricDipoleMoment", "ElectricDisplacement",
        "ElectricFlux", "FrequencyDrift", "LinearChargeDensity", "LuminousEfficacy", "MagneticDipoleMoment",
        "MagneticFieldStrength", "MagneticReluctance", "MagnetomotiveForce", "MolarCharge", "MolarVolume",
        "PhysicalAction", "Radiance", "RadiantIntensity", "SectionModulus", "SpecificPower", "ThermalConductance",
        "ThermalDiffusivity",
    ];

    // UnitsNet's second type for an Etalon quantity: a capacitance, a power per area, a power.
    private static readonly Dictionary<string, string> SecondNameInUnitsNet = new()
    {
        ["ElectricCapacitance"] = "Capacitance",
        ["Irradiance"] = "PowerPerArea",
        ["Luminosity"] = "Power",
    };

    private static readonly string[] OnlyInUnitsNet =
    [
        "AmplitudeRatio", "ApparentEnergy", "ApparentPower", "BitRate", "BrakeSpecificFuelConsumption", "Compressibility",
        "DoseAreaProduct", "ElectricAdmittance", "ElectricApparentEnergy", "ElectricApparentPower",
        "ElectricImpedance", "ElectricPotentialAc", "ElectricPotentialDc",
        "ElectricReactiveEnergy", "ElectricReactivePower", "ElectricSurfaceChargeDensity", "FluidResistance",
        "ForceChangeRate", "FuelEfficiency", "Information", "LeakRate", "Level",
        "LinearPowerDensity", "Magnetization", "MassConcentration", "MassFlux", "MassFraction", "Molality",
        "MolarFlow", "PorousMediumPermeability", "PowerRatio", "PressureChangeRate", "RadiationExposure",
        "RatioChangeRate", "ReactiveEnergy", "ReactivePower", "ReciprocalArea", "RelativeHumidity",
        "RotationalStiffnessPerLength", "Scalar", "SpecificFuelConsumption",
        "StandardVolumeFlow", "TorquePerLength", "Turbidity", "VitaminA",
        "VolumeConcentration", "VolumeFlowPerArea", "VolumePerLength", "WarpingMomentOfInertia",
    ];

    private static readonly string[] EtalonNames = UnitConversion.QuantityTypes.Select(type => type.Name).ToArray();
    private static readonly string[] UnitsNetNames = Un.Quantity.Infos.Select(info => info.Name).ToArray();

    [GeneratedRegex("^(Quecto|Ronto|Yocto|Zepto|Atto|Femto|Pico|Nano|Micro|Milli|Centi|Deci|Deca|Hecto|Kilo|Mega|Giga|Tera|Peta|Exa|Zetta|Yotta|Ronna|Quetta)[a-z]")]
    private static partial Regex SIPrefix();

    [Test]
    public void Quantities_Etalon118_UnitsNet135()
    {
        Assert.Multiple(() =>
        {
            Assert.That(EtalonNames, Has.Length.EqualTo(118));
            Assert.That(UnitsNetNames, Has.Length.EqualTo(135));
        });
    }

    [Test]
    public void Units_EtalonHasMoreWithEveryPrefix_UnitsNetMoreWithoutPrefixes()
    {
        var etalon = UnitConversion.QuantityTypes.SelectMany(type => UnitConversion.GetUnits(type)).Select(unit => unit.Name).ToArray();
        var unitsNet = Un.Quantity.Infos.SelectMany(info => info.UnitInfos).Select(unit => unit.Name).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(etalon, Has.Length.EqualTo(2793));
            Assert.That(unitsNet, Has.Length.EqualTo(1722));
            Assert.That(etalon.Count(name => !SIPrefix().IsMatch(name)), Is.EqualTo(272));
            Assert.That(unitsNet.Count(name => !SIPrefix().IsMatch(name)), Is.EqualTo(708));
        });
    }

    [Test]
    public void Every_EtalonQuantity_IsPairedOrListedAsMissingFromUnitsNet()
    {
        var shared = EtalonNames.Intersect(UnitsNetNames).ToArray();
        var accounted = shared.Concat(Renamed.Keys).Concat(FoldedInUnitsNet.Keys).Concat(OnlyInEtalon);

        Assert.Multiple(() =>
        {
            Assert.That(accounted, Is.EquivalentTo(EtalonNames));
            Assert.That(shared, Has.Length.EqualTo(48));
            Assert.That(Renamed.Values.Concat(FoldedInUnitsNet.Values).Distinct(), Is.SubsetOf(UnitsNetNames));
            Assert.That(OnlyInEtalon, Has.Length.EqualTo(23));
            Assert.That(OnlyInEtalon, Has.None.AnyOf(UnitsNetNames));
        });
    }

    [Test]
    public void Every_UnitsNetQuantity_IsPairedOrListedAsMissingFromEtalon()
    {
        var accounted = EtalonNames.Intersect(UnitsNetNames).Concat(Renamed.Values).Concat(SecondNameInUnitsNet.Keys).Concat(OnlyInUnitsNet).Distinct();

        Assert.Multiple(() =>
        {
            Assert.That(accounted, Is.EquivalentTo(UnitsNetNames));
            Assert.That(OnlyInUnitsNet, Has.Length.EqualTo(49));
            Assert.That(OnlyInUnitsNet, Has.None.AnyOf(EtalonNames));
            Assert.That(SecondNameInUnitsNet.Values, Is.SubsetOf(EtalonNames));
        });
    }

    [Test]
    public void Etalon_LacksUnitsThatUnitsNetHas()
    {
        Assert.Multiple(() =>
        {
            Assert.That(UnitConversion.GetUnits(typeof(Power)).Select(unit => unit.Name), Has.None.Contains("Boiler").And.None.Contains("Hydraulic"));
            Assert.That(UnitConversion.GetUnits(typeof(Energy)).Select(unit => unit.Name), Has.None.StartsWith("Therm"));
            Assert.That(UnitConversion.GetUnits(typeof(Pressure)).Select(unit => unit.Name), Has.None.Contains("Head").And.None.Contains("Elevation").And.None.Contains("WaterColumn"));
            Assert.That(UnitConversion.GetUnits(typeof(Volume)).Select(unit => unit.Name), Has.None.Contains("Pint").And.None.Contains("Cup").And.None.Contains("Quart"));
            Assert.That(UnitConversion.GetUnits(typeof(Length)).Select(unit => unit.Name), Has.None.Contains("SurveyFeet").And.None.Contains("Fathom").And.None.Contains("Chain"));

            // A pound-force along a foot is 0.3048 × 0.45359237 × 9.80665 J; UnitsNet holds ten of its digits.
            Assert.That(Energy.FromFootPoundsForce(1).Joules, Is.EqualTo(1.3558179483314004));
            Assert.That(Un.Energy.FromFootPounds(1).Joules, Is.EqualTo(1.355817948));
            // The conventional inch of mercury is 25.4 conventional millimeters of mercury, 3386.388640341 Pa.
            Assert.That(Pressure.FromInchesOfMercury(1).Pascals, Is.EqualTo(3386.388640341));
            Assert.That(Un.Pressure.FromInchesOfMercury(1).Pascals, Is.EqualTo(3386.388666670008));
        });
    }
}
