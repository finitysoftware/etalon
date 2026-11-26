# 5. Quantities that share their units

Many quantities have the same units and are still different quantities. A work, a heat and a torque are all newton
meters, a stress and a Young modulus are both pascals, and a frequency and an angular velocity are both one over a
second. Etalon gives each of them a type of its own where a formula holds for the one and not for the other, so that
the compiler can let the right formula through and refuse the wrong one. This chapter shows the two ways between such
types: relabelling a sibling with `As...()`, and converting a kind with `To...()`.

## Siblings and `As...()`

Two quantities with the same units and the same number for the same physical situation are siblings. A sibling becomes
the other with a method `As` followed by the name of the other type. The number does not change; only the type does.

A force times a length is a `Work`: the energy a force gives along a path. The torque of a force on a lever arm has
the same units and is a different quantity, because it is what turns, and its power is a torque times an angular
velocity. So the torque on a lever is the product relabelled:

```csharp
Force force = Force.FromNewtons(50);
Length arm = Length.FromMeters(0.3);

Work work = force * arm;
Torque torque = (force * arm).AsTorque();
Power power = torque * AngularVelocity.FromRevolutionsPerMinute(1500);

Console.WriteLine(work);
Console.WriteLine(torque);
Console.WriteLine(power);
```

```text
15 J
15 N·m
2356.19 W
```

A formula stated for one sibling takes that sibling. The energy each kilogram gets is an energy over a mass, so a work
is relabelled first; `work / mass` does not compile:

```csharp
Work lifting = Work.FromJoules(10);
Mass mass = Mass.FromKilograms(2);

SpecificEnergy perKilogram = lifting.AsEnergy() / mass;
Console.WriteLine(perKilogram);
```

```text
5 J/kg
```

The siblings of the library, each with `As...()` to every other one of its group:

| SI units | Siblings |
|---|---|
| J, N·m, N·m/rad | `Energy`, `Work`, `Heat`, `Torque`, `TorsionalStiffness` |
| Pa, J/m³ | `Pressure`, `Stress`, `YoungModulus`, `ShearModulus`, `BulkModulus`, `EnergyDensity` |
| s | `Time`, `Period` |
| m | `Length`, `Wavelength` |
| Ω | `Resistance`, `Reactance` |
| S | `Conductance`, `Susceptance` |
| A | `ElectricCurrent`, `MagnetomotiveForce` |
| J/K | `Entropy`, `HeatCapacity` |
| J/(mol·K) | `MolarEntropy`, `MolarHeatCapacity` |
| m³ | `Volume`, `SectionModulus` |
| m²/s | `KinematicViscosity`, `ThermalDiffusivity` |
| kg/s | `MassFlowRate`, `DampingCoefficient` |
| N/m, J/m² | `ForcePerLength`, `RadiantExposure` |
| J/kg, Gy, Sv | `SpecificEnergy`, `AbsorbedDose`, `DoseEquivalent` |
| W/kg, Gy/s, Sv/s | `SpecificPower`, `AbsorbedDoseRate`, `DoseEquivalentRate` |
| Hz, s⁻¹, Bq | `Frequency`, `DecayConstant`, `RadioactiveActivity` |

A relabelling does what it is told, also where it has no physical meaning: nothing stops a pressure from becoming a
Young modulus. Siblings share the units that are used for both, so a heat is read in calories and a stress in psi as an
energy and a pressure are.

## Which reading an expression gets

Some expressions have two readings that hold the same number, and the library chooses one. The other is one
relabelling away:

- A force times a length is a `Work`; a torque is `(force * arm).AsTorque()`.
- A force over an area is a `Pressure`; a stress is `.AsStress()`.
- A power times a time is an `Energy`.
- A stress over a ratio is a `YoungModulus`.
- A length over a length is a `Ratio`; the angle of an arc is `Angle.FromArc(arc, radius)`, because an angle is a kind
  (see below).

```csharp
Console.WriteLine((Force.FromNewtons(50) / Area.FromSquareCentimeters(10)).GetType().Name);
Console.WriteLine((Power.FromKilowatts(2) * Time.FromHours(3)).ToString(Energy.Units.KilowattHours));
Console.WriteLine((Stress.FromMegapascals(210) / Ratio.FromSI(0.001)).GetType().Name);
```

```text
Pressure
6 kW·h
YoungModulus
```

## Kinds and `To...()`

A hertz and a radian per second have the same dimension and are not the same number: one cycle in a second is 2π
radians in a second. A frequency and an angular velocity are therefore two kinds of quantity, and between them there is
a conversion that multiplies or divides by 2π, not a relabelling:

```csharp
Frequency mains = Frequency.FromHertz(50);
AngularVelocity omega = mains.ToAngularVelocity();

Console.WriteLine(omega);
Console.WriteLine(omega.ToFrequency());
Console.WriteLine(omega.ToString(AngularVelocity.Units.RevolutionsPerMinute));
```

```text
314.159 rad/s
50 Hz
3000 rpm
```

The reactance of a coil is X = ω·L, and it holds for the angular velocity. A frequency in its place is refused, and a
frequency and an angular velocity are not added:

```csharp
Inductance coil = Inductance.FromHenries(0.1);
Frequency mains = Frequency.FromHertz(50);

Reactance right = coil * mains.ToAngularVelocity();
var wrong = coil * mains;                                          // error CS0019
var sum = mains + AngularVelocity.FromRadiansPerSecond(1);         // error CS0019
AngularVelocity omega = mains;                                     // error CS0029
```

