using System;
using System.Collections.Generic;
using System.Linq;

namespace Etalon.Generator.SourceGenerator;

// The number of each member is the number of the public PhysicalQuantityType: add a quantity at the end, never in
// the middle, and never remove or reorder one.
internal enum QType
{
    Dimensionless, Mass, Length, Time, Temperature,
    Area, Volume, Velocity, Acceleration,
    Force, Energy, Power, Momentum, Density, PowerPerArea,
    Pressure, Stress, YoungModulus, EnergyDensity,
    Work, Heat, Torque,
    Frequency, DecayConstant, RadioactiveActivity,
    Ratio,
    Voltage, Current, Resistance, Charge,
    Capacitance, Inductance, Conductance,
    ElectricField, MagneticField, MagneticFlux,
    Resistivity, Conductivity,
    TemperatureDifference,
    AmountOfSubstance, LuminousIntensity, LuminousFlux, Illuminance,
    Angle, AngularVelocity, AngularAcceleration,
    ForcePerLength, DynamicViscosity, MomentOfInertia, AngularMomentum, VolumeFlowRate, SpecificEnergy,
    HeatCapacity, Entropy, SpecificHeatCapacity, ThermalExpansionCoefficient, ThermalConductivity,
    CurrentDensity, ElectricFlux, ElectricDipoleMoment, MagneticDipoleMoment, MagneticFieldStrength,
    Permittivity, Permeability,
    PhysicalAction, FrequencyDrift, MolarMass, TorsionalStiffness, Luminance,
    MassFlowRate, KinematicViscosity, ThermalConductance, ElectricDisplacement, LinearMassDensity,
    SolidAngle,
    MolarEntropy, MolarConcentration,
    MolarHeatCapacity, MolarEnergy, MolarVolume, MolarCharge,
    HeatTransferCoefficient, ThermalResistance,
    RadiantIntensity, Radiance, AbsorbedDose, DoseEquivalent,
    ChargeDensity, LinearChargeDensity, MagnetomotiveForce, MagneticReluctance,
    Wavenumber, AngularWavenumber, AreaDensity,
    LuminousEfficacy,
    AbsorbedDoseRate, DoseEquivalentRate, Curvature,
    SpecificPower,
    SecondMomentOfArea, SectionModulus, ShearModulus, BulkModulus,
    Wavelength, Period, Reactance, Susceptance,
    VoltageChangeRate,
    CurrentChangeRate,
    Jerk,
    TemperatureGradient,
    TemperatureChangeRate,
    SpecificVolume,
    SpecificWeight,
    VolumetricHeatCapacity,
    RadiantExposure,
    ThermalDiffusivity,
    DampingCoefficient,
    PowerDensity,
}

internal enum Op { Multiply, Divide }

internal class UnitInfo
{
    public string UnitPlural { get; }
    public string Symbol { get; }
    public double BaseToSI { get; }

    /// <summary>Symbol of the SI unit the value is stored in: "kg" for a unit declared in grams.</summary>
    public string SISymbol =>
        PhysicsDefinitions.Prefixes.First(p => Math.Abs(p.Multiplier * BaseToSI - 1.0) < 1e-15).Symbol + Symbol;

    /// <summary>
    /// The SI prefixes this unit takes. A prefix is only right on a unit that starts with a simple unit to the
    /// first power: "kilo" in front of "square meters" would mean 1000 m², not km².
    /// </summary>
    public IEnumerable<PrefixInfo> Prefixes { get; }

    public UnitInfo(string unitPlural, string symbol, double baseToSI = 1.0, bool prefixable = true)
    {
        UnitPlural = unitPlural;
        Symbol = symbol;
        BaseToSI = baseToSI;
        Prefixes = prefixable
            ? PhysicsDefinitions.Prefixes
            : PhysicsDefinitions.Prefixes.Where(p => p.Name == "").ToArray();
    }
}

/// <summary>
/// Non-SI unit with factor and optional offset.
/// Formula: SI_value = (input_value - Zero) * Factor / Divisor + Offset
/// Reverse: input_value = (SI_value - Offset) * Divisor / Factor + Zero
/// Most units: offset = 0 (pure scaling).
/// Temperature: offset != 0 (Celsius, Fahrenheit).
/// A unit that is a quotient of whole numbers states both of them: a double holds 5 and 9 exactly and not
/// 5/9, so 9 °F of difference is 9 * 5 / 9 = 5 K, which 9 * (5/9) is not.
/// </summary>
internal class AltUnit
{
    public string Name { get; }         // property name, e.g. "Miles", "DegreesCelsius"
    public double Factor { get; }       // multiplier to SI
    public double Divisor { get; }      // divisor to SI (after factor)
    public double Offset { get; }       // additive offset to SI (after factor and divisor)
    public double Zero { get; }         // the value in this unit that the offset stands for: 32 °F is 273.15 K
    public string Symbol { get; }       // display symbol, e.g. "mi", "°C"

    public AltUnit(string name, double factor, double offset = 0.0, string symbol = "", double divisor = 1.0, double zero = 0.0)
    {
        Name = name;
        Factor = factor;
        Divisor = divisor;
        Offset = offset;
        Zero = zero;
        Symbol = symbol;
    }
}

/// <summary>One energy domain: which quantity plays which role in it.</summary>
internal class Domain
{
    public QType Effort { get; }
    public QType Flow { get; }
    public QType? Momentum { get; set; }
    public QType? Displacement { get; set; }
    public QType Energy { get; set; } = QType.Energy;
    public QType? Resistance { get; set; }
    public QType? Conductance { get; set; }
    public QType? Capacitance { get; set; }
    public QType? Inertia { get; set; }
    public QType? FlowRate { get; set; }
    public QType? Reactance { get; set; }
    public QType? Susceptance { get; set; }

    public Domain(QType effort, QType flow)
    {
        Effort = effort;
        Flow = flow;
    }
}

internal class Bridge
{
    public Domain Low { get; }
    public Domain High { get; }
    public QType Modulus { get; }

    public Bridge(Domain low, Domain high, QType modulus)
    {
        Low = low;
        High = high;
        Modulus = modulus;
    }
}

/// <summary>Result = Left × Right.</summary>
internal class Relation
{
    public QType Result { get; }
    public QType Left { get; }
    public QType Right { get; }

    public Relation(QType result, QType left, QType right)
    {
        Result = result;
        Left = left;
        Right = right;
    }
}

/// <summary>
/// Result = Factor × the product of the terms, each raised to its power. Emitted as a named method on the result.
/// A term of the type Dimensionless is a plain number, such as a count. A formula that holds through a physical
/// constant names it, and the constant is one more factor with its own units, or a divisor where its power is -1.
/// A formula whose result is Dimensionless gives a plain number and is a method of DimensionlessNumbers.
/// </summary>
internal class Formula
{
    public QType Result { get; }
    public string Name { get; }
    public double Factor { get; }
    public (string Name, QType Type, int Power)[] Terms { get; }
    public Constant? Constant { get; set; }
    public int ConstantPower { get; set; } = 1;

    public Formula(QType result, string name, double factor, params (string Name, QType Type, int Power)[] terms)
    {
        Result = result;
        Name = name;
        Factor = factor;
        Terms = terms;
    }
}

/// <summary>
/// A constant of physics and its value in SI units. One that is a quantity of the library is emitted as that
/// quantity. One whose units no quantity has, such as the constant of gravitation, is known by those units and
/// emitted as a number.
/// </summary>
internal class Constant
{
    public string Name { get; }
    public QType? Type { get; }
    public DimensionalFormula Units { get; }
    public double Value { get; }
    public string Summary { get; }

    public Constant(string name, QType type, double value, string summary)
        : this(name, PhysicsDefinitions.Dimensions[type], value, summary)
    {
        Type = type;
    }

    public Constant(string name, DimensionalFormula units, double value, string summary)
    {
        Name = name;
        Units = units;
        Value = value;
        Summary = summary;
    }
}

internal class PrefixInfo
{
    public string Name { get; }
    public string Symbol { get; }
    public double Multiplier { get; }

    public PrefixInfo(string name, double multiplier, string symbol = "")
    {
        Name = name;
        Multiplier = multiplier;
        Symbol = symbol;
    }
}

internal static class PhysicsDefinitions
{
    public static readonly PrefixInfo[] Prefixes = new[]
    {
        new PrefixInfo("Quecto", 1e-30, "q"),
        new PrefixInfo("Ronto",  1e-27, "r"),
        new PrefixInfo("Yocto",  1e-24, "y"),
        new PrefixInfo("Zepto",  1e-21, "z"),
        new PrefixInfo("Atto",   1e-18, "a"),
        new PrefixInfo("Femto",  1e-15, "f"),
        new PrefixInfo("Pico",   1e-12, "p"),
        new PrefixInfo("Nano",   1e-9,  "n"),
        new PrefixInfo("Micro",  1e-6,  "μ"),
        new PrefixInfo("Milli",  1e-3,  "m"),
        new PrefixInfo("Centi",  1e-2,  "c"),
        new PrefixInfo("Deci",   1e-1,  "d"),
        new PrefixInfo("",       1.0,   ""),
        new PrefixInfo("Deca",   1e1,   "da"),
        new PrefixInfo("Hecto",  1e2,   "h"),
        new PrefixInfo("Kilo",   1e3,   "k"),
        new PrefixInfo("Mega",   1e6,   "M"),
        new PrefixInfo("Giga",   1e9,   "G"),
        new PrefixInfo("Tera",   1e12,  "T"),
        new PrefixInfo("Peta",   1e15,  "P"),
        new PrefixInfo("Exa",    1e18,  "E"),
        new PrefixInfo("Zetta",  1e21,  "Z"),
        new PrefixInfo("Yotta",  1e24,  "Y"),
        new PrefixInfo("Ronna",  1e27,  "R"),
        new PrefixInfo("Quetta", 1e30,  "Q"),
    };

