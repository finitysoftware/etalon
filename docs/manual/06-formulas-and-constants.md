# 6. Named formulas and constants

Not every formula can be an operator. A product has no place for a numerical factor, so the half in ½·m·v² cannot be
written as `mass * velocity * velocity`. The operands of a product also have no names, so an operator cannot say that
the length in ρ·l/A is the length of a wire and the area its cross-section. Such a formula is a named static method on
the quantity it gives. This chapter shows them, the dimensionless numbers, and the physical constants.

## Named formulas

A named formula takes its operands as typed parameters, and the name of each parameter says which length or which area
is meant:

```csharp
Energy kinetic = Energy.Kinetic(Mass.FromKilograms(1200), Velocity.FromKilometersPerHour(50));
Resistance wire = Resistance.OfConductor(
    Resistivity.FromOhmMeters(1.68e-8), Length.FromMeters(100), Area.FromSquareMillimeters(1.5));
Pressure gas = Pressure.OfIdealGas(
    AmountOfSubstance.FromMoles(1), Temperature.FromDegreesCelsius(0), Volume.FromLiters(22.4));

Console.WriteLine(kinetic);
Console.WriteLine(wire);
Console.WriteLine(gas.ToString(Pressure.Units.Atmospheres));
```

```text
115741 J
1.12 Ω
1.00062 atm
```

A formula that has a name in physics keeps it: `Energy.Kinetic`, `Pressure.Dynamic`, `Force.BetweenCharges`. The others
are `Of...` for a thing that has the quantity, such as `Energy.OfCapacitor`, and `From...` for a quantity it is
computed from, such as `AngularVelocity.FromPeriod`. A formula that needs a constant of physics has it inside, so the
ideal gas law above holds the molar gas constant and Coulomb's law the permittivity of vacuum.

The compiler still takes any `Length` where a radius is meant. The names of the parameters tell which is expected, and
named arguments make a call read as the formula does:

```csharp
MomentOfInertia inertia = MomentOfInertia.OfPointMass(mass: Mass.FromKilograms(3), radius: Length.FromMeters(0.5));
Console.WriteLine(inertia);
```

```text
0.75 kg·m²
```

## The half that a product loses

Some products compile and are twice what the named formula gives. A capacitance times a voltage is a charge, and a
charge times a voltage is the work that moves the charge through that voltage. What a charged capacitor holds is half
of that, because the voltage grows from zero while it is charged:

```csharp
Capacitance capacitance = Capacitance.FromMicrofarads(100);
Voltage voltage = Voltage.FromVolts(10);

Energy work = capacitance * voltage * voltage;
Energy stored = Energy.OfCapacitor(capacitance, voltage);

Console.WriteLine(work);
Console.WriteLine(stored);
```

```text
0.01 J
0.005 J
```

The same holds for a momentum times a velocity, which is twice the kinetic energy, for a magnetic flux times a current
and for an angular momentum times an angular velocity. The formulas with the half are `Energy.Kinetic`,
`Energy.Rotational`, `Energy.OfCapacitor`, `Energy.OfInductor`, `Energy.OfSpring`, `Energy.OfTorsionSpring`,
`Pressure.Dynamic`, `Length.TravelledFromRest` and `Angle.TurnedFromRest`.

## All named formulas