The working line gives 31.4159 Ω. Both kinds have a revolution per minute, and it is the same speed in each:

```csharp
Console.WriteLine(Frequency.FromRevolutionsPerMinute(3000));
Console.WriteLine(AngularVelocity.FromRevolutionsPerMinute(3000));
```

```text
50 Hz
314.159 rad/s
```

There are four such pairs. Each has a `To...()` both ways and no `As...()`:

| Kind | Other kind | Factor |
|---|---|---|
| `Frequency` (Hz) | `AngularVelocity` (rad/s) | 2π |
| `Wavenumber` (m⁻¹) | `AngularWavenumber` (rad/m) | 2π |
| `FrequencyDrift` (Hz/s) | `AngularAcceleration` (rad/s²) | 2π |
| `PhysicalAction` (J·s) | `AngularMomentum` (N·m·s) | 2π |

The last pair is why the Planck constant is a `PhysicalAction` and the reduced Planck constant an `AngularMomentum`:
the energy of a photon is h·f with a frequency and ħ·ω with an angular velocity, and both give the same energy.

```csharp
Frequency green = Frequency.FromTerahertz(540);

Energy byFrequency = PhysicalConstants.PlanckConstant * green;
Energy byAngularVelocity = PhysicalConstants.ReducedPlanckConstant * green.ToAngularVelocity();

Console.WriteLine(byFrequency);
Console.WriteLine(byAngularVelocity);
```

```text
3.57808E-19 J
3.57808E-19 J
```

## The angle and the solid angle

An angle is a kind of quantity and not a number: it has no units of its own, and still a length times a number is not
an arc. `Angle` has the units radians, degrees, revolutions, arcminutes, arcseconds and gradians, and the formulas that
take an angle say so in their types:

```csharp
Length radius = Length.FromMeters(2);
Angle turn = Angle.FromDegrees(90);

Length arc = radius * turn;
AngularVelocity rate = turn / Time.FromSeconds(3);

Console.WriteLine(arc);
Console.WriteLine(rate);
Console.WriteLine(Angle.FromArc(arc, radius).ToString(Angle.Units.Degrees));
```

```text
3.14159 m
0.523599 rad/s
90 °
```

A solid angle is a kind in the same way. The quantities that are another quantity over a solid angle are kinds of their
own and are not added to it: a `RadiantIntensity` (W/sr) beside a `Power`, a `Radiance` beside a `PowerPerArea`, a
`Luminance` beside an `Illuminance`, and a `LuminousIntensity` (cd) beside a `LuminousFlux` (lm). The formula between
them carries the steradian:

```csharp
LuminousFlux flux = LuminousIntensity.FromCandelas(100) * SolidAngle.FromSteradians(2);
Console.WriteLine(flux);
```

```text
200 lm
```

## A period and a wavelength

A `Period` is the time of one cycle and a `Wavelength` the length of one wave. Each is a sibling of `Time` and of
`Length`, with a formula of its own: one over a period is a frequency, and a velocity over a wavelength is a frequency
too. A velocity over a plain length is an angular velocity, by v = ω·r.

```csharp
Velocity sound = Velocity.FromMetersPerSecond(340);

Frequency pitch = sound / Wavelength.FromMeters(0.5);
AngularVelocity spin = sound / Length.FromMeters(0.5);
Frequency orbit = 1 / Time.FromMinutes(90).AsPeriod();

Console.WriteLine(pitch);
Console.WriteLine(spin);
Console.WriteLine(orbit);
Console.WriteLine(AngularVelocity.FromPeriod(Period.FromSeconds(2)));
```

```text
680 Hz
680 rad/s
0.000185185 Hz
3.14159 rad/s
```

## Temperatures

A temperature is a point on a scale whose zero is arbitrary in Celsius and Fahrenheit, and a temperature difference is
a distance on that scale. They are two types. A temperature minus a temperature is a difference, a temperature plus or
minus a difference is a temperature, and two temperatures are never added:

```csharp
Temperature morning = Temperature.FromDegreesCelsius(12);
Temperature noon = Temperature.FromDegreesCelsius(25);

TemperatureDifference rise = noon - morning;
Temperature evening = noon - TemperatureDifference.FromKelvins(4);

Console.WriteLine(rise);
Console.WriteLine(rise.ToString(TemperatureDifference.Units.DegreesFahrenheit));
Console.WriteLine(evening.ToString(Temperature.Units.DegreesCelsius));
Console.WriteLine(noon);
```

```text
13 K
23.4 Δ°F
21 °C
298.15 K
```

The units of a difference are written with a Δ: `Δ°C`, `Δ°F`, `Δ°R`. A temperature is held in kelvins, the absolute
scale, which is why its default text is in kelvins.

A temperature cannot be added to a temperature or scaled by a number, because the result would depend on where the
scale has its zero:

```csharp
Temperature a = Temperature.FromDegreesCelsius(20);
Temperature b = Temperature.FromDegreesCelsius(5);

var sum = a + b;      // error CS0019
var twice = a * 2;    // error CS0019
```

The formulas that take an absolute temperature, such as the energy of an entropy, `entropy * temperature`, and the
ideal gas law ([chapter 6](06-formulas-and-constants.md)), take a `Temperature`. A temperature over a temperature is a plain number, the ratio of the
two absolute temperatures. `AsTemperatureDifference()` and `AsTemperature()` relabel between the two, which reads a
temperature as its distance from absolute zero.