    // ORDER MATTERS — first type for a given formula = canonical
    public static readonly Dictionary<QType, DimensionalFormula> Dimensions = new Dictionary<QType, DimensionalFormula>
    {
        { QType.Dimensionless, new DimensionalFormula() },
        { QType.Ratio, new DimensionalFormula() },
        { QType.Angle, new DimensionalFormula() },
        { QType.SolidAngle, new DimensionalFormula() },

        { QType.Mass, new DimensionalFormula(mass: 1) },
        { QType.Length, new DimensionalFormula(length: 1) },
        { QType.Wavelength, new DimensionalFormula(length: 1) },
        { QType.Time, new DimensionalFormula(time: 1) },
        { QType.Period, new DimensionalFormula(time: 1) },
        { QType.Current, new DimensionalFormula(current: 1) },
        { QType.MagnetomotiveForce, new DimensionalFormula(current: 1) },
        // The difference comes first: a product or quotient with this formula is a linear quantity, so by its
        // units it resolves to a difference. An absolute temperature comes only from a stated relation, as an
        // energy over an entropy does.
        { QType.TemperatureDifference, new DimensionalFormula(temperature: 1) },
        { QType.Temperature, new DimensionalFormula(temperature: 1) },
        { QType.AmountOfSubstance, new DimensionalFormula(amount: 1) },
        { QType.LuminousIntensity, new DimensionalFormula(luminous: 1) },
        { QType.LuminousFlux, new DimensionalFormula(luminous: 1) },
        { QType.Illuminance, new DimensionalFormula(length: -2, luminous: 1) },
        { QType.Luminance, new DimensionalFormula(length: -2, luminous: 1) },
        { QType.LuminousEfficacy, new DimensionalFormula(mass: -1, length: -2, time: 3, luminous: 1) },

        { QType.Area, new DimensionalFormula(length: 2) },
        { QType.Volume, new DimensionalFormula(length: 3) },
        { QType.SectionModulus, new DimensionalFormula(length: 3) },
        { QType.SecondMomentOfArea, new DimensionalFormula(length: 4) },
        { QType.Wavenumber, new DimensionalFormula(length: -1) },
        { QType.AngularWavenumber, new DimensionalFormula(length: -1) },
        { QType.Curvature, new DimensionalFormula(length: -1) },

        { QType.Velocity, new DimensionalFormula(length: 1, time: -1) },
        { QType.Acceleration, new DimensionalFormula(length: 1, time: -2) },

        { QType.Force, new DimensionalFormula(mass: 1, length: 1, time: -2) },
        { QType.Momentum, new DimensionalFormula(mass: 1, length: 1, time: -1) },
        { QType.Density, new DimensionalFormula(mass: 1, length: -3) },
        { QType.MolarMass, new DimensionalFormula(mass: 1, amount: -1) },
        { QType.MolarConcentration, new DimensionalFormula(length: -3, amount: 1) },
        { QType.MolarVolume, new DimensionalFormula(length: 3, amount: -1) },
        { QType.LinearMassDensity, new DimensionalFormula(mass: 1, length: -1) },
        { QType.AreaDensity, new DimensionalFormula(mass: 1, length: -2) },
        { QType.MassFlowRate, new DimensionalFormula(mass: 1, time: -1) },
        { QType.PowerPerArea, new DimensionalFormula(mass: 1, time: -3) },
        { QType.Radiance, new DimensionalFormula(mass: 1, time: -3) },
        { QType.ForcePerLength, new DimensionalFormula(mass: 1, time: -2) },
        { QType.DynamicViscosity, new DimensionalFormula(mass: 1, length: -1, time: -1) },
        { QType.KinematicViscosity, new DimensionalFormula(length: 2, time: -1) },
        { QType.MomentOfInertia, new DimensionalFormula(mass: 1, length: 2) },
        { QType.AngularMomentum, new DimensionalFormula(mass: 1, length: 2, time: -1) },
        { QType.PhysicalAction, new DimensionalFormula(mass: 1, length: 2, time: -1) },
        { QType.VolumeFlowRate, new DimensionalFormula(length: 3, time: -1) },
        { QType.SpecificEnergy, new DimensionalFormula(length: 2, time: -2) },
        { QType.DoseEquivalent, new DimensionalFormula(length: 2, time: -2) },
        { QType.AbsorbedDose, new DimensionalFormula(length: 2, time: -2) },
        { QType.SpecificPower, new DimensionalFormula(length: 2, time: -3) },
        { QType.AbsorbedDoseRate, new DimensionalFormula(length: 2, time: -3) },
        { QType.DoseEquivalentRate, new DimensionalFormula(length: 2, time: -3) },

        { QType.Energy,new DimensionalFormula(mass: 1, length: 2, time: -2) },
        { QType.Work, new DimensionalFormula(mass: 1, length: 2, time: -2) },
        { QType.Heat, new DimensionalFormula(mass: 1, length: 2, time: -2) },
        { QType.Torque, new DimensionalFormula(mass: 1, length: 2, time: -2) },
        { QType.TorsionalStiffness, new DimensionalFormula(mass: 1, length: 2, time: -2) },

        { QType.Power, new DimensionalFormula(mass: 1, length: 2, time: -3) },
        { QType.RadiantIntensity, new DimensionalFormula(mass: 1, length: 2, time: -3) },

        { QType.Pressure, new DimensionalFormula(mass: 1, length: -1, time: -2) },
        { QType.Stress, new DimensionalFormula(mass: 1, length: -1, time: -2) },
        { QType.YoungModulus, new DimensionalFormula(mass: 1, length: -1, time: -2) },
        { QType.EnergyDensity, new DimensionalFormula(mass: 1, length: -1, time: -2) },
        { QType.ShearModulus, new DimensionalFormula(mass: 1, length: -1, time: -2) },
        { QType.BulkModulus, new DimensionalFormula(mass: 1, length: -1, time: -2) },

        { QType.Frequency, new DimensionalFormula(time: -1) },
        { QType.DecayConstant, new DimensionalFormula(time: -1) },
        { QType.RadioactiveActivity, new DimensionalFormula(time: -1) },
        { QType.AngularVelocity, new DimensionalFormula(time: -1) },
        { QType.AngularAcceleration, new DimensionalFormula(time: -2) },
        { QType.FrequencyDrift, new DimensionalFormula(time: -2) },

        { QType.HeatCapacity, new DimensionalFormula(mass: 1, length: 2, time: -2, temperature: -1) },
        { QType.Entropy, new DimensionalFormula(mass: 1, length: 2, time: -2, temperature: -1) },
        { QType.MolarHeatCapacity, new DimensionalFormula(mass: 1, length: 2, time: -2, temperature: -1, amount: -1) },
        { QType.MolarEntropy, new DimensionalFormula(mass: 1, length: 2, time: -2, temperature: -1, amount: -1) },
        { QType.MolarEnergy, new DimensionalFormula(mass: 1, length: 2, time: -2, amount: -1) },
        { QType.SpecificHeatCapacity, new DimensionalFormula(length: 2, time: -2, temperature: -1) },
        { QType.ThermalExpansionCoefficient, new DimensionalFormula(temperature: -1) },
        { QType.ThermalConductivity, new DimensionalFormula(mass: 1, length: 1, time: -3, temperature: -1) },
        { QType.ThermalConductance, new DimensionalFormula(mass: 1, length: 2, time: -3, temperature: -1) },
        { QType.ThermalResistance, new DimensionalFormula(mass: -1, length: -2, time: 3, temperature: 1) },
        { QType.HeatTransferCoefficient, new DimensionalFormula(mass: 1, time: -3, temperature: -1) },

        { QType.Voltage,new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1) },
        { QType.Resistance, new DimensionalFormula(mass: 1, length: 2, time: -3, current: -2) },
        { QType.Reactance, new DimensionalFormula(mass: 1, length: 2, time: -3, current: -2) },
        { QType.Charge, new DimensionalFormula(current: 1, time: 1) },
        { QType.MolarCharge, new DimensionalFormula(time: 1, current: 1, amount: -1) },
        { QType.Capacitance, new DimensionalFormula(mass: -1, length: -2, time: 4, current: 2) },
        { QType.Inductance, new DimensionalFormula(mass: 1, length: 2, time: -2, current: -2) },
        { QType.MagneticReluctance, new DimensionalFormula(mass: -1, length: -2, time: 2, current: 2) },
        { QType.Conductance, new DimensionalFormula(mass: -1, length: -2, time: 3, current: 2) },
        { QType.Susceptance, new DimensionalFormula(mass: -1, length: -2, time: 3, current: 2) },
        { QType.ElectricField, new DimensionalFormula(mass: 1, length: 1, time: -3, current: -1) },
        { QType.MagneticField, new DimensionalFormula(mass: 1, time: -2, current: -1) },
        { QType.MagneticFlux, new DimensionalFormula(mass: 1, length: 2, time: -2, current: -1) },
        { QType.Resistivity, new DimensionalFormula(mass: 1, length: 3, time: -3, current: -2) },
        { QType.Conductivity, new DimensionalFormula(mass: -1, length: -3, time: 3, current: 2) },
        { QType.CurrentDensity, new DimensionalFormula(length: -2, current: 1) },
        { QType.ElectricDisplacement, new DimensionalFormula(length: -2, time: 1, current: 1) },
        { QType.LinearChargeDensity, new DimensionalFormula(length: -1, time: 1, current: 1) },
        { QType.ChargeDensity, new DimensionalFormula(length: -3, time: 1, current: 1) },
        { QType.ElectricFlux, new DimensionalFormula(mass: 1, length: 3, time: -3, current: -1) },
        { QType.ElectricDipoleMoment, new DimensionalFormula(length: 1, time: 1, current: 1) },
        { QType.MagneticDipoleMoment, new DimensionalFormula(length: 2, current: 1) },
        { QType.MagneticFieldStrength, new DimensionalFormula(length: -1, current: 1) },
        { QType.Permittivity, new DimensionalFormula(mass: -1, length: -3, time: 4, current: 2) },
        { QType.Permeability, new DimensionalFormula(mass: 1, length: 1, time: -2, current: -2) },
        { QType.VoltageChangeRate, new DimensionalFormula(mass: 1, length: 2, time: -4, current: -1) },
        { QType.CurrentChangeRate, new DimensionalFormula(current: 1, time: -1) },
        { QType.Jerk, new DimensionalFormula(length: 1, time: -3) },
        { QType.TemperatureGradient, new DimensionalFormula(temperature: 1, length: -1) },
        { QType.TemperatureChangeRate, new DimensionalFormula(temperature: 1, time: -1) },
        { QType.SpecificVolume, new DimensionalFormula(length: 3, mass: -1) },
        { QType.SpecificWeight, new DimensionalFormula(mass: 1, length: -2, time: -2) },
        { QType.VolumetricHeatCapacity, new DimensionalFormula(mass: 1, length: -1, time: -2, temperature: -1) },
        { QType.RadiantExposure, new DimensionalFormula(mass: 1, time: -2) },
        { QType.ThermalDiffusivity, new DimensionalFormula(length: 2, time: -1) },
        { QType.DampingCoefficient, new DimensionalFormula(mass: 1, time: -1) },
        { QType.PowerDensity, new DimensionalFormula(mass: 1, length: -1, time: -3) },
    };

    // ── Where the operators between quantities come from ───────────────
    // An operator between two quantities exists only because a formula below states it. Units cannot say
    // which quantity a product is when several share its units, such as a torque and an energy, and matching
    // units are no formula. The rules are not written one by one: they follow from the domains, bridges and
    // relations declared here, each in every direction, and a formula whose units do not match fails the build.

    /// <summary>
    /// The same four roles appear wherever energy flows: an effort that drives a flow, the momentum the effort
    /// builds up over time and the displacement the flow builds up over time.
    /// </summary>
    public static readonly Domain Translation = new Domain(QType.Force, QType.Velocity)
    {
        Momentum = QType.Momentum, Displacement = QType.Length, Energy = QType.Work,
        Inertia = QType.Mass, FlowRate = QType.Acceleration,
    };

    public static readonly Domain Rotation = new Domain(QType.Torque, QType.AngularVelocity)
    {
        Momentum = QType.AngularMomentum, Displacement = QType.Angle, Energy = QType.Work,
        Inertia = QType.MomentOfInertia, FlowRate = QType.AngularAcceleration,
    };

    public static readonly Domain Electricity = new Domain(QType.Voltage, QType.Current)
    {
        Momentum = QType.MagneticFlux, Displacement = QType.Charge,
        Resistance = QType.Resistance, Conductance = QType.Conductance,
        Capacitance = QType.Capacitance, Inertia = QType.Inductance,
        Reactance = QType.Reactance, Susceptance = QType.Susceptance,
    };

    public static readonly Domain Hydraulics = new Domain(QType.Pressure, QType.VolumeFlowRate)
    {
        Displacement = QType.Volume,
    };

    public static readonly Domain[] Domains = { Translation, Rotation, Electricity, Hydraulics };

    /// <summary>
    /// A bridge carries power from one domain to another through a modulus: an arm between translation and
    /// rotation, a piston area between hydraulics and translation.
    /// </summary>
    public static readonly Bridge[] Bridges =
    {
        new Bridge(Translation, Rotation, QType.Length),
        new Bridge(Hydraulics, Translation, QType.Area),
    };

    /// <summary>Relations that belong to no domain. Result = Left × Right.</summary>
    public static readonly Relation[] Relations =
    {
        new Relation(QType.Energy, QType.Power, QType.Time),
        new Relation(QType.Stress, QType.YoungModulus, QType.Ratio),
        // The shear stress of a shear strain, τ = G·γ, and the pressure of a change of volume, Δp = K·ΔV/V, which is
        // a stress in every direction. A stress over a ratio is decided as the Young modulus.
        new Relation(QType.Stress, QType.ShearModulus, QType.Ratio),
        new Relation(QType.Stress, QType.BulkModulus, QType.Ratio),
        new Relation(QType.Heat, QType.HeatCapacity, QType.TemperatureDifference),
        new Relation(QType.Ratio, QType.ThermalExpansionCoefficient, QType.TemperatureDifference),
        new Relation(QType.LuminousFlux, QType.Illuminance, QType.Area),
        // What a surface of that area sends towards the eye: I = L·A.
        new Relation(QType.LuminousIntensity, QType.Luminance, QType.Area),
        // The light a source sends into a cone, Φ = I·Ω, and what a surface receives from a source that fills
        // a cone of its sky, E = L·Ω.
        new Relation(QType.LuminousFlux, QType.LuminousIntensity, QType.SolidAngle),
        new Relation(QType.Illuminance, QType.Luminance, QType.SolidAngle),
        // The same for radiant power: P = I·Ω, I = L·A and E = L·Ω.
        new Relation(QType.Power, QType.RadiantIntensity, QType.SolidAngle),
        new Relation(QType.RadiantIntensity, QType.Radiance, QType.Area),
        new Relation(QType.PowerPerArea, QType.Radiance, QType.SolidAngle),
        // What the eye makes of radiant power: Φ = K·P, and the same for the intensity, for what falls on a
        // surface and for what a surface sends out.
        new Relation(QType.LuminousFlux, QType.LuminousEfficacy, QType.Power),
        new Relation(QType.LuminousIntensity, QType.LuminousEfficacy, QType.RadiantIntensity),
        new Relation(QType.Illuminance, QType.LuminousEfficacy, QType.PowerPerArea),
        new Relation(QType.Luminance, QType.LuminousEfficacy, QType.Radiance),
        // The dose that builds up at a rate, D = Ḋ·t, and the same for the dose equivalent.
        new Relation(QType.AbsorbedDose, QType.AbsorbedDoseRate, QType.Time),
        new Relation(QType.DoseEquivalent, QType.DoseEquivalentRate, QType.Time),
        // A frequency counts whole cycles, so it multiplies what one cycle amounts to: its length, its energy,
        // the charge of one pulse, the volume a pump moves in one revolution. The length of one cycle is the
        // wavelength, a quantity of its own: v = λ·f holds for it and not for a radius, which goes with the angular
        // velocity in v = ω·r. With the period of the wave it is λ = v·T.
        new Relation(QType.Velocity, QType.Wavelength, QType.Frequency),
        new Relation(QType.Wavelength, QType.Velocity, QType.Period),
        // The same wave counted along its length: f = ν̃·v in cycles, ω = k·v and the phase φ = k·x in radians.
        new Relation(QType.Frequency, QType.Wavenumber, QType.Velocity),
        new Relation(QType.AngularVelocity, QType.AngularWavenumber, QType.Velocity),
        new Relation(QType.Angle, QType.AngularWavenumber, QType.Length),
        // The angle a curve turns through along a length of it: θ = κ·s. An angle over a length is as much the
        // angular wavenumber, which is radians per meter too, so it is no operator: Curvature.OfArc is its name.
        new Relation(QType.Angle, QType.Curvature, QType.Length),
        // De Broglie: the momentum of a quantum is p = h·ν̃ counted in cycles and p = ħ·k in radians, as its
        // energy is h·f and ħ·ω.
        new Relation(QType.Momentum, QType.PhysicalAction, QType.Wavenumber),
        new Relation(QType.Momentum, QType.AngularMomentum, QType.AngularWavenumber),
        // And with the wavelength: h = p·λ. The angular momentum p·r of a body on a circle takes a length, by the
        // bridge from translation to rotation, and the two are 2π apart.
        new Relation(QType.PhysicalAction, QType.Momentum, QType.Wavelength),
        new Relation(QType.Power, QType.Energy, QType.Frequency),
        new Relation(QType.Current, QType.Charge, QType.Frequency),
        new Relation(QType.VolumeFlowRate, QType.Volume, QType.Frequency),
        // Planck: E = h·f, with h an action. The angular momentum ħ = h/2π goes with the angular velocity.
        new Relation(QType.Energy, QType.PhysicalAction, QType.Frequency),
        // A frequency that changes steadily: f = (df/dt)·t.
        new Relation(QType.Frequency, QType.FrequencyDrift, QType.Time),

        // Mechanics and fluids
        new Relation(QType.Area, QType.Length, QType.Length),
        // An elongation is a length times a strain: ΔL = L·ε. The scaling by a ratio gives the same product; what
        // the relation adds is its quotient, a length over a length, which is decided as a ratio.
        new Relation(QType.Length, QType.Length, QType.Ratio),
        new Relation(QType.Mass, QType.Density, QType.Volume),
        // m = M·n
        new Relation(QType.Mass, QType.MolarMass, QType.AmountOfSubstance),
        // n = c·V
        new Relation(QType.AmountOfSubstance, QType.MolarConcentration, QType.Volume),
        // The volume a mole takes: V = n·Vₘ, and Vₘ = M/ρ.
        new Relation(QType.Volume, QType.MolarVolume, QType.AmountOfSubstance),
        new Relation(QType.MolarMass, QType.MolarVolume, QType.Density),
        // The charge of a mole of charges: Q = n·Qₘ, with the Faraday constant for elementary charges.
        new Relation(QType.Charge, QType.MolarCharge, QType.AmountOfSubstance),
        // The mass of a wire or a beam of that length, and what one meter of a cross-section weighs.
        new Relation(QType.Mass, QType.LinearMassDensity, QType.Length),
        new Relation(QType.LinearMassDensity, QType.Density, QType.Area),
        // The mass of a sheet, m = σ·A, what a thickness of a material weighs on each square meter, σ = ρ·d,
        // and the pressure it puts on what carries it: p = σ·g.
        new Relation(QType.Mass, QType.AreaDensity, QType.Area),
        new Relation(QType.AreaDensity, QType.Density, QType.Length),
        new Relation(QType.Pressure, QType.AreaDensity, QType.Acceleration),
        // The mass a stream carries: m = ṁ·t, ṁ = ρ·Q, and the power it carries, P = ṁ·e.
        new Relation(QType.Mass, QType.MassFlowRate, QType.Time),
        new Relation(QType.MassFlowRate, QType.Density, QType.VolumeFlowRate),
        new Relation(QType.Power, QType.MassFlowRate, QType.SpecificEnergy),
        // η = ν·ρ
        new Relation(QType.DynamicViscosity, QType.KinematicViscosity, QType.Density),
        new Relation(QType.Force, QType.Stress, QType.Area),
        // A beam in bending: its section modulus is W = I/y, and it carries the moment M = σ·W.
        new Relation(QType.SecondMomentOfArea, QType.SectionModulus, QType.Length),
        new Relation(QType.Torque, QType.Stress, QType.SectionModulus),
        new Relation(QType.Force, QType.ForcePerLength, QType.Length),
        // The work that grows a surface: W = γ·ΔA.
        new Relation(QType.Energy, QType.ForcePerLength, QType.Area),
        // The torque that twists a shaft or a torsion spring through an angle: τ = κ·θ.
        new Relation(QType.Torque, QType.TorsionalStiffness, QType.Angle),
        new Relation(QType.Energy, QType.SpecificEnergy, QType.Mass),
        new Relation(QType.Energy, QType.EnergyDensity, QType.Volume),
        new Relation(QType.SpecificEnergy, QType.Velocity, QType.Velocity),
        // g·h
        new Relation(QType.SpecificEnergy, QType.Acceleration, QType.Length),
        // The power in each kilogram: P = p·m, e = p·t, and what an acceleration takes at a velocity, p = a·v.
        // A dose rate has its units and is relabelled from it, as a dose is from a specific energy.
        new Relation(QType.Power, QType.SpecificPower, QType.Mass),
        new Relation(QType.SpecificEnergy, QType.SpecificPower, QType.Time),
        new Relation(QType.SpecificPower, QType.Acceleration, QType.Velocity),
        // Hydrostatic pressure ρ·g·h. With v² for the specific energy it is ρ·v², twice the dynamic pressure,
        // which is Pressure.Dynamic.
        new Relation(QType.Pressure, QType.Density, QType.SpecificEnergy),
        new Relation(QType.Work, QType.Power, QType.Time),
        new Relation(QType.Heat, QType.Power, QType.Time),
        new Relation(QType.Power, QType.PowerPerArea, QType.Area),
        // The force that takes up an energy over a distance: F = E/s.
        new Relation(QType.Energy, QType.Force, QType.Length),

        // Heat
        new Relation(QType.HeatCapacity, QType.SpecificHeatCapacity, QType.Mass),
        new Relation(QType.SpecificEnergy, QType.SpecificHeatCapacity, QType.TemperatureDifference),
        // The heat that crosses a wall each second: P = G·ΔT.
        new Relation(QType.Power, QType.ThermalConductance, QType.TemperatureDifference),
        // What a square meter of a wall passes each second, q = U·ΔT, and the conductance of all of it, G = U·A.
        new Relation(QType.PowerPerArea, QType.HeatTransferCoefficient, QType.TemperatureDifference),
        new Relation(QType.ThermalConductance, QType.HeatTransferCoefficient, QType.Area),
        // The temperature difference a heat flow builds up across a resistance: ΔT = R·P.
        new Relation(QType.TemperatureDifference, QType.ThermalResistance, QType.Power),
        // T·S. In kelvins an absolute temperature is a factor like any other; Clausius and the molar energy R·T
        // below are the other relations that take one.
        new Relation(QType.Energy, QType.Entropy, QType.Temperature),
        // Clausius: ΔS = Q/T.
        new Relation(QType.Heat, QType.Entropy, QType.Temperature),
        // The entropy of an amount of substance, S = n·Sₘ. With the gas constant it is n·R, which times the
        // absolute temperature is the p·V of an ideal gas.
        new Relation(QType.Entropy, QType.MolarEntropy, QType.AmountOfSubstance),
        // And its heat capacity, C = n·c, where the molar one is the specific one times the molar mass.
        new Relation(QType.HeatCapacity, QType.MolarHeatCapacity, QType.AmountOfSubstance),
        new Relation(QType.MolarHeatCapacity, QType.SpecificHeatCapacity, QType.MolarMass),
        // The energy of an amount of substance, E = n·Eₘ. R·T is the molar energy of an absolute temperature.
        new Relation(QType.Energy, QType.MolarEnergy, QType.AmountOfSubstance),
        new Relation(QType.MolarEnergy, QType.MolarEntropy, QType.Temperature),
        // And the molar energy a change of temperature takes: ΔEₘ = c·ΔT.
        new Relation(QType.MolarEnergy, QType.MolarHeatCapacity, QType.TemperatureDifference),
        new Relation(QType.MolarEnergy, QType.SpecificEnergy, QType.MolarMass),
        // Latent heat: Q = m·L.
        new Relation(QType.Heat, QType.SpecificEnergy, QType.Mass),

        // Electricity and magnetism
        // The work that moves a charge: U = W/q.
        new Relation(QType.Work, QType.Voltage, QType.Charge),
        new Relation(QType.Current, QType.CurrentDensity, QType.Area),
        new Relation(QType.CurrentDensity, QType.Conductivity, QType.ElectricField),
        new Relation(QType.ElectricField, QType.Resistivity, QType.CurrentDensity),
        new Relation(QType.Voltage, QType.ElectricField, QType.Length),
        new Relation(QType.Force, QType.Charge, QType.ElectricField),
        // E = v·B
        new Relation(QType.ElectricField, QType.MagneticField, QType.Velocity),
        new Relation(QType.ElectricFlux, QType.ElectricField, QType.Area),
        // Gauss's law
        new Relation(QType.Charge, QType.Permittivity, QType.ElectricFlux),
        // D = ε·E, and the charge it leaves on a surface: Q = D·A.
        new Relation(QType.ElectricDisplacement, QType.Permittivity, QType.ElectricField),
        new Relation(QType.Charge, QType.ElectricDisplacement, QType.Area),
        // The charge in a volume and along a line, Q = ρ·V and Q = λ·l, and what it is as it moves: J = ρ·v, I = λ·v.
        new Relation(QType.Charge, QType.ChargeDensity, QType.Volume),
        new Relation(QType.CurrentDensity, QType.ChargeDensity, QType.Velocity),
        new Relation(QType.Charge, QType.LinearChargeDensity, QType.Length),
        new Relation(QType.Current, QType.LinearChargeDensity, QType.Velocity),
        // Hopkinson's law of a magnetic circuit: F = R·Φ.
        new Relation(QType.MagnetomotiveForce, QType.MagneticReluctance, QType.MagneticFlux),
        new Relation(QType.ElectricDipoleMoment, QType.Charge, QType.Length),
        new Relation(QType.Energy, QType.ElectricDipoleMoment, QType.ElectricField),
        new Relation(QType.MagneticDipoleMoment, QType.Current, QType.Area),
        new Relation(QType.Energy, QType.MagneticDipoleMoment, QType.MagneticField),
        new Relation(QType.MagneticFlux, QType.MagneticField, QType.Area),
        new Relation(QType.MagneticField, QType.Permeability, QType.MagneticFieldStrength),
        // Poynting: the power a wave carries through each square meter is S = E·H.
        new Relation(QType.PowerPerArea, QType.ElectricField, QType.MagneticFieldStrength),
        // The force on each meter of a wire across a field: F/l = B·I.
        new Relation(QType.ForcePerLength, QType.MagneticField, QType.Current),
        // Ampère's law: H·l = I.
        new Relation(QType.Current, QType.MagneticFieldStrength, QType.Length),
        // τ = R·C
        new Relation(QType.Time, QType.Resistance, QType.Capacitance),
        // τ = L/R
        new Relation(QType.Inductance, QType.Resistance, QType.Time),
        // U = (dU/dt) * t
        new Relation(QType.Voltage, QType.VoltageChangeRate, QType.Time),
        // I = C * dU/dt
        new Relation(QType.Current, QType.Capacitance, QType.VoltageChangeRate),
        // I = (dI/dt) * t
        new Relation(QType.Current, QType.CurrentChangeRate, QType.Time),
        // U = L * dI/dt
        new Relation(QType.Voltage, QType.Inductance, QType.CurrentChangeRate),
        // a = j * t
        new Relation(QType.Acceleration, QType.Jerk, QType.Time),
        // dT = (dT/dx) * x
        new Relation(QType.TemperatureDifference, QType.TemperatureGradient, QType.Length),
        // q = k * dT/dx, Fourier's law
        new Relation(QType.PowerPerArea, QType.ThermalConductivity, QType.TemperatureGradient),
        // dT = (dT/dt) * t
        new Relation(QType.TemperatureDifference, QType.TemperatureChangeRate, QType.Time),
        // P = C * dT/dt
        new Relation(QType.Power, QType.HeatCapacity, QType.TemperatureChangeRate),
        // V = v * m
        new Relation(QType.Volume, QType.SpecificVolume, QType.Mass),
        // gamma = rho * g
        new Relation(QType.SpecificWeight, QType.Density, QType.Acceleration),
        // the weight of a volume
        new Relation(QType.Force, QType.SpecificWeight, QType.Volume),
        // p = gamma * h, the pressure under a column
        new Relation(QType.Pressure, QType.SpecificWeight, QType.Length),
        // s = rho * c
        new Relation(QType.VolumetricHeatCapacity, QType.Density, QType.SpecificHeatCapacity),
        // C = s * V
        new Relation(QType.HeatCapacity, QType.VolumetricHeatCapacity, QType.Volume),
        // H = E * t, an irradiance over a time
        new Relation(QType.RadiantExposure, QType.PowerPerArea, QType.Time),
        // Q = H * A
        new Relation(QType.Energy, QType.RadiantExposure, QType.Area),
        // k = alpha * (rho * c)
        new Relation(QType.ThermalConductivity, QType.ThermalDiffusivity, QType.VolumetricHeatCapacity),
        // F = c * v, the force of a viscous damper
        new Relation(QType.Force, QType.DampingCoefficient, QType.Velocity),
        // P = q * V, the heat a volume gives off
        new Relation(QType.Power, QType.PowerDensity, QType.Volume),
    };

    /// <summary>
    /// Expressions that mean two different things, decided here once. A relation that would give the other
    /// meaning leaves such an expression alone: a force times a length is work, so the torque of a force on
    /// an arm is written as (force * arm).AsTorque(). A decision is between quantities that hold the same number.
    /// Where the two meanings are the two sides of a conversion, as a current over a charge is the frequency of
    /// pulses and the angular velocity of a charge that swings, nothing is decided and the expression is no operator:
    /// each meaning is a named formula, Frequency.OfPulses and AngularVelocity.FromPeakCurrent.
    /// </summary>
    public static readonly Dictionary<(QType, Op, QType), QType> Decided = new Dictionary<(QType, Op, QType), QType>
    {
        { (QType.Force, Op.Multiply, QType.Length), QType.Work },
        { (QType.Length, Op.Multiply, QType.Force), QType.Work },
        { (QType.Energy, Op.Divide, QType.Volume), QType.EnergyDensity },
        { (QType.Length, Op.Divide, QType.Length), QType.Ratio },
        { (QType.Force, Op.Divide, QType.Area), QType.Pressure },
        { (QType.Power, Op.Multiply, QType.Time), QType.Energy },
        { (QType.Time, Op.Multiply, QType.Power), QType.Energy },
        { (QType.Entropy, Op.Multiply, QType.Temperature), QType.Energy },
        { (QType.Temperature, Op.Multiply, QType.Entropy), QType.Energy },
        { (QType.SpecificEnergy, Op.Multiply, QType.Mass), QType.Energy },
        { (QType.Stress, Op.Divide, QType.Ratio), QType.YoungModulus },
        { (QType.Mass, Op.Multiply, QType.SpecificEnergy), QType.Energy },
        { (QType.Voltage, Op.Multiply, QType.Charge), QType.Energy },
        { (QType.Charge, Op.Multiply, QType.Voltage), QType.Energy },
        // A voltage over a current is a resistance; where it is the reactance of a coil or a capacitor it is
        // relabelled, as the current over the voltage is as a susceptance.
        { (QType.Voltage, Op.Divide, QType.Current), QType.Resistance },
        { (QType.Current, Op.Divide, QType.Voltage), QType.Conductance },
        // An energy over an area is a surface energy, in newtons per meter; where it is a radiant exposure it is relabelled.
        { (QType.Energy, Op.Divide, QType.Area), QType.ForcePerLength },
    };

    /// <summary>
    /// What a number over a quantity is. One over a frequency is its period and one over a period its frequency;
    /// one over a time that is not said to be a period is no operator, because one over a time constant is an
    /// angular velocity. A wavenumber and a wavelength are the same pair. A reactance and a susceptance are not
    /// stated: with the sign that tells a coil from a capacitor, one over the one is minus the other.
    /// </summary>
    public static readonly (QType Of, QType Is)[] Reciprocals =
    {
        (QType.Frequency, QType.Period),
        (QType.Period, QType.Frequency),
        (QType.Wavenumber, QType.Wavelength),
        (QType.Wavelength, QType.Wavenumber),
        (QType.Curvature, QType.Length),
        (QType.Resistance, QType.Conductance),
        (QType.Conductance, QType.Resistance),
        (QType.Resistivity, QType.Conductivity),
        (QType.Conductivity, QType.Resistivity),
        (QType.ThermalConductance, QType.ThermalResistance),
        (QType.ThermalResistance, QType.ThermalConductance),
        (QType.Density, QType.SpecificVolume),
        (QType.SpecificVolume, QType.Density),
    };

    /// <summary>
    /// The physical constants, emitted as PhysicalConstants. The values are those of CODATA 2022 as NIST publishes
    /// them: the speed of light, the Planck constant, the elementary charge, the Boltzmann constant, the Avogadro
    /// constant and the luminous efficacy are among the constants that define the SI and are exact, as is what
    /// follows from them; the standard values are exact by agreement; the others are measured and change with a
    /// later adjustment. Each summary says which it is.
    /// </summary>
    private static readonly Constant GasConstant = new Constant("MolarGasConstant", QType.MolarEntropy,
        6.02214076e23 * 1.380649e-23,
        "The molar gas constant, R = 8.314 462 618… J/(mol·K): the Avogadro constant times the Boltzmann constant. Exact.");

    private static readonly Constant VacuumPermittivity = new Constant("VacuumPermittivity", QType.Permittivity,
        8.8541878188e-12,
        "The electric permittivity of vacuum, ε₀ = 8.854 187 8188 × 10⁻¹² F/m. Measured: CODATA 2022.");

    // Constants whose units no quantity has. Each is a number in SI units, and a named formula holds through it.
    private static readonly Constant GravitationalConstant = new Constant("GravitationalConstant",
        new DimensionalFormula(mass: -1, length: 3, time: -2), 6.67430e-11,
        "The Newtonian constant of gravitation, G = 6.674 30 × 10⁻¹¹ m³/(kg·s²). Measured: CODATA 2022.");

    private static readonly Constant StefanBoltzmannConstant = new Constant("StefanBoltzmannConstant",
        new DimensionalFormula(mass: 1, time: -3, temperature: -4),
        // 2π⁵k⁴/(15h³c²) worked out with sixty digits and rounded once. Computed in doubles it comes out three units
        // in the last place higher, which is not what "exact" below promises.
        5.6703744191844294e-8,
        "The Stefan-Boltzmann constant, σ = 2π⁵k⁴/(15h³c²) = 5.670 374 419… × 10⁻⁸ W/(m²·K⁴). Exact.");

    private static readonly Constant AvogadroConstant = new Constant("AvogadroConstant",
        new DimensionalFormula(amount: -1), 6.02214076e23,
        "The Avogadro constant, 6.022 140 76 × 10²³ per mole. Exact.");

    private static readonly Constant WienConstant = new Constant("WienConstant",
        new DimensionalFormula(length: 1, temperature: 1),
        6.62607015e-34 * 299792458.0 / (1.380649e-23 * 4.965114231744276),
        "The constant of Wien's displacement law, b = λ·T at the peak = 2.897 771 955… × 10⁻³ m·K. Exact.");

    public static readonly Constant[] Constants =
    {
        new Constant("SpeedOfLight", QType.Velocity, 299792458.0,
            "The speed of light in vacuum, c = 299 792 458 m/s. Exact."),
        new Constant("PlanckConstant", QType.PhysicalAction, 6.62607015e-34,
            "The Planck constant, h = 6.626 070 15 × 10⁻³⁴ J·s. Exact. It goes with a frequency: E = h·f."),
        new Constant("ReducedPlanckConstant", QType.AngularMomentum, 6.62607015e-34 / (2.0 * Math.PI),
            "The reduced Planck constant, ħ = h/2π = 1.054 571 817… × 10⁻³⁴ J·s. Exact. " +
            "It goes with an angular velocity: E = ħ·ω."),
        new Constant("ElementaryCharge", QType.Charge, 1.602176634e-19,
            "The elementary charge, e = 1.602 176 634 × 10⁻¹⁹ C. Exact."),
        new Constant("BoltzmannConstant", QType.Entropy, 1.380649e-23,
            "The Boltzmann constant, k = 1.380 649 × 10⁻²³ J/K. Exact."),
        new Constant("LuminousEfficacyAt540Terahertz", QType.LuminousEfficacy, 683.0,
            "The luminous efficacy of monochromatic radiation of the frequency 540 THz, K_cd = 683 lm/W. " +
            "Exact: it defines the candela."),
        GasConstant,
        new Constant("FaradayConstant", QType.MolarCharge, 6.02214076e23 * 1.602176634e-19,
            "The Faraday constant, F = 96 485.332 12… C/mol: the Avogadro constant times the elementary charge. Exact."),
        AvogadroConstant,
        new Constant("ElectronMass", QType.Mass, 9.1093837139e-31,
            "The mass of the electron, 9.109 383 7139 × 10⁻³¹ kg. Measured: CODATA 2022."),
        new Constant("ProtonMass", QType.Mass, 1.67262192595e-27,
            "The mass of the proton, 1.672 621 925 95 × 10⁻²⁷ kg. Measured: CODATA 2022."),
        new Constant("NeutronMass", QType.Mass, 1.67492750056e-27,
            "The mass of the neutron, 1.674 927 500 56 × 10⁻²⁷ kg. Measured: CODATA 2022."),
        new Constant("BohrRadius", QType.Length, 5.29177210544e-11,
            "The Bohr radius, a₀ = 5.291 772 105 44 × 10⁻¹¹ m. Measured: CODATA 2022."),
        new Constant("RydbergConstant", QType.Wavenumber, 10973731.568157,
            "The Rydberg constant, R∞ = 10 973 731.568 157 cycles per meter. Measured: CODATA 2022."),
        new Constant("MagneticFluxQuantum", QType.MagneticFlux, 6.62607015e-34 / (2.0 * 1.602176634e-19),
            "The magnetic flux quantum, Φ₀ = h/2e = 2.067 833 848… × 10⁻¹⁵ Wb. Exact."),
        new Constant("VacuumImpedance", QType.Resistance, 1.25663706127e-6 * 299792458.0,
            "The characteristic impedance of vacuum, Z₀ = μ₀·c = 376.730 313 412 Ω. Measured: CODATA 2022."),
        new Constant("AtomicMassConstant", QType.Mass, 1.66053906892e-27,
            "The atomic mass constant, a twelfth of the mass of a carbon-12 atom: 1.660 539 068 92 × 10⁻²⁷ kg. " +
            "Measured: CODATA 2022."),
        GravitationalConstant,
        StefanBoltzmannConstant,
        WienConstant,
        new Constant("StandardGravity", QType.Acceleration, 9.80665,
            "The standard acceleration of gravity, 9.806 65 m/s². Exact by agreement."),
        new Constant("StandardAtmosphere", QType.Pressure, 101325.0,
            "The standard atmosphere, 101 325 Pa. Exact by agreement."),
        VacuumPermittivity,
        new Constant("VacuumPermeability", QType.Permeability, 1.25663706127e-6,
            "The magnetic permeability of vacuum, μ₀ = 1.256 637 061 27 × 10⁻⁶ H/m. Measured: CODATA 2022."),
    };

    /// <summary>
    /// Formulas an operator cannot carry: a product has no place for a numerical factor, and its operands
    /// have no names to say which length or which area is meant. Each is a named method on its result,
    /// with the terms as its parameters.
    /// </summary>
    public static readonly Formula[] Formulas =
    {
        // The energy in each cubic meter of a magnetic field: w = ½·B·H.
        new Formula(QType.EnergyDensity, "OfMagneticField", 0.5,
            ("magneticField", QType.MagneticField, 1), ("magneticFieldStrength", QType.MagneticFieldStrength, 1)),
        // And of an electric field: w = ½·ε·E².
        new Formula(QType.EnergyDensity, "OfElectricField", 0.5,
            ("permittivity", QType.Permittivity, 1), ("electricField", QType.ElectricField, 2)),
        // Kinetic energy: Ek = ½·m·v².
        new Formula(QType.Energy, "Kinetic", 0.5, ("mass", QType.Mass, 1), ("velocity", QType.Velocity, 2)),
        // And of what turns: Ek = ½·I·ω².
        new Formula(QType.Energy, "Rotational", 0.5,
            ("momentOfInertia", QType.MomentOfInertia, 1), ("angularVelocity", QType.AngularVelocity, 2)),
        // What a charged capacitor holds, E = ½·C·U², and a coil that carries a current, E = ½·L·I². The voltage
        // and the current grow from zero as the energy is stored, so the plain products are twice as much.
        new Formula(QType.Energy, "OfCapacitor", 0.5, ("capacitance", QType.Capacitance, 1), ("voltage", QType.Voltage, 2)),
        new Formula(QType.Energy, "OfInductor", 0.5, ("inductance", QType.Inductance, 1), ("current", QType.Current, 2)),
        // A spring stretched by a deflection, E = ½·k·x², and one twisted through an angle, E = ½·κ·θ².
        new Formula(QType.Energy, "OfSpring", 0.5, ("stiffness", QType.ForcePerLength, 1), ("deflection", QType.Length, 2)),
        new Formula(QType.Energy, "OfTorsionSpring", 0.5,
            ("stiffness", QType.TorsionalStiffness, 1), ("twist", QType.Angle, 2)),
        // Dynamic pressure: q = ½·ρ·v².
        new Formula(QType.Pressure, "Dynamic", 0.5, ("density", QType.Density, 1), ("velocity", QType.Velocity, 2)),
        // From rest under a steady acceleration: s = ½·a·t², and θ = ½·α·t² for what turns. The plain products are
        // the distance and the angle at the final speed, twice as much.
        new Formula(QType.Length, "TravelledFromRest", 0.5, ("acceleration", QType.Acceleration, 1), ("time", QType.Time, 2)),
        new Formula(QType.Angle, "TurnedFromRest", 0.5,
            ("angularAcceleration", QType.AngularAcceleration, 1), ("time", QType.Time, 2)),
        // An ideal gas: p = n·R·T/V, with the absolute temperature.
        new Formula(QType.Pressure, "OfIdealGas", 1,
            ("amount", QType.AmountOfSubstance, 1), ("temperature", QType.Temperature, 1), ("volume", QType.Volume, -1))
        {
            Constant = GasConstant,
        },
        // Van 't Hoff: the osmotic pressure of a dilute solution of that concentration, π = c·R·T.
        new Formula(QType.Pressure, "Osmotic", 1,
            ("concentration", QType.MolarConcentration, 1), ("temperature", QType.Temperature, 1))
        {
            Constant = GasConstant,
        },
        // What a wall holds a heat flow back with, R = d/(λ·A), and what a layer of it passes on each square meter
        // for each kelvin: U = λ/d.
        new Formula(QType.ThermalResistance, "OfWall", 1,
            ("thickness", QType.Length, 1), ("thermalConductivity", QType.ThermalConductivity, -1), ("area", QType.Area, -1)),
        new Formula(QType.HeatTransferCoefficient, "OfLayer", 1,
            ("thermalConductivity", QType.ThermalConductivity, 1), ("thickness", QType.Length, -1)),
        // The inductance of a coil of N turns on a core of that reluctance: L = N²/R.
        new Formula(QType.Inductance, "OfCoil", 1,
            ("turns", QType.Dimensionless, 2), ("reluctance", QType.MagneticReluctance, -1)),
        // What a round shaft resists a twist with: κ = G·J/l, with the polar second moment of its section.
        new Formula(QType.TorsionalStiffness, "OfShaft", 1,
            ("shearModulus", QType.ShearModulus, 1), ("polarMoment", QType.SecondMomentOfArea, 1), ("length", QType.Length, -1)),
        // The numbers that say how a flow and a heat transfer behave. Reynolds: inertia against viscosity, ρ·v·L/η.
        new Formula(QType.Dimensionless, "Reynolds", 1,
            ("density", QType.Density, 1), ("velocity", QType.Velocity, 1), ("length", QType.Length, 1),
            ("dynamicViscosity", QType.DynamicViscosity, -1)),
        // Prandtl: how a fluid passes on momentum against heat, c·η/λ.
        new Formula(QType.Dimensionless, "Prandtl", 1,
            ("specificHeatCapacity", QType.SpecificHeatCapacity, 1), ("dynamicViscosity", QType.DynamicViscosity, 1),
            ("thermalConductivity", QType.ThermalConductivity, -1)),
        // Nusselt and Biot are both h·L/λ: with the conductivity of the fluid it is convection against conduction in
        // the fluid, with that of the solid it is the surface against the inside of the body.
        new Formula(QType.Dimensionless, "Nusselt", 1,
            ("heatTransferCoefficient", QType.HeatTransferCoefficient, 1), ("length", QType.Length, 1),
            ("fluidConductivity", QType.ThermalConductivity, -1)),
        new Formula(QType.Dimensionless, "Biot", 1,
            ("heatTransferCoefficient", QType.HeatTransferCoefficient, 1), ("length", QType.Length, 1),
            ("solidConductivity", QType.ThermalConductivity, -1)),
        // Weber: inertia against surface tension, ρ·v²·L/σ.
        new Formula(QType.Dimensionless, "Weber", 1,
            ("density", QType.Density, 1), ("velocity", QType.Velocity, 2), ("length", QType.Length, 1),
            ("surfaceTension", QType.ForcePerLength, -1)),
        // The dose that counts for the harm done: H = w·D. The weighting factor of the radiation is a number,
        // so that a ratio scales a dose as it scales any quantity.
        new Formula(QType.DoseEquivalent, "OfRadiation", 1,
            ("absorbedDose", QType.AbsorbedDose, 1), ("weightingFactor", QType.Dimensionless, 1)),
        // What a body at an absolute temperature radiates: P = ε·σ·A·T⁴, with ε = 1 for a black body.
        new Formula(QType.Power, "Radiated", 1,
            ("emissivity", QType.Dimensionless, 1), ("area", QType.Area, 1), ("temperature", QType.Temperature, 4))
        {
            Constant = StefanBoltzmannConstant,
        },
        // And where its radiation is strongest: λ = b/T, Wien's displacement law.
        new Formula(QType.Wavelength, "OfPeakRadiation", 1, ("temperature", QType.Temperature, -1))
        {
            Constant = WienConstant,
        },
        // Coulomb's law, F = q₁·q₂/(4π·ε₀·r²), and Newton's law of gravitation, F = G·m₁·m₂/r².
        new Formula(QType.Force, "BetweenCharges", 1.0 / (4.0 * Math.PI),
            ("charge", QType.Charge, 1), ("otherCharge", QType.Charge, 1), ("distance", QType.Length, -2))
        {
            Constant = VacuumPermittivity,
            ConstantPower = -1,
        },
        new Formula(QType.Force, "OfGravity", 1,
            ("mass", QType.Mass, 1), ("otherMass", QType.Mass, 1), ("distance", QType.Length, -2))
        {
            Constant = GravitationalConstant,
        },
        // The amount of a number of particles: n = N/N_A.
        new Formula(QType.AmountOfSubstance, "OfParticles", 1, ("count", QType.Dimensionless, 1))
        {
            Constant = AvogadroConstant,
            ConstantPower = -1,
        },

        // The resistance of a conductor: R = ρ·l/A.
        new Formula(QType.Resistance, "OfConductor", 1,
            ("resistivity", QType.Resistivity, 1), ("length", QType.Length, 1), ("crossSection", QType.Area, -1)),
        // And its conductance: G = σ·A/l.
        new Formula(QType.Conductance, "OfConductor", 1,
            ("conductivity", QType.Conductivity, 1), ("length", QType.Length, -1), ("crossSection", QType.Area, 1)),
        // C = ε·A/d
        new Formula(QType.Capacitance, "OfParallelPlates", 1,
            ("permittivity", QType.Permittivity, 1), ("area", QType.Area, 1), ("separation", QType.Length, -1)),
        // The moment of inertia of a point mass at a distance from the axis: I = m·r².
        new Formula(QType.MomentOfInertia, "OfPointMass", 1, ("mass", QType.Mass, 1), ("radius", QType.Length, 2)),
        // The load a pressure puts on each meter of a strip of that width: q = p·b.
        new Formula(QType.ForcePerLength, "OfLineLoad", 1, ("pressure", QType.Pressure, 1), ("width", QType.Length, 1)),
        // What drives the flux of a coil of N turns, F = N·I, and what its core holds it back with: R = l/(μ·A).
        new Formula(QType.MagnetomotiveForce, "OfCoil", 1, ("turns", QType.Dimensionless, 1), ("current", QType.Current, 1)),
        new Formula(QType.MagneticReluctance, "OfCore", 1,
            ("length", QType.Length, 1), ("permeability", QType.Permeability, -1), ("crossSection", QType.Area, -1)),
        // The inductance of a long coil of N turns: L = μ·N²·A/l.
        new Formula(QType.Inductance, "OfSolenoid", 1,
            ("permeability", QType.Permeability, 1), ("turns", QType.Dimensionless, 2),
            ("crossSection", QType.Area, 1), ("length", QType.Length, -1)),
        // The inverse-square law: E = I/d².
        new Formula(QType.Illuminance, "FromPointSource", 1,
            ("luminousIntensity", QType.LuminousIntensity, 1), ("distance", QType.Length, -2)),

        // The same formulas read the other way, for the constant of the material from a measurement.
        new Formula(QType.Resistivity, "OfConductor", 1,
            ("resistance", QType.Resistance, 1), ("length", QType.Length, -1), ("crossSection", QType.Area, 1)),
        new Formula(QType.Conductivity, "OfConductor", 1,
            ("conductance", QType.Conductance, 1), ("length", QType.Length, 1), ("crossSection", QType.Area, -1)),
        new Formula(QType.Permittivity, "OfParallelPlates", 1,
            ("capacitance", QType.Capacitance, 1), ("area", QType.Area, -1), ("separation", QType.Length, 1)),
        new Formula(QType.Permeability, "OfSolenoid", 1,
            ("inductance", QType.Inductance, 1), ("turns", QType.Dimensionless, -2),
            ("crossSection", QType.Area, -1), ("length", QType.Length, 1)),
        new Formula(QType.LuminousIntensity, "OfPointSource", 1,
            ("illuminance", QType.Illuminance, 1), ("distance", QType.Length, 2)),

        // The strokes of a pump in a second, from what it delivers and what one stroke displaces: f = Q/V. And the
        // pulses in a second that carry a current, each with that charge: f = I/q. Either quotient is as much the
        // angular velocity of a volume or a charge that swings.
        new Formula(QType.Frequency, "OfPump", 1, ("flowRate", QType.VolumeFlowRate, 1), ("displacement", QType.Volume, -1)),
        new Formula(QType.Frequency, "OfPulses", 1, ("current", QType.Current, 1), ("chargeOfAPulse", QType.Charge, -1)),
        // The same two quotients for what swings: ω = I₀/q₀ from the peaks of a current and of its charge, and
        // ω = Q₀/V₀ from the peaks of a flow and of its volume.
        new Formula(QType.AngularVelocity, "FromPeakCurrent", 1,
            ("peakCurrent", QType.Current, 1), ("peakCharge", QType.Charge, -1)),
        new Formula(QType.AngularVelocity, "FromPeakFlowRate", 1,
            ("peakFlowRate", QType.VolumeFlowRate, 1), ("peakVolume", QType.Volume, -1)),
        // The radians of phase in each meter, k = 2π/λ. The waves in each meter are the operator 1 / λ.
        new Formula(QType.AngularWavenumber, "FromWavelength", 2.0 * Math.PI, ("wavelength", QType.Wavelength, -1)),
        // What a capacitor and a coil are to an alternating current, as magnitudes: X = 1/(ω·C) and B = 1/(ω·L).
        // The reactance of the coil and the susceptance of the capacitor are the operators ω·L and ω·C.
        new Formula(QType.Reactance, "OfCapacitor", 1,
            ("capacitance", QType.Capacitance, -1), ("angularVelocity", QType.AngularVelocity, -1)),
        new Formula(QType.Susceptance, "OfInductor", 1,
            ("inductance", QType.Inductance, -1), ("angularVelocity", QType.AngularVelocity, -1)),
        // How sharply a circle of that radius turns: κ = 1/r.
        new Formula(QType.Curvature, "FromRadius", 1, ("radius", QType.Length, -1)),
        // An angle over a length is the phase a wave gains in each meter, k = φ/x, and as much the angle a curve
        // turns through in each meter of its arc, κ = θ/s. So it is no operator and each is written by name.
        new Formula(QType.AngularWavenumber, "FromPhase", 1, ("phase", QType.Angle, 1), ("distance", QType.Length, -1)),
        new Formula(QType.Curvature, "OfArc", 1, ("angle", QType.Angle, 1), ("arc", QType.Length, -1)),
        // One turn in each period: ω = 2π/T. The frequency is the operator 1 / T.
        new Formula(QType.AngularVelocity, "FromPeriod", 2.0 * Math.PI, ("period", QType.Period, -1)),
        // The angle an arc is seen under from the centre of its circle: θ = s/r.
        new Formula(QType.Angle, "FromArc", 1, ("arc", QType.Length, 1), ("radius", QType.Length, -1)),
        // And the solid angle a patch of a sphere is seen under from its centre: Ω = A/r².
        new Formula(QType.SolidAngle, "FromArea", 1, ("area", QType.Area, 1), ("radius", QType.Length, -2)),

        // Newton's law of viscosity between two plates: τ = η·v/d.
        new Formula(QType.Stress, "OfShearedFluid", 1,
            ("dynamicViscosity", QType.DynamicViscosity, 1), ("velocity", QType.Velocity, 1), ("gap", QType.Length, -1)),
        new Formula(QType.DynamicViscosity, "OfShearedFluid", 1,
            ("stress", QType.Stress, 1), ("velocity", QType.Velocity, -1), ("gap", QType.Length, 1)),

        // Half of the nuclei are left after a half-life: λ = ln 2 / T½.
        new Formula(QType.DecayConstant, "FromHalfLife", 0.6931471805599453, ("halfLife", QType.Time, -1)),
        // The decays in each second among N nuclei: A = λ·N.
        new Formula(QType.RadioactiveActivity, "OfNuclei", 1,
            ("decayConstant", QType.DecayConstant, 1), ("nuclei", QType.Dimensionless, 1)),
        // Fourier's law through a wall: P = λ·A·ΔT/d.
        new Formula(QType.Power, "Conducted", 1,
            ("thermalConductivity", QType.ThermalConductivity, 1), ("area", QType.Area, 1),
            ("temperatureDifference", QType.TemperatureDifference, 1), ("thickness", QType.Length, -1)),
    };

    private static Dictionary<(QType, Op, QType), QType>? _rules;

    // Built on first use and not in a field initializer: a mistake in the declarations above then reaches
    // the build output with its own message, not as a bare type initialization failure.
    public static Dictionary<(QType, Op, QType), QType> Rules => _rules ??= RuleBuilder.Build();

    /// <summary>
    /// Quantities on an affine scale, whose zero is an arbitrary point and not the absence of the quantity.
    /// Two such values cannot be added and one cannot be scaled; subtracting two gives the linear quantity
    /// named here. Key = absolute type, value = its difference type.
    /// </summary>
    public static readonly Dictionary<QType, QType> DifferenceOf = new Dictionary<QType, QType>
    {
        { QType.Temperature, QType.TemperatureDifference },
    };

    public static bool IsAffine(QType type) => DifferenceOf.ContainsKey(type);

    /// <summary>
    /// Quantities that share a dimension with others without being the same kind of thing: an angular velocity
    /// in rad/s is not a frequency in Hz with the same number. They get no As...() relabelling to or from the
    /// other quantities of their dimension.
    /// </summary>
    public static readonly HashSet<QType> NotRelabellable = new HashSet<QType>
    {
        QType.Angle, QType.AngularVelocity, QType.LuminousFlux, QType.PhysicalAction, QType.FrequencyDrift,
        QType.SolidAngle, QType.RadiantIntensity, QType.Radiance, QType.Luminance,
        QType.AngularWavenumber,
        QType.Curvature,
    };

    /// <summary>
    /// Conversions between quantities of one dimension that differ by a factor:
    /// target = source * factor, and source = target / factor.
    /// </summary>
    public static readonly Dictionary<(QType Source, QType Target), double> Conversions =
        new Dictionary<(QType Source, QType Target), double>
        {
            { (QType.Frequency, QType.AngularVelocity), 2.0 * Math.PI },
            { (QType.FrequencyDrift, QType.AngularAcceleration), 2.0 * Math.PI },
            { (QType.AngularMomentum, QType.PhysicalAction), 2.0 * Math.PI },
            { (QType.Wavenumber, QType.AngularWavenumber), 2.0 * Math.PI },
        };

    public static readonly Dictionary<QType, UnitInfo> Units = new Dictionary<QType, UnitInfo>
    {
        { QType.Mass, new UnitInfo("grams", "g", 0.001) },
        { QType.Length, new UnitInfo("meters", "m") },
        { QType.Wavelength, new UnitInfo("meters", "m") },
        { QType.Time, new UnitInfo("seconds", "s") },
        { QType.Period, new UnitInfo("seconds", "s") },
        { QType.Temperature, new UnitInfo("kelvins", "K") },
        { QType.TemperatureDifference, new UnitInfo("kelvins", "K") },
        { QType.Area, new UnitInfo("squareMeters", "m²", prefixable: false) },
        { QType.Volume, new UnitInfo("cubicMeters", "m³", prefixable: false) },
        { QType.SectionModulus, new UnitInfo("cubicMeters", "m³", prefixable: false) },
        { QType.SecondMomentOfArea, new UnitInfo("metersToTheFourth", "m⁴", prefixable: false) },
        { QType.Wavenumber, new UnitInfo("reciprocalMeters", "m⁻¹", prefixable: false) },
        { QType.AngularWavenumber, new UnitInfo("radiansPerMeter", "rad/m") },
        { QType.Curvature, new UnitInfo("reciprocalMeters", "m⁻¹", prefixable: false) },
        { QType.Velocity, new UnitInfo("metersPerSecond", "m/s") },
        { QType.Acceleration, new UnitInfo("metersPerSecondSquared", "m/s²") },
        { QType.Force, new UnitInfo("newtons", "N") },
        { QType.Momentum, new UnitInfo("newtonSeconds", "N·s") },
        { QType.Density, new UnitInfo("gramsPerCubicMeter", "g/m³", 0.001) },
        { QType.MolarMass, new UnitInfo("gramsPerMole", "g/mol", 0.001) },
        { QType.MolarConcentration, new UnitInfo("molesPerCubicMeter", "mol/m³") },
        { QType.MolarVolume, new UnitInfo("cubicMetersPerMole", "m³/mol", prefixable: false) },
        { QType.LinearMassDensity, new UnitInfo("gramsPerMeter", "g/m", 0.001) },
        { QType.AreaDensity, new UnitInfo("gramsPerSquareMeter", "g/m²", 0.001) },
        { QType.MassFlowRate, new UnitInfo("gramsPerSecond", "g/s", 0.001) },
        { QType.PowerPerArea, new UnitInfo("wattsPerSquareMeter", "W/m²") },
        { QType.Radiance, new UnitInfo("wattsPerSquareMeterSteradian", "W/(m²·sr)") },
        { QType.Energy, new UnitInfo("joules", "J") },
        { QType.Work, new UnitInfo("joules", "J") },
        { QType.Heat, new UnitInfo("joules", "J") },
        { QType.Torque, new UnitInfo("newtonMeters", "N·m") },
        { QType.TorsionalStiffness, new UnitInfo("newtonMetersPerRadian", "N·m/rad") },
        { QType.Power, new UnitInfo("watts", "W") },
        { QType.RadiantIntensity, new UnitInfo("wattsPerSteradian", "W/sr") },
        { QType.Pressure, new UnitInfo("pascals", "Pa") },
        { QType.Stress, new UnitInfo("pascals", "Pa") },
        { QType.YoungModulus, new UnitInfo("pascals", "Pa") },
        { QType.EnergyDensity, new UnitInfo("joulesPerCubicMeter", "J/m³") },
        { QType.BulkModulus, new UnitInfo("pascals", "Pa") },
        { QType.ShearModulus, new UnitInfo("pascals", "Pa") },
        { QType.Frequency, new UnitInfo("hertz", "Hz") },
        { QType.DecayConstant, new UnitInfo("reciprocalSeconds", "s⁻¹", prefixable: false) },
        { QType.RadioactiveActivity, new UnitInfo("becquerels", "Bq") },
        { QType.Ratio, new UnitInfo("decimalFractions", "", prefixable: false) },
        { QType.Voltage, new UnitInfo("volts", "V") },
        { QType.Current, new UnitInfo("amperes", "A") },
        { QType.MagnetomotiveForce, new UnitInfo("amperes", "A") },
        { QType.Resistance, new UnitInfo("ohms", "Ω") },
        { QType.Reactance, new UnitInfo("ohms", "Ω") },
        { QType.Charge, new UnitInfo("coulombs", "C") },
        { QType.MolarCharge, new UnitInfo("coulombsPerMole", "C/mol") },
        { QType.Capacitance, new UnitInfo("farads", "F") },
        { QType.Inductance, new UnitInfo("henries", "H") },
        { QType.MagneticReluctance, new UnitInfo("amperesPerWeber", "A/Wb") },
        { QType.Conductance, new UnitInfo("siemens", "S") },
        { QType.Susceptance, new UnitInfo("siemens", "S") },
        { QType.ElectricField, new UnitInfo("voltsPerMeter", "V/m") },
        { QType.MagneticField, new UnitInfo("teslas", "T") },
        { QType.MagneticFlux, new UnitInfo("webers", "Wb") },
        { QType.Resistivity, new UnitInfo("ohmMeters", "Ω·m") },
        { QType.Conductivity, new UnitInfo("siemensPerMeter", "S/m") },

        { QType.AmountOfSubstance, new UnitInfo("moles", "mol") },
        { QType.LuminousIntensity, new UnitInfo("candelas", "cd") },
        { QType.LuminousFlux, new UnitInfo("lumens", "lm") },
        { QType.Illuminance, new UnitInfo("lux", "lx") },
        { QType.Luminance, new UnitInfo("candelasPerSquareMeter", "cd/m²") },
        { QType.LuminousEfficacy, new UnitInfo("lumensPerWatt", "lm/W") },
        { QType.Angle, new UnitInfo("radians", "rad") },
        { QType.SolidAngle, new UnitInfo("steradians", "sr") },
        { QType.AngularVelocity, new UnitInfo("radiansPerSecond", "rad/s") },
        { QType.AngularAcceleration, new UnitInfo("radiansPerSecondSquared", "rad/s²") },
        { QType.ForcePerLength, new UnitInfo("newtonsPerMeter", "N/m") },
        { QType.DynamicViscosity, new UnitInfo("pascalSeconds", "Pa·s") },
        { QType.KinematicViscosity, new UnitInfo("squareMetersPerSecond", "m²/s", prefixable: false) },
        { QType.MomentOfInertia, new UnitInfo("gramSquareMeters", "g·m²", 0.001) },
        { QType.AngularMomentum, new UnitInfo("newtonMeterSeconds", "N·m·s") },
        { QType.PhysicalAction, new UnitInfo("jouleSeconds", "J·s") },
        { QType.FrequencyDrift, new UnitInfo("hertzPerSecond", "Hz/s") },
        { QType.VolumeFlowRate, new UnitInfo("cubicMetersPerSecond", "m³/s", prefixable: false) },
        { QType.SpecificEnergy, new UnitInfo("joulesPerKilogram", "J/kg") },
        { QType.DoseEquivalent, new UnitInfo("sieverts", "Sv") },
        { QType.AbsorbedDose, new UnitInfo("grays", "Gy") },
        { QType.SpecificPower, new UnitInfo("wattsPerKilogram", "W/kg") },
        { QType.DoseEquivalentRate, new UnitInfo("sievertsPerSecond", "Sv/s") },
        { QType.AbsorbedDoseRate, new UnitInfo("graysPerSecond", "Gy/s") },
        { QType.HeatCapacity, new UnitInfo("joulesPerKelvin", "J/K") },
        { QType.Entropy, new UnitInfo("joulesPerKelvin", "J/K") },
        { QType.MolarEntropy, new UnitInfo("joulesPerMoleKelvin", "J/(mol·K)") },
        { QType.MolarEnergy, new UnitInfo("joulesPerMole", "J/mol") },
        { QType.MolarHeatCapacity, new UnitInfo("joulesPerMoleKelvin", "J/(mol·K)") },
        { QType.SpecificHeatCapacity, new UnitInfo("joulesPerKilogramKelvin", "J/(kg·K)") },
        { QType.ThermalExpansionCoefficient, new UnitInfo("reciprocalKelvins", "K⁻¹", prefixable: false) },
        { QType.ThermalConductivity, new UnitInfo("wattsPerMeterKelvin", "W/(m·K)") },
        { QType.ThermalConductance, new UnitInfo("wattsPerKelvin", "W/K") },
        { QType.ThermalResistance, new UnitInfo("kelvinsPerWatt", "K/W") },
        { QType.HeatTransferCoefficient, new UnitInfo("wattsPerSquareMeterKelvin", "W/(m²·K)") },
        { QType.CurrentDensity, new UnitInfo("amperesPerSquareMeter", "A/m²") },
        { QType.ElectricDisplacement, new UnitInfo("coulombsPerSquareMeter", "C/m²") },
        { QType.LinearChargeDensity, new UnitInfo("coulombsPerMeter", "C/m") },
        { QType.ChargeDensity, new UnitInfo("coulombsPerCubicMeter", "C/m³") },
        { QType.ElectricFlux, new UnitInfo("voltMeters", "V·m") },
        { QType.ElectricDipoleMoment, new UnitInfo("coulombMeters", "C·m") },
        { QType.MagneticDipoleMoment, new UnitInfo("ampereSquareMeters", "A·m²") },
        { QType.MagneticFieldStrength, new UnitInfo("amperesPerMeter", "A/m") },
        { QType.Permittivity, new UnitInfo("faradsPerMeter", "F/m") },
        { QType.Permeability, new UnitInfo("henriesPerMeter", "H/m") },
        { QType.VoltageChangeRate, new UnitInfo("voltsPerSecond", "V/s") },
        { QType.CurrentChangeRate, new UnitInfo("amperesPerSecond", "A/s") },
        { QType.Jerk, new UnitInfo("metersPerSecondCubed", "m/s³") },
        { QType.TemperatureGradient, new UnitInfo("kelvinsPerMeter", "K/m") },
        { QType.TemperatureChangeRate, new UnitInfo("kelvinsPerSecond", "K/s") },
        { QType.SpecificVolume, new UnitInfo("cubicMetersPerKilogram", "m³/kg", prefixable: false) },
        { QType.SpecificWeight, new UnitInfo("newtonsPerCubicMeter", "N/m³") },
        { QType.VolumetricHeatCapacity, new UnitInfo("joulesPerCubicMeterKelvin", "J/(m³·K)") },
        { QType.RadiantExposure, new UnitInfo("joulesPerSquareMeter", "J/m²") },
        { QType.ThermalDiffusivity, new UnitInfo("squareMetersPerSecond", "m²/s", prefixable: false) },
        { QType.DampingCoefficient, new UnitInfo("newtonSecondsPerMeter", "N·s/m") },
        { QType.PowerDensity, new UnitInfo("wattsPerCubicMeter", "W/m³") },
    };

    public static readonly Dictionary<QType, string> StructNames = new Dictionary<QType, string>
    {
        { QType.Current, "ElectricCurrent" },
    };

    // ── Alternate (non-SI) units ────────────────────────────────
    // SI prefixes are auto-generated for the base unit.
    // These are additional units with their own conversion factors.
    // The formula and its reverse are stated on AltUnit.

    // A heat and a work are measured in the units of an energy, and a stress in the psi of a pressure.
    private static readonly AltUnit[] EnergyUnits =
    {
        // The thermochemical calorie, 4.184 J; the calorie of the International Table is the one named so.
        new AltUnit("Calories",                4.184,            symbol: "cal"),
        new AltUnit("InternationalTableCalories", 4.1868,        symbol: "cal(IT)"),
        new AltUnit("Kilocalories",            4184.0,           symbol: "kcal"),
        new AltUnit("WattHours",               3600.0,           symbol: "W·h"),
        new AltUnit("KilowattHours",           3600000.0,        symbol: "kW·h"),
        new AltUnit("BritishThermalUnits",     1055.05585262,    symbol: "BTU"),
        new AltUnit("Electronvolts",           1.602176634e-19,  symbol: "eV"),
        new AltUnit("Ergs",                    1e-7,             symbol: "erg"),
        // A pound-force along a foot: 0.3048 × 0.45359237 × 9.80665.
        new AltUnit("FootPoundsForce",         1.3558179483314004, symbol: "ft·lbf"),
    };

    // A wavelength is read in ångströms as a length is, and a period in the units of a time.
    private static readonly AltUnit Angstroms = new AltUnit("Angstroms", 1e-10, symbol: "Å");

    private static readonly AltUnit[] TimeUnits =
    {
        new AltUnit("Minutes",          60.0,          symbol: "min"),
        new AltUnit("Hours",            3600.0,        symbol: "h"),
        new AltUnit("Days",             86400.0,       symbol: "d"),
        new AltUnit("Weeks",            604800.0,      symbol: "wk"),
        new AltUnit("Years",            31557600.0,    symbol: "yr"),
    };

    // A pound-force on a square inch, 0.45359237 × 9.80665 / 0.0254², written out to the last digit a double holds:
    // a shorter number is a slightly different unit, and a psi was then not a pound-force over a square inch.
    private static readonly AltUnit Psi = new AltUnit("Psi", 6894.757293168362, symbol: "psi");

    // A thousand of them, to the last digit a double holds.
    private static readonly AltUnit Ksi = new AltUnit("Ksi", 6894757.293168361, symbol: "ksi");

    public static readonly Dictionary<QType, AltUnit[]> AlternateUnits = new Dictionary<QType, AltUnit[]>
    {
        { QType.Length, new[]
        {
            new AltUnit("Miles",           1609.344,       symbol: "mi"),
            new AltUnit("Yards",           0.9144,         symbol: "yd"),
            new AltUnit("Feet",            0.3048,         symbol: "ft"),
            new AltUnit("Inches",          0.0254,         symbol: "in"),
            new AltUnit("NauticalMiles",   1852.0,         symbol: "nmi"),
            // Exact by definition since 2012 (IAU resolution B2).
            new AltUnit("AstronomicalUnits", 149597870700.0, symbol: "au"),
            // A thousandth of an inch.
            new AltUnit("Mils",            2.54e-5,        symbol: "mil"),
            // A Julian year at the speed of light, 31557600 × 299792458, and 648000/π astronomical units to the last
            // digit a double holds (IAU 2015 resolution B2).
            new AltUnit("LightYears",      9460730472580800.0,   symbol: "ly"),
            new AltUnit("Parsecs",         3.085677581491367e16, symbol: "pc"),
            Angstroms,
        }},
        { QType.Wavelength, new[] { Angstroms } },

        { QType.Area, new[]
        {
            new AltUnit("SquareFeet",       0.09290304,    symbol: "ft²"),
            new AltUnit("SquareInches",     0.00064516,    symbol: "in²"),
            new AltUnit("SquareYards",      0.83612736,    symbol: "yd²"),
            new AltUnit("SquareMiles",      2589988.110336,symbol: "mi²"),
            new AltUnit("Acres",            4046.8564224,  symbol: "ac"),
            new AltUnit("Hectares",         10000.0,       symbol: "ha"),
            new AltUnit("SquareKilometers", 1e6,           symbol: "km²"),
            new AltUnit("SquareCentimeters",1e-4,          symbol: "cm²"),
            new AltUnit("SquareMillimeters",1e-6,          symbol: "mm²"),
            new AltUnit("Barns",            1e-28,         symbol: "b"),
        }},

        { QType.SecondMomentOfArea, new[]
        {
            new AltUnit("CentimetersToTheFourth", 1e-8,  symbol: "cm⁴"),
            new AltUnit("MillimetersToTheFourth", 1e-12, symbol: "mm⁴"),
        }},

        { QType.SectionModulus, new[]
        {
            new AltUnit("CubicCentimeters", 1e-6, symbol: "cm³"),
            new AltUnit("CubicMillimeters", 1e-9, symbol: "mm³"),
        }},

        { QType.Volume, new[]
        {
            new AltUnit("Liters",           0.001,         symbol: "L"),
            new AltUnit("Milliliters",      1e-6,          symbol: "mL"),
            new AltUnit("USGallons",        0.003785411784,symbol: "gal"),
            new AltUnit("ImperialGallons",  0.00454609,    symbol: "imp gal"),
            new AltUnit("CubicFeet",        0.028316846592,symbol: "ft³"),
            new AltUnit("CubicInches",      1.6387064e-5,  symbol: "in³"),
            new AltUnit("CubicCentimeters", 1e-6,          symbol: "cm³"),
            new AltUnit("CubicMillimeters", 1e-9,          symbol: "mm³"),
            // 42 US gallons, and a 128th of one.
            new AltUnit("OilBarrels",       0.158987294928,   symbol: "bbl"),
            new AltUnit("USFluidOunces",    2.95735295625e-5, symbol: "fl oz"),
        }},

        { QType.Mass, new[]
        {
            new AltUnit("Pounds",           0.45359237,    symbol: "lb"),
            new AltUnit("Ounces",           0.028349523125,symbol: "oz"),
            new AltUnit("Tonnes",           1000.0,        symbol: "t"),
            new AltUnit("Stones",           6.35029318,    symbol: "st"),
            new AltUnit("Grains",           6.479891e-5,   symbol: "gr"),
            // A pound-force over a foot per second squared, 0.45359237 × 9.80665 / 0.3048, to the last digit a
            // double holds: computed in doubles it rounds twice and ends one digit short.
            new AltUnit("Slugs",            14.593902937206364, symbol: "slug"),
            // 2000 and 2240 pounds.
            new AltUnit("ShortTons",        907.18474,     symbol: "sh tn"),
            new AltUnit("LongTons",         1016.0469088,  symbol: "long tn"),
            // The atomic mass constant of CODATA 2022, as among the constants.
            new AltUnit("Daltons",          1.66053906892e-27, symbol: "Da"),
        }},

        { QType.Time, TimeUnits },
        { QType.Period, TimeUnits },

        { QType.Temperature, new[]
        {
            new AltUnit("DegreesCelsius",    1.0,       273.15,            "°C"),
            new AltUnit("DegreesFahrenheit", 5.0,       273.15,            "°F", divisor: 9.0, zero: 32.0),
            new AltUnit("DegreesRankine",    5.0,       0.0,               "°R", divisor: 9.0),
        }},

        // No offsets: a difference of 1 °C is a difference of 1 K.
        { QType.TemperatureDifference, new[]
        {
            new AltUnit("DegreesCelsius",    1.0,       symbol: "Δ°C"),
            new AltUnit("DegreesFahrenheit", 5.0,       symbol: "Δ°F", divisor: 9.0),
            new AltUnit("DegreesRankine",    5.0,       symbol: "Δ°R", divisor: 9.0),
        }},

        { QType.Angle, new[]
        {
            new AltUnit("Degrees",           Math.PI / 180.0, symbol: "°"),
            new AltUnit("Revolutions",       2.0 * Math.PI,   symbol: "rev"),
            new AltUnit("Arcminutes",        Math.PI / 10800.0, symbol: "′"),
            new AltUnit("Arcseconds",        Math.PI / 648000.0, symbol: "″"),
            new AltUnit("Gradians",          Math.PI / 200.0, symbol: "gon"),
        }},

        { QType.AngularVelocity, new[]
        {
            // π/30, to the last digit a double holds: 2π/60 in doubles ends one digit short.
            new AltUnit("RevolutionsPerMinute", 0.10471975511965978, symbol: "rpm"),
            new AltUnit("DegreesPerSecond",     Math.PI / 180.0,      symbol: "°/s"),
        }},

        { QType.DynamicViscosity, new[]
        {
            new AltUnit("Poise",             0.1,   symbol: "P"),
            new AltUnit("Centipoise",        0.001, symbol: "cP"),
        }},

        { QType.AbsorbedDose, new[]
        {
            new AltUnit("Rads",              0.01, symbol: "rad"),
        }},

        { QType.DoseEquivalent, new[]
        {
            new AltUnit("Rems",              0.01, symbol: "rem"),
        }},

        { QType.AbsorbedDoseRate, new[]
        {
            new AltUnit("GraysPerHour",      1.0, symbol: "Gy/h", divisor: 3600.0),
        }},

        { QType.DoseEquivalentRate, new[]
        {
            new AltUnit("SievertsPerHour",      1.0, symbol: "Sv/h", divisor: 3600.0),
            new AltUnit("MicrosievertsPerHour", 1.0, symbol: "μSv/h", divisor: 3.6e9),
        }},

        { QType.Wavenumber, new[]
        {
            new AltUnit("ReciprocalCentimeters", 100.0, symbol: "cm⁻¹"),
        }},

        { QType.MolarVolume, new[]
        {
            new AltUnit("LitersPerMole",     0.001, symbol: "L/mol"),
        }},

        { QType.MolarConcentration, new[]
        {
            new AltUnit("MolesPerLiter",     1000.0, symbol: "mol/L"),
        }},

        { QType.KinematicViscosity, new[]
        {
            new AltUnit("Stokes",            0.0001,   symbol: "St"),
            new AltUnit("Centistokes",       0.000001, symbol: "cSt"),
        }},

        { QType.MassFlowRate, new[]
        {
            new AltUnit("KilogramsPerHour",  1.0, symbol: "kg/h", divisor: 3600.0),
            new AltUnit("TonnesPerHour",     1000.0, symbol: "t/h", divisor: 3600.0),
            // A pound, 0.45359237 kg, in an hour, as whole numbers.
            new AltUnit("PoundsPerHour",     45359237.0, symbol: "lb/h", divisor: 3.6e11),
        }},

        { QType.TorsionalStiffness, new[]
        {
            new AltUnit("NewtonMetersPerDegree", 180.0, symbol: "N·m/°", divisor: Math.PI),
        }},

        { QType.VolumeFlowRate, new[]
        {
            new AltUnit("LitersPerSecond",     0.001,        symbol: "L/s"),
            new AltUnit("LitersPerMinute",     1.0,          symbol: "L/min", divisor: 60000.0),
            new AltUnit("CubicMetersPerHour",  1.0,          symbol: "m³/h", divisor: 3600.0),
            // A US gallon, 0.003785411784 m³, and a cubic foot, 0.028316846592 m³, in sixty seconds, as whole numbers.
            new AltUnit("USGallonsPerMinute",  3785411784.0,  symbol: "gal/min", divisor: 6e13),
            new AltUnit("CubicFeetPerMinute",  28316846592.0, symbol: "ft³/min", divisor: 6e13),
        }},

        { QType.Velocity, new[]
        {
            new AltUnit("KilometersPerHour", 1000.0,      symbol: "km/h", divisor: 3600.0),
            new AltUnit("MilesPerHour",      0.44704,      symbol: "mph"),
            new AltUnit("Knots",             1852.0,       symbol: "kn", divisor: 3600.0),
            new AltUnit("FeetPerSecond",     0.3048,       symbol: "ft/s"),
            // A foot, 0.3048 m, in sixty seconds, as whole numbers.
            new AltUnit("FeetPerMinute",     3048.0,       symbol: "ft/min", divisor: 600000.0),
        }},

        { QType.Force, new[]
        {
            new AltUnit("PoundsForce",       4.4482216152605, symbol: "lbf"),
            new AltUnit("KilogramsForce",    9.80665,         symbol: "kgf"),
            new AltUnit("Dynes",             1e-5,            symbol: "dyn"),
            new AltUnit("Kips",              4448.2216152605, symbol: "kip"),
        }},

        { QType.Torque, new[]
        {
            // A pound-force on an arm of a foot, the number of the foot-pound-force of an energy.
            new AltUnit("PoundForceFeet",   1.3558179483314004, symbol: "lbf·ft"),
            // A pound-force on an arm of an inch: 0.0254 × 0.45359237 × 9.80665.
            new AltUnit("PoundForceInches", 0.1129848290276167, symbol: "lbf·in"),
            new AltUnit("KilogramForceMeters", 9.80665,         symbol: "kgf·m"),
        }},

        { QType.Acceleration, new[]
        {
            // Exact by definition (CGPM, 1901).
            new AltUnit("StandardGravity",      9.80665, symbol: "g"),
            new AltUnit("FeetPerSecondSquared", 0.3048,  symbol: "ft/s²"),
        }},

        { QType.Energy, EnergyUnits },
        { QType.Work, EnergyUnits },
        { QType.Heat, EnergyUnits },

        { QType.Power, new[]
        {
            // 550 foot-pounds-force in a second: 550 × 0.3048 × 0.45359237 × 9.80665.
            new AltUnit("Horsepower",              745.6998715822702, symbol: "hp"),
            new AltUnit("MetricHorsepower",        735.49875,        symbol: "PS"),
            // Exact by definition: the horsepower on the nameplate of an electric motor.
            new AltUnit("ElectricalHorsepower",    746.0,            symbol: "hp(E)"),
            new AltUnit("BritishThermalUnitsPerHour", 1055.05585262 / 3600.0, symbol: "BTU/h"),
        }},

        { QType.Pressure, new[]
        {
            new AltUnit("Bars",             100000.0,       symbol: "bar"),
            new AltUnit("Millibars",        100.0,          symbol: "mbar"),
            new AltUnit("Atmospheres",      101325.0,       symbol: "atm"),
            Psi,
            Ksi,
            new AltUnit("Torr",             101325.0,       symbol: "Torr", divisor: 760.0),
            new AltUnit("MillimetersOfMercury", 133.322387415, symbol: "mmHg"),
            // 25.4 of the millimeter of mercury above, and an inch of water of 1000 kg/m³ under standard gravity:
            // 1000 × 9.80665 × 0.0254. Both are the conventional units, exact by definition.
            new AltUnit("InchesOfMercury",  3386.388640341, symbol: "inHg"),
            new AltUnit("InchesOfWater",    249.08891,      symbol: "inH₂O"),
            new AltUnit("KilogramsForcePerSquareCentimeter", 98066.5, symbol: "kgf/cm²"),
        }},
        { QType.Stress, new[] { Psi, Ksi } },
        { QType.YoungModulus, new[] { Psi, Ksi } },
        { QType.ShearModulus, new[] { Psi, Ksi } },
        { QType.BulkModulus, new[] { Psi, Ksi } },

        { QType.Frequency, new[]
        {
            new AltUnit("RevolutionsPerMinute", 1.0, symbol: "rpm", divisor: 60.0),
        }},

        { QType.MagneticField, new[]
        {
            new AltUnit("Gauss",            1e-4,    symbol: "G"),
        }},

        { QType.Ratio, new[]
        {
            new AltUnit("Percent",           0.01, symbol: "%"),
            new AltUnit("PartsPerMillion",   1e-6, symbol: "ppm"),
            new AltUnit("PartsPerBillion",   1e-9, symbol: "ppb"),
        }},

        { QType.Conductivity, new[]
        {
            new AltUnit("MicrosiemensPerCentimeter", 1e-4, symbol: "μS/cm"),
        }},

        { QType.Resistivity, new[]
        {
            new AltUnit("OhmCentimeters",                0.01, symbol: "Ω·cm"),
            new AltUnit("OhmSquareMillimetersPerMeter",  1e-6, symbol: "Ω·mm²/m"),
        }},

        { QType.CurrentDensity, new[]
        {
            new AltUnit("AmperesPerSquareMillimeter", 1e6, symbol: "A/mm²"),
        }},

        { QType.ElectricField, new[]
        {
            new AltUnit("KilovoltsPerMillimeter", 1e6, symbol: "kV/mm"),
        }},

        { QType.SpecificEnergy, new[]
        {
            new AltUnit("WattHoursPerKilogram", 3600.0, symbol: "W·h/kg"),
        }},

        { QType.RadioactiveActivity, new[]
        {
            // Exact by definition.
            new AltUnit("Curies", 3.7e10, symbol: "Ci"),
        }},

        // The British thermal unit of the International Table, 1055.05585262 J, in an hour through a foot, or through
        // a square foot, for a degree Fahrenheit, each to the last digit a double holds; and to a pound for a degree
        // Fahrenheit, which is 4186.8 J/(kg·K) exactly.
        { QType.ThermalConductivity, new[]
        {
            new AltUnit("BritishThermalUnitsPerHourFootDegreeFahrenheit", 1.7307346663713912, symbol: "BTU/(h·ft·°F)"),
        }},

        { QType.HeatTransferCoefficient, new[]
        {
            new AltUnit("BritishThermalUnitsPerHourSquareFootDegreeFahrenheit", 5.678263341113488, symbol: "BTU/(h·ft²·°F)"),
        }},

        { QType.SpecificHeatCapacity, new[]
        {
            new AltUnit("BritishThermalUnitsPerPoundDegreeFahrenheit", 4186.8, symbol: "BTU/(lb·°F)"),
        }},

        { QType.MagneticFieldStrength, new[]
        {
            // 1000/(4π) A/m, the unit of the system in which a gauss is the unit of the field.
            new AltUnit("Oersteds", 1000.0, symbol: "Oe", divisor: 4.0 * Math.PI),
        }},

        { QType.Illuminance, new[]
        {
            // A lumen on a square foot, 0.09290304 m², as whole numbers.
            new AltUnit("FootCandles", 1e8, symbol: "fc", divisor: 9290304.0),
        }},

        { QType.Charge, new[]
        {
            new AltUnit("AmpereHours",      3600.0,  symbol: "A·h"),
            new AltUnit("MilliampereHours",  3.6,     symbol: "mA·h"),
        }},

        { QType.Density, new[]
        {
            new AltUnit("GramsPerCubicCentimeter", 1000.0,       symbol: "g/cm³"),
            // The units of a mass concentration, which is read as a density is.
            new AltUnit("GramsPerLiter",           1.0,          symbol: "g/L"),
            new AltUnit("MilligramsPerLiter",      1e-3,         symbol: "mg/L"),
            // A pound in a cubic foot: 0.45359237 / 0.3048³.
            new AltUnit("PoundsPerCubicFoot",      16.018463373960138, symbol: "lb/ft³"),
        }},

        { QType.VoltageChangeRate, new[]
        {
            new AltUnit("VoltsPerMicrosecond", 1e6, symbol: "V/μs"),
        }},

        { QType.CurrentChangeRate, new[]
        {
            new AltUnit("AmperesPerMicrosecond", 1e6, symbol: "A/μs"),
        }},

        { QType.TemperatureChangeRate, new[]
        {
            new AltUnit("KelvinsPerMinute", 1.0, symbol: "K/min", divisor: 60.0),
        }},

        { QType.RadiantExposure, new[]
        {
            new AltUnit("KilowattHoursPerSquareMeter", 3.6e6, symbol: "kW·h/m²"),
        }},

        { QType.ThermalDiffusivity, new[]
        {
            new AltUnit("SquareMillimetersPerSecond", 1e-6, symbol: "mm²/s"),
        }},
    };

    public static string GetStructName(QType type) =>
        StructNames.TryGetValue(type, out var name) ? name : type.ToString();
}