| Method | Formula |
|---|---|
| `AmountOfSubstance.OfParticles(count)` | n = N/N_A |
| `Angle.FromArc(arc, radius)` | θ = s/r |
| `Angle.TurnedFromRest(angularAcceleration, time)` | θ = ½·α·t² |
| `AngularVelocity.FromPeakCurrent(peakCurrent, peakCharge)` | ω = I₀/q₀ |
| `AngularVelocity.FromPeakFlowRate(peakFlowRate, peakVolume)` | ω = Q₀/V₀ |
| `AngularVelocity.FromPeriod(period)` | ω = 2π/T |
| `AngularWavenumber.FromPhase(phase, distance)` | k = φ/x |
| `AngularWavenumber.FromWavelength(wavelength)` | k = 2π/λ |
| `Capacitance.OfParallelPlates(permittivity, area, separation)` | C = ε·A/d |
| `Conductance.OfConductor(conductivity, length, crossSection)` | G = σ·A/l |
| `Conductivity.OfConductor(conductance, length, crossSection)` | σ = G·l/A |
| `Curvature.FromRadius(radius)` | κ = 1/r |
| `Curvature.OfArc(angle, arc)` | κ = θ/s |
| `DecayConstant.FromHalfLife(halfLife)` | λ = ln 2/T½ |
| `DoseEquivalent.OfRadiation(absorbedDose, weightingFactor)` | H = w·D |
| `DynamicViscosity.OfShearedFluid(stress, velocity, gap)` | η = τ·d/v |
| `Energy.Kinetic(mass, velocity)` | E = ½·m·v² |
| `Energy.OfCapacitor(capacitance, voltage)` | E = ½·C·U² |
| `Energy.OfInductor(inductance, current)` | E = ½·L·I² |
| `Energy.OfSpring(stiffness, deflection)` | E = ½·k·x² |
| `Energy.OfTorsionSpring(stiffness, twist)` | E = ½·κ·θ² |
| `Energy.Rotational(momentOfInertia, angularVelocity)` | E = ½·I·ω² |
| `EnergyDensity.OfElectricField(permittivity, electricField)` | w = ½·ε·E² |
| `EnergyDensity.OfMagneticField(magneticField, magneticFieldStrength)` | w = ½·B·H |
| `Force.BetweenCharges(charge, otherCharge, distance)` | F = q₁·q₂/(4π·ε₀·r²) |
| `Force.OfGravity(mass, otherMass, distance)` | F = G·m₁·m₂/r² |
| `ForcePerLength.OfLineLoad(pressure, width)` | q = p·b |
| `Frequency.OfPulses(current, chargeOfAPulse)` | f = I/q |
| `Frequency.OfPump(flowRate, displacement)` | f = Q/V |
| `HeatTransferCoefficient.OfLayer(thermalConductivity, thickness)` | U = λ/d |
| `Illuminance.FromPointSource(luminousIntensity, distance)` | E = I/d² |
| `Inductance.OfCoil(turns, reluctance)` | L = N²/R |
| `Inductance.OfSolenoid(permeability, turns, crossSection, length)` | L = μ·N²·A/l |
| `Length.TravelledFromRest(acceleration, time)` | s = ½·a·t² |
| `LuminousIntensity.OfPointSource(illuminance, distance)` | I = E·d² |
| `MagneticReluctance.OfCore(length, permeability, crossSection)` | R = l/(μ·A) |
| `MagnetomotiveForce.OfCoil(turns, current)` | F = N·I |
| `MomentOfInertia.OfPointMass(mass, radius)` | I = m·r² |
| `Permeability.OfSolenoid(inductance, turns, crossSection, length)` | μ = L·l/(N²·A) |
| `Permittivity.OfParallelPlates(capacitance, area, separation)` | ε = C·d/A |
| `Power.Conducted(thermalConductivity, area, temperatureDifference, thickness)` | P = λ·A·ΔT/d |
| `Power.Radiated(emissivity, area, temperature)` | P = ε·σ·A·T⁴ |
| `Pressure.Dynamic(density, velocity)` | q = ½·ρ·v² |
| `Pressure.OfIdealGas(amount, temperature, volume)` | p = n·R·T/V |
| `Pressure.Osmotic(concentration, temperature)` | π = c·R·T |
| `RadioactiveActivity.OfNuclei(decayConstant, nuclei)` | A = λ·N |
| `Reactance.OfCapacitor(capacitance, angularVelocity)` | X = 1/(ω·C) |
| `Resistance.OfConductor(resistivity, length, crossSection)` | R = ρ·l/A |
| `Resistivity.OfConductor(resistance, length, crossSection)` | ρ = R·A/l |
| `SolidAngle.FromArea(area, radius)` | Ω = A/r² |
| `Stress.OfShearedFluid(dynamicViscosity, velocity, gap)` | τ = η·v/d |
| `Susceptance.OfInductor(inductance, angularVelocity)` | B = 1/(ω·L) |
| `ThermalResistance.OfWall(thickness, thermalConductivity, area)` | R = d/(λ·A) |
| `TorsionalStiffness.OfShaft(shearModulus, polarMoment, length)` | κ = G·J/l |
| `Wavelength.OfPeakRadiation(temperature)` | λ = b/T |

A parameter that is a plain number, such as `turns`, `emissivity`, `weightingFactor`, `nuclei` and `count`, is a
`double`. The formulas with a temperature take an absolute `Temperature`, except `Power.Conducted`, which takes the
`TemperatureDifference` across the wall.

The reactance of a coil and the susceptance of a capacitor are the operators `inductance * angularVelocity` and
`capacitance * angularVelocity`; only the other two elements need a formula, since their reactance is one over a
product.

## Dimensionless numbers

