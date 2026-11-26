# 11. Coming from UnitsNet

This chapter is for readers who know UnitsNet and want to find their way in Etalon. Its tables are written against
UnitsNet 5.75.1, and the tests in `tests/Etalon.Comparison.Tests/Breadth/CoverageTests.cs` hold each name to both
libraries, so a table that went wrong would fail a test. The chapter is about moving code, not about which library to
choose.

## Quantity names that differ

Of Etalon's 118 quantities, 48 have the same name in UnitsNet. These have another name there:

| Etalon | UnitsNet 5.75.1 |
|---|---|
| `AbsorbedDose` | `AbsorbedDoseOfIonizingRadiation` |
| `AngularAcceleration` | `RotationalAcceleration` |
| `AngularVelocity` | `RotationalSpeed` |
| `Charge` | `ElectricCharge` |
| `ChargeDensity` | `ElectricChargeDensity` |
| `Conductance` | `ElectricConductance` |
| `Conductivity` | `ElectricConductivity` |
| `CurrentChangeRate` | `ElectricCurrentGradient` |
| `CurrentDensity` | `ElectricCurrentDensity` |
| `DoseEquivalent` | `RadiationEquivalentDose` |
| `DoseEquivalentRate` | `RadiationEquivalentDoseRate` |
| `Inductance` | `ElectricInductance` |
| `LinearMassDensity` | `LinearDensity` |
| `MassFlowRate` | `MassFlow` |
| `MolarConcentration` | `Molarity` |
| `MomentOfInertia` | `MassMomentOfInertia` |
| `Momentum` | `Impulse` |
| `PowerPerArea` | `HeatFlux` |
| `RadiantExposure` | `Irradiation` |
| `RadioactiveActivity` | `Radioactivity` |
| `Reactance` | `ElectricReactance` |
| `Resistance` | `ElectricResistance` |
| `Resistivity` | `ElectricResistivity` |
| `SecondMomentOfArea` | `AreaMomentOfInertia` |
| `SpecificHeatCapacity` | `SpecificEntropy` |
| `Susceptance` | `ElectricSusceptance` |
| `TemperatureDifference` | `TemperatureDelta` |
| `ThermalExpansionCoefficient` | `CoefficientOfThermalExpansion` |
| `Time` | `Duration` |
| `TorsionalStiffness` | `RotationalStiffness` |
| `Velocity` | `Speed` |
| `Voltage` | `ElectricPotential` |
| `VoltageChangeRate` | `ElectricPotentialChangeRate` |
| `VolumeFlowRate` | `VolumeFlow` |
| `Wavenumber` | `ReciprocalLength` |