The numbers of fluid flow and heat transfer are formulas whose units cancel. They are in `DimensionlessNumbers` and
return a `double`: `Reynolds` (ρ·v·L/η), `Prandtl` (c·η/λ), `Nusselt` and `Biot` (both h·L/λ, with the conductivity of
the fluid or of the solid), and `Weber` (ρ·v²·L/σ).

```csharp
double reynolds = DimensionlessNumbers.Reynolds(
    density: Density.FromKilogramsPerCubicMeter(998),
    velocity: Velocity.FromMetersPerSecond(2),
    length: Length.FromMillimeters(25),
    dynamicViscosity: DynamicViscosity.FromPascalSeconds(0.001));

Console.WriteLine(reynolds.ToString("F0"));
```

```text
49900
```

## Physical constants

`PhysicalConstants` holds 24 constants of physics, in SI units. Each is the typed quantity it is, so it takes part in
the operators as any quantity does; a constant whose units no quantity has is a `double`. The defining constants of
the SI are exact, and the measured ones are the values of CODATA 2022.

```csharp
Energy photon = PhysicalConstants.PlanckConstant * Frequency.FromTerahertz(540);
Force weight = Mass.FromKilograms(75) * PhysicalConstants.StandardGravity;
Time lightFromTheSun = Length.FromAstronomicalUnits(1) / PhysicalConstants.SpeedOfLight;

Console.WriteLine(photon.ToString(Energy.Units.Electronvolts));
Console.WriteLine(weight);
Console.WriteLine(lightFromTheSun.ToString(Time.Units.Minutes));
```

```text
2.23326 eV
735.499 N
8.31675 min
```

| Constant | Type | Value |
|---|---|---|
| `SpeedOfLight` | `Velocity` | c = 299 792 458 m/s, exact |
| `PlanckConstant` | `PhysicalAction` | h = 6.626 070 15 × 10⁻³⁴ J·s, exact |
| `ReducedPlanckConstant` | `AngularMomentum` | ħ = h/2π = 1.054 571 817… × 10⁻³⁴ J·s, exact |
| `ElementaryCharge` | `Charge` | e = 1.602 176 634 × 10⁻¹⁹ C, exact |
| `BoltzmannConstant` | `Entropy` | k = 1.380 649 × 10⁻²³ J/K, exact |
| `AvogadroConstant` | `double` | 6.022 140 76 × 10²³ per mole, exact |
| `LuminousEfficacyAt540Terahertz` | `LuminousEfficacy` | K_cd = 683 lm/W, exact |
| `MolarGasConstant` | `MolarEntropy` | R = 8.314 462 618… J/(mol·K), exact |
| `FaradayConstant` | `MolarCharge` | F = 96 485.332 12… C/mol, exact |
| `MagneticFluxQuantum` | `MagneticFlux` | Φ₀ = h/2e = 2.067 833 848… × 10⁻¹⁵ Wb, exact |
| `StefanBoltzmannConstant` | `double` | σ = 5.670 374 419… × 10⁻⁸ W/(m²·K⁴), exact |
| `WienConstant` | `double` | b = 2.897 771 955… × 10⁻³ m·K, exact |
| `StandardGravity` | `Acceleration` | 9.806 65 m/s², exact by agreement |
| `StandardAtmosphere` | `Pressure` | 101 325 Pa, exact by agreement |
| `ElectronMass` | `Mass` | 9.109 383 7139 × 10⁻³¹ kg |
| `ProtonMass` | `Mass` | 1.672 621 925 95 × 10⁻²⁷ kg |
| `NeutronMass` | `Mass` | 1.674 927 500 56 × 10⁻²⁷ kg |
| `AtomicMassConstant` | `Mass` | 1.660 539 068 92 × 10⁻²⁷ kg |
| `BohrRadius` | `Length` | a₀ = 5.291 772 105 44 × 10⁻¹¹ m |
| `RydbergConstant` | `Wavenumber` | R∞ = 10 973 731.568 157 m⁻¹ |
| `VacuumImpedance` | `Resistance` | Z₀ = μ₀·c = 376.730 313 412 Ω |
| `GravitationalConstant` | `double` | G = 6.674 30 × 10⁻¹¹ m³/(kg·s²) |
| `VacuumPermittivity` | `Permittivity` | ε₀ = 8.854 187 8188 × 10⁻¹² F/m |
| `VacuumPermeability` | `Permeability` | μ₀ = 1.256 637 061 27 × 10⁻⁶ H/m |

The constants without "exact" are measured, with the values of CODATA 2022.