UnitsNet also has a second type for three Etalon quantities: `ElectricCapacitance` beside `Capacitance`, `Irradiance`
beside `HeatFlux` (Etalon's `PowerPerArea`), and `Luminosity` beside `Power`.

## Quantities that are one type in UnitsNet

Etalon has a type of its own where a formula holds for one quantity and not for another with the same units ([chapter 5](05-shared-units.md)).
UnitsNet folds these into the quantity of those units:

| Etalon | UnitsNet 5.75.1 |
|---|---|
| `Stress`, `YoungModulus`, `ShearModulus`, `BulkModulus` | `Pressure` |
| `Work`, `Heat` | `Energy` |
| `Wavelength` | `Length` |
| `Period` | `Duration` |
| `HeatCapacity` | `Entropy` |
| `MolarHeatCapacity` | `MolarEntropy` |
| `DecayConstant` | `Frequency` |
| `Curvature` | `ReciprocalLength` |

Code that used a UnitsNet `Pressure` for a stress uses Etalon's `Stress`, and `.AsPressure()` where a formula is stated
for a pressure.

## Quantities only one of them has

These 23 quantities of Etalon have no counterpart in UnitsNet: `AbsorbedDoseRate`, `AngularMomentum`,
`AngularWavenumber`, `DampingCoefficient`, `ElectricDipoleMoment`, `ElectricDisplacement`, `ElectricFlux`,
`FrequencyDrift`, `LinearChargeDensity`, `LuminousEfficacy`, `MagneticDipoleMoment`, `MagneticFieldStrength`,
`MagneticReluctance`, `MagnetomotiveForce`, `MolarCharge`, `MolarVolume`, `PhysicalAction`, `Radiance`,
`RadiantIntensity`, `SectionModulus`, `SpecificPower`, `ThermalConductance` and `ThermalDiffusivity`.

UnitsNet 5.75.1 has 49 quantities that Etalon has not: `AmplitudeRatio`, `ApparentEnergy`, `ApparentPower`,
`BitRate`, `BrakeSpecificFuelConsumption`, `Compressibility`, `DoseAreaProduct`, `ElectricAdmittance`,
`ElectricApparentEnergy`, `ElectricApparentPower`, `ElectricImpedance`, `ElectricPotentialAc`, `ElectricPotentialDc`,
`ElectricReactiveEnergy`, `ElectricReactivePower`, `ElectricSurfaceChargeDensity`, `FluidResistance`,
`ForceChangeRate`, `FuelEfficiency`, `Information`, `LeakRate`, `Level`, `LinearPowerDensity`, `Magnetization`,
`MassConcentration`, `MassFlux`, `MassFraction`, `Molality`, `MolarFlow`, `PorousMediumPermeability`, `PowerRatio`,
`PressureChangeRate`, `RadiationExposure`, `RatioChangeRate`, `ReactiveEnergy`, `ReactivePower`, `ReciprocalArea`,
`RelativeHumidity`, `RotationalStiffnessPerLength`, `Scalar`, `SpecificFuelConsumption`, `StandardVolumeFlow`,
`TorquePerLength`, `Turbidity`, `VitaminA`, `VolumeConcentration`, `VolumeFlowPerArea`, `VolumePerLength` and
`WarpingMomentOfInertia`.

Some of these are left out of Etalon on purpose ([chapter 10](10-pitfalls-and-limits.md)): apparent and reactive
power, impedance and admittance, logarithmic levels and ratios, and the compressibility. A mass concentration is read
in Etalon as a `Density` is, in `GramsPerLiter` and `MilligramsPerLiter`.

## What to know when moving code

The behaviour of Etalon that matters most when code comes from another units library, each described in its chapter:

- **A quantity holds its value in SI units, not in the unit it was made in.** Reading it back in that unit can change
  the last bit ([chapter 2](02-quantities-and-units.md)). The default text is in the SI unit; `ToString(unit)` writes
  it in another ([chapter 3](03-units-as-values.md)).
- **The default text keeps six significant digits:** 1.23456789 m is `1.23457 m` ([chapter 7](07-text.md)).
- **An operator exists only where a formula of physics is stated.** A force times a length is a `Work`, and the torque
  of a lever is `(force * arm).AsTorque()` ([chapter 5](05-shared-units.md)).
- **A frequency and an angular velocity are two kinds,** converted with `ToAngularVelocity()` and `ToFrequency()` by an
  exact 2π, and never added or relabelled ([chapter 5](05-shared-units.md)).
- **`NaN` and infinity are accepted,** and a division by zero gives an infinite quantity
  ([chapter 10](10-pitfalls-and-limits.md)).
- **Parsing is strict:** a number in the given culture and one of the symbols the library writes, with the quantity
  type known: `Length.Parse("3 km", provider)`, or `UnitConversion.TryParse(type, text, provider, out quantity)` for a
  type known at run time ([chapter 7](07-text.md)).
- **`ApproximatelyEquals` takes a relative tolerance** as a `double` ([chapter 10](10-pitfalls-and-limits.md)).
- **System.Text.Json and data contracts work without a package** ([chapter 8](08-serialization.md)).
- **`PhysicalQuantity` does arithmetic with dimensional analysis** on quantities whose types are known only at run time
  ([chapter 9](09-runtime-layer.md)).

Equality is the equality of the SI values. One meter and 100 centimeters are equal, with `==` as with `Equals`, and so
are their hash codes:

```csharp
Length meter = Length.FromMeters(1);
Length hundredCentimeters = Length.FromCentimeters(100);

Console.WriteLine(meter == hundredCentimeters);
Console.WriteLine(meter.Equals(hundredCentimeters));
Console.WriteLine(meter.GetHashCode() == hundredCentimeters.GetHashCode());
```

```text
True
True
True
```

Values that are equal in decimal but were made in different units can still differ in the last bit
([chapter 10](10-pitfalls-and-limits.md)).

## Unit names

Etalon names a unit by its property, in the plural, and the factory method is that name after `From`: `Feet` and
`FromFeet`, `Psi` and `FromPsi`. The table at the end of [chapter 2](02-quantities-and-units.md) lists every unit of every quantity; look a unit up
there rather than assuming it has the same name in both libraries.
