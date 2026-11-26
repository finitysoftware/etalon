# 2. Quantities and units

A quantity in Etalon holds one number, its value in SI units, and its type says which quantity it is. This chapter
shows how a quantity is made from a number in any of its units, how it is read back, which SI prefixes and other units
exist, and where reading a value back can change its last digit. At the end is a table of every quantity with its
units.

## Making a quantity

Each quantity has a static factory method for each of its units, named `From` followed by the name of the unit in the
plural: `Length.FromFeet`, `Mass.FromPounds`, `Pressure.FromPsi`. The method converts the number to SI units once, and
the quantity keeps only that value.

```csharp
Length span = Length.FromFeet(20);
Length gap = Length.FromMillimeters(1.5);
Mass load = Mass.FromPounds(500);
Pressure tire = Pressure.FromPsi(32);

Console.WriteLine(span);
Console.WriteLine(gap);
Console.WriteLine(load);
Console.WriteLine(tire);
```

```text
6.096 m
0.0015 m
226.796 kg
220632 Pa
```

`FromSI` takes a number that is already in SI units, and `Zero` is the quantity with the value zero. A quantity is a
struct, so its default value is zero as well, and a field or an array of quantities starts at zero.

```csharp
Console.WriteLine(Length.FromSI(2.5));
Console.WriteLine(Length.Zero);
Console.WriteLine(default(Force));
```

```text
2.5 m
0 m
0 N
```

`new Length()` is the zero value as well; no constructor takes a value. A quantity is made through a factory method, a unit ([chapter 3](03-units-as-values.md)), an operator
([chapter 4](04-operators.md)), a named formula ([chapter 6](06-formulas-and-constants.md)) or by parsing text ([chapter 7](07-text.md)).

## Reading a quantity back

For each factory method there is a property of the same unit without `From`, which gives the value in that unit as a
`double`. `Value` is the value in SI units, the number the quantity actually holds.

```csharp
Length span = Length.FromFeet(20);

Console.WriteLine(span.Meters);
Console.WriteLine(span.Inches);
Console.WriteLine(span.Value);
```

```text
6.096
240
6.096
```

## SI prefixes

Where the SI unit of a quantity begins with a unit that takes a prefix, every one of the 24 SI prefixes is there, from
quecto (10⁻³⁰) to quetta (10³⁰): quecto, ronto, yocto, zepto, atto, femto, pico, nano, micro, milli, centi, deci, deca,
hecto, kilo, mega, giga, tera, peta, exa, zetta, yotta, ronna and quetta. The prefix goes on the first unit of the
name, so a velocity has `FromKilometersPerSecond` and a mass, whose SI unit is the kilogram, is prefixed on the gram.

```csharp
Console.WriteLine(Length.FromMicrometers(5));
Console.WriteLine(Velocity.FromKilometersPerSecond(7.8));
Console.WriteLine(Mass.FromMilligrams(250));
Console.WriteLine(Frequency.FromGigahertz(2.4).Megahertz);
Console.WriteLine(Capacitance.FromPicofarads(22).Value);
```

```text
5E-06 m
7800 m/s
0.00025 kg
2400
2.2E-11
```

A prefix below one divides by the power of ten above one, because a `double` holds 1000 exactly and 0.001 only
approximately. So `Length.FromMicrometers(5)` is exactly the double nearest to 5 µm.

The units of an area, a volume and a few other quantities are a square, a cube or one over a unit, and a prefix on
them would mean something else than it says: a square kilometer is a million square meters, not a thousand. These
quantities have a fixed list instead, such as `SquareMillimeters`, `SquareKilometers`, `Liters` and `Milliliters`. The
table at the end of this chapter shows which quantities take every prefix.

## Other units

Besides the SI units, many quantities have the units of US, imperial and older metric practice: feet and miles, pounds
and slugs, psi and inches of mercury, British thermal units and horsepower, gallons and barrels. They are named in the
same way and are used in exactly the same way as the SI units.

```csharp
Console.WriteLine(Torque.FromPoundForceFeet(100).NewtonMeters);
Console.WriteLine(Power.FromHorsepower(1).Watts);
Console.WriteLine(Volume.FromUSGallons(1).Liters);
Console.WriteLine(Temperature.FromDegreesFahrenheit(98.6).DegreesCelsius);
```

```text
135.58179483314004
745.6998715822702
3.7854117840000003
37
```

The gallon comes back as 3.7854117840000003 liters and not as 3.785411784, because the volume is held in cubic meters
and the conversion to liters rounds once more; [The value is held in SI units](#the-value-is-held-in-si-units) says why.

A unit's factor is the one that defines it, to the last digit a `double` holds: a horsepower is 550 foot-pounds-force per
second, and a US gallon is 231 cubic inches. A few names need a word about which unit they are:

- `Calories` is the thermochemical calorie, 4.184 J, and `InternationalTableCalories` the calorie of the International
  Table, 4.1868 J.
- `Horsepower` is the mechanical horsepower (hp), `MetricHorsepower` the metric one (PS) and `ElectricalHorsepower`
  the electrical one of 746 W, written hp(E).
- `USGallons` and `ImperialGallons` are the two gallons, and `OilBarrels` the barrel of 42 US gallons.
- `Psi` and `Ksi` are pounds-force and kilopounds-force per square inch, and `Kips` a thousand pounds-force.

## The value is held in SI units

A quantity remembers its value in SI units and not the unit it was made in. Reading it back in that unit computes the
number again, and the two conversions can change the last bit of a `double`:

```csharp
Length board = Length.FromFeet(1.7);

Console.WriteLine(board.Feet);
Console.WriteLine(board.Feet == 1.7);
Console.WriteLine(board.ToString(Length.Units.Feet));
```

```text
1.7000000000000002
False
1.7 ft
```

The text of a quantity keeps six significant digits, which hides the difference. A program that compares what a user
typed with what it reads back should compare with a tolerance; [chapter 10](10-pitfalls-and-limits.md) shows how.

## Symbols and formulas

`Symbol` is the symbol of the SI unit of a quantity type, and `UnitSymbol` is the same symbol on a value. `BaseFormula`
writes the SI unit in the base units.

```csharp
Force force = Force.FromNewtons(1);

Console.WriteLine(Force.Symbol);
Console.WriteLine(force.UnitSymbol);
Console.WriteLine(force.BaseFormula);
Console.WriteLine(Voltage.FromVolts(1).BaseFormula);
```

```text
N
N
kg·m·s⁻²
kg·m²·s⁻³·A⁻¹
```

## All quantities

The table lists all 118 quantities. **Every SI prefix on** names the unit that takes all 24 prefixes, where there is
one; **Units** lists every other unit, each with the name of its property and its symbol. A factory method is the name
of the unit after `From`, and the unit itself is in `<Quantity>.Units` ([chapter 3](03-units-as-values.md)).

| Quantity | SI unit | Every SI prefix on | Units |
|---|---|---|---|
| `AbsorbedDose` | Gy | `Grays` | `Grays` (Gy), `Rads` (rad) |
| `AbsorbedDoseRate` | Gy/s | `GraysPerSecond` | `GraysPerSecond` (Gy/s), `GraysPerHour` (Gy/h) |
| `Acceleration` | m/s² | `MetersPerSecondSquared` | `MetersPerSecondSquared` (m/s²), `StandardGravity` (g), `FeetPerSecondSquared` (ft/s²) |
| `AmountOfSubstance` | mol | `Moles` | `Moles` (mol) |
| `Angle` | rad | `Radians` | `Radians` (rad), `Degrees` (°), `Revolutions` (rev), `Arcminutes` (′), `Arcseconds` (″), `Gradians` (gon) |
| `AngularAcceleration` | rad/s² | `RadiansPerSecondSquared` | `RadiansPerSecondSquared` (rad/s²) |
| `AngularMomentum` | N·m·s | `NewtonMeterSeconds` | `NewtonMeterSeconds` (N·m·s) |
| `AngularVelocity` | rad/s | `RadiansPerSecond` | `RadiansPerSecond` (rad/s), `RevolutionsPerMinute` (rpm), `DegreesPerSecond` (°/s) |
| `AngularWavenumber` | rad/m | `RadiansPerMeter` | `RadiansPerMeter` (rad/m) |
| `Area` | m² | - | `SquareMeters` (m²), `SquareFeet` (ft²), `SquareInches` (in²), `SquareYards` (yd²), `SquareMiles` (mi²), `Acres` (ac), `Hectares` (ha), `SquareKilometers` (km²), `SquareCentimeters` (cm²), `SquareMillimeters` (mm²), `Barns` (b) |
| `AreaDensity` | kg/m² | `GramsPerSquareMeter` | `GramsPerSquareMeter` (g/m²) |
| `BulkModulus` | Pa | `Pascals` | `Pascals` (Pa), `Psi` (psi), `Ksi` (ksi) |
| `Capacitance` | F | `Farads` | `Farads` (F) |
| `Charge` | C | `Coulombs` | `Coulombs` (C), `AmpereHours` (A·h), `MilliampereHours` (mA·h) |
| `ChargeDensity` | C/m³ | `CoulombsPerCubicMeter` | `CoulombsPerCubicMeter` (C/m³) |
| `Conductance` | S | `Siemens` | `Siemens` (S) |
| `Conductivity` | S/m | `SiemensPerMeter` | `SiemensPerMeter` (S/m), `MicrosiemensPerCentimeter` (μS/cm) |
| `CurrentChangeRate` | A/s | `AmperesPerSecond` | `AmperesPerSecond` (A/s), `AmperesPerMicrosecond` (A/μs) |
| `CurrentDensity` | A/m² | `AmperesPerSquareMeter` | `AmperesPerSquareMeter` (A/m²), `AmperesPerSquareMillimeter` (A/mm²) |
| `Curvature` | m⁻¹ | - | `ReciprocalMeters` (m⁻¹) |
| `DampingCoefficient` | N·s/m | `NewtonSecondsPerMeter` | `NewtonSecondsPerMeter` (N·s/m) |
| `DecayConstant` | s⁻¹ | - | `ReciprocalSeconds` (s⁻¹) |
| `Density` | kg/m³ | `GramsPerCubicMeter` | `GramsPerCubicMeter` (g/m³), `GramsPerCubicCentimeter` (g/cm³), `GramsPerLiter` (g/L), `MilligramsPerLiter` (mg/L), `PoundsPerCubicFoot` (lb/ft³) |
| `DoseEquivalent` | Sv | `Sieverts` | `Sieverts` (Sv), `Rems` (rem) |
| `DoseEquivalentRate` | Sv/s | `SievertsPerSecond` | `SievertsPerSecond` (Sv/s), `SievertsPerHour` (Sv/h), `MicrosievertsPerHour` (μSv/h) |
| `DynamicViscosity` | Pa·s | `PascalSeconds` | `PascalSeconds` (Pa·s), `Poise` (P), `Centipoise` (cP) |
| `ElectricCurrent` | A | `Amperes` | `Amperes` (A) |
| `ElectricDipoleMoment` | C·m | `CoulombMeters` | `CoulombMeters` (C·m) |
| `ElectricDisplacement` | C/m² | `CoulombsPerSquareMeter` | `CoulombsPerSquareMeter` (C/m²) |
| `ElectricField` | V/m | `VoltsPerMeter` | `VoltsPerMeter` (V/m), `KilovoltsPerMillimeter` (kV/mm) |
| `ElectricFlux` | V·m | `VoltMeters` | `VoltMeters` (V·m) |
| `Energy` | J | `Joules` | `Joules` (J), `Calories` (cal), `InternationalTableCalories` (cal(IT)), `Kilocalories` (kcal), `WattHours` (W·h), `KilowattHours` (kW·h), `BritishThermalUnits` (BTU), `Electronvolts` (eV), `Ergs` (erg), `FootPoundsForce` (ft·lbf) |
| `EnergyDensity` | J/m³ | `JoulesPerCubicMeter` | `JoulesPerCubicMeter` (J/m³) |
| `Entropy` | J/K | `JoulesPerKelvin` | `JoulesPerKelvin` (J/K) |
| `Force` | N | `Newtons` | `Newtons` (N), `PoundsForce` (lbf), `KilogramsForce` (kgf), `Dynes` (dyn), `Kips` (kip) |
| `ForcePerLength` | N/m | `NewtonsPerMeter` | `NewtonsPerMeter` (N/m) |
| `Frequency` | Hz | `Hertz` | `Hertz` (Hz), `RevolutionsPerMinute` (rpm) |
| `FrequencyDrift` | Hz/s | `HertzPerSecond` | `HertzPerSecond` (Hz/s) |
| `Heat` | J | `Joules` | `Joules` (J), `Calories` (cal), `InternationalTableCalories` (cal(IT)), `Kilocalories` (kcal), `WattHours` (W·h), `KilowattHours` (kW·h), `BritishThermalUnits` (BTU), `Electronvolts` (eV), `Ergs` (erg), `FootPoundsForce` (ft·lbf) |
| `HeatCapacity` | J/K | `JoulesPerKelvin` | `JoulesPerKelvin` (J/K) |
| `HeatTransferCoefficient` | W/(m²·K) | `WattsPerSquareMeterKelvin` | `WattsPerSquareMeterKelvin` (W/(m²·K)), `BritishThermalUnitsPerHourSquareFootDegreeFahrenheit` (BTU/(h·ft²·°F)) |
| `Illuminance` | lx | `Lux` | `Lux` (lx), `FootCandles` (fc) |
| `Inductance` | H | `Henries` | `Henries` (H) |
| `Jerk` | m/s³ | `MetersPerSecondCubed` | `MetersPerSecondCubed` (m/s³) |
| `KinematicViscosity` | m²/s | - | `SquareMetersPerSecond` (m²/s), `Stokes` (St), `Centistokes` (cSt) |
| `Length` | m | `Meters` | `Meters` (m), `Miles` (mi), `Yards` (yd), `Feet` (ft), `Inches` (in), `NauticalMiles` (nmi), `AstronomicalUnits` (au), `Mils` (mil), `LightYears` (ly), `Parsecs` (pc), `Angstroms` (Å) |
| `LinearChargeDensity` | C/m | `CoulombsPerMeter` | `CoulombsPerMeter` (C/m) |
| `LinearMassDensity` | kg/m | `GramsPerMeter` | `GramsPerMeter` (g/m) |
| `Luminance` | cd/m² | `CandelasPerSquareMeter` | `CandelasPerSquareMeter` (cd/m²) |
| `LuminousEfficacy` | lm/W | `LumensPerWatt` | `LumensPerWatt` (lm/W) |
| `LuminousFlux` | lm | `Lumens` | `Lumens` (lm) |
| `LuminousIntensity` | cd | `Candelas` | `Candelas` (cd) |
| `MagneticDipoleMoment` | A·m² | `AmpereSquareMeters` | `AmpereSquareMeters` (A·m²) |
| `MagneticField` | T | `Teslas` | `Teslas` (T), `Gauss` (G) |
| `MagneticFieldStrength` | A/m | `AmperesPerMeter` | `AmperesPerMeter` (A/m), `Oersteds` (Oe) |
| `MagneticFlux` | Wb | `Webers` | `Webers` (Wb) |
| `MagneticReluctance` | A/Wb | `AmperesPerWeber` | `AmperesPerWeber` (A/Wb) |
| `MagnetomotiveForce` | A | `Amperes` | `Amperes` (A) |
| `Mass` | kg | `Grams` | `Grams` (g), `Pounds` (lb), `Ounces` (oz), `Tonnes` (t), `Stones` (st), `Grains` (gr), `Slugs` (slug), `ShortTons` (sh tn), `LongTons` (long tn), `Daltons` (Da) |
| `MassFlowRate` | kg/s | `GramsPerSecond` | `GramsPerSecond` (g/s), `KilogramsPerHour` (kg/h), `TonnesPerHour` (t/h), `PoundsPerHour` (lb/h) |
| `MolarCharge` | C/mol | `CoulombsPerMole` | `CoulombsPerMole` (C/mol) |
| `MolarConcentration` | mol/m³ | `MolesPerCubicMeter` | `MolesPerCubicMeter` (mol/m³), `MolesPerLiter` (mol/L) |
| `MolarEnergy` | J/mol | `JoulesPerMole` | `JoulesPerMole` (J/mol) |
| `MolarEntropy` | J/(mol·K) | `JoulesPerMoleKelvin` | `JoulesPerMoleKelvin` (J/(mol·K)) |
| `MolarHeatCapacity` | J/(mol·K) | `JoulesPerMoleKelvin` | `JoulesPerMoleKelvin` (J/(mol·K)) |
| `MolarMass` | kg/mol | `GramsPerMole` | `GramsPerMole` (g/mol) |
| `MolarVolume` | m³/mol | - | `CubicMetersPerMole` (m³/mol), `LitersPerMole` (L/mol) |
| `MomentOfInertia` | kg·m² | `GramSquareMeters` | `GramSquareMeters` (g·m²) |
| `Momentum` | N·s | `NewtonSeconds` | `NewtonSeconds` (N·s) |
| `Period` | s | `Seconds` | `Seconds` (s), `Minutes` (min), `Hours` (h), `Days` (d), `Weeks` (wk), `Years` (yr) |
| `Permeability` | H/m | `HenriesPerMeter` | `HenriesPerMeter` (H/m) |
| `Permittivity` | F/m | `FaradsPerMeter` | `FaradsPerMeter` (F/m) |
| `PhysicalAction` | J·s | `JouleSeconds` | `JouleSeconds` (J·s) |
| `Power` | W | `Watts` | `Watts` (W), `Horsepower` (hp), `MetricHorsepower` (PS), `ElectricalHorsepower` (hp(E)), `BritishThermalUnitsPerHour` (BTU/h) |
| `PowerDensity` | W/m³ | `WattsPerCubicMeter` | `WattsPerCubicMeter` (W/m³) |
| `PowerPerArea` | W/m² | `WattsPerSquareMeter` | `WattsPerSquareMeter` (W/m²) |
| `Pressure` | Pa | `Pascals` | `Pascals` (Pa), `Bars` (bar), `Millibars` (mbar), `Atmospheres` (atm), `Psi` (psi), `Ksi` (ksi), `Torr` (Torr), `MillimetersOfMercury` (mmHg), `InchesOfMercury` (inHg), `InchesOfWater` (inH₂O), `KilogramsForcePerSquareCentimeter` (kgf/cm²) |
| `Radiance` | W/(m²·sr) | `WattsPerSquareMeterSteradian` | `WattsPerSquareMeterSteradian` (W/(m²·sr)) |
| `RadiantExposure` | J/m² | `JoulesPerSquareMeter` | `JoulesPerSquareMeter` (J/m²), `KilowattHoursPerSquareMeter` (kW·h/m²) |
| `RadiantIntensity` | W/sr | `WattsPerSteradian` | `WattsPerSteradian` (W/sr) |
| `RadioactiveActivity` | Bq | `Becquerels` | `Becquerels` (Bq), `Curies` (Ci) |
| `Ratio` | none | - | `DecimalFractions`, `Percent` (%), `PartsPerMillion` (ppm), `PartsPerBillion` (ppb) |
| `Reactance` | Ω | `Ohms` | `Ohms` (Ω) |
| `Resistance` | Ω | `Ohms` | `Ohms` (Ω) |
| `Resistivity` | Ω·m | `OhmMeters` | `OhmMeters` (Ω·m), `OhmCentimeters` (Ω·cm), `OhmSquareMillimetersPerMeter` (Ω·mm²/m) |
| `SecondMomentOfArea` | m⁴ | - | `MetersToTheFourth` (m⁴), `CentimetersToTheFourth` (cm⁴), `MillimetersToTheFourth` (mm⁴) |
| `SectionModulus` | m³ | - | `CubicMeters` (m³), `CubicCentimeters` (cm³), `CubicMillimeters` (mm³) |
| `ShearModulus` | Pa | `Pascals` | `Pascals` (Pa), `Psi` (psi), `Ksi` (ksi) |
| `SolidAngle` | sr | `Steradians` | `Steradians` (sr) |
| `SpecificEnergy` | J/kg | `JoulesPerKilogram` | `JoulesPerKilogram` (J/kg), `WattHoursPerKilogram` (W·h/kg) |
| `SpecificHeatCapacity` | J/(kg·K) | `JoulesPerKilogramKelvin` | `JoulesPerKilogramKelvin` (J/(kg·K)), `BritishThermalUnitsPerPoundDegreeFahrenheit` (BTU/(lb·°F)) |
| `SpecificPower` | W/kg | `WattsPerKilogram` | `WattsPerKilogram` (W/kg) |
| `SpecificVolume` | m³/kg | - | `CubicMetersPerKilogram` (m³/kg) |
| `SpecificWeight` | N/m³ | `NewtonsPerCubicMeter` | `NewtonsPerCubicMeter` (N/m³) |
| `Stress` | Pa | `Pascals` | `Pascals` (Pa), `Psi` (psi), `Ksi` (ksi) |
| `Susceptance` | S | `Siemens` | `Siemens` (S) |
| `Temperature` | K | `Kelvins` | `Kelvins` (K), `DegreesCelsius` (°C), `DegreesFahrenheit` (°F), `DegreesRankine` (°R) |
| `TemperatureChangeRate` | K/s | `KelvinsPerSecond` | `KelvinsPerSecond` (K/s), `KelvinsPerMinute` (K/min) |
| `TemperatureDifference` | K | `Kelvins` | `Kelvins` (K), `DegreesCelsius` (Δ°C), `DegreesFahrenheit` (Δ°F), `DegreesRankine` (Δ°R) |
| `TemperatureGradient` | K/m | `KelvinsPerMeter` | `KelvinsPerMeter` (K/m) |
| `ThermalConductance` | W/K | `WattsPerKelvin` | `WattsPerKelvin` (W/K) |
| `ThermalConductivity` | W/(m·K) | `WattsPerMeterKelvin` | `WattsPerMeterKelvin` (W/(m·K)), `BritishThermalUnitsPerHourFootDegreeFahrenheit` (BTU/(h·ft·°F)) |
| `ThermalDiffusivity` | m²/s | - | `SquareMetersPerSecond` (m²/s), `SquareMillimetersPerSecond` (mm²/s) |
| `ThermalExpansionCoefficient` | K⁻¹ | - | `ReciprocalKelvins` (K⁻¹) |
| `ThermalResistance` | K/W | `KelvinsPerWatt` | `KelvinsPerWatt` (K/W) |
| `Time` | s | `Seconds` | `Seconds` (s), `Minutes` (min), `Hours` (h), `Days` (d), `Weeks` (wk), `Years` (yr) |
| `Torque` | N·m | `NewtonMeters` | `NewtonMeters` (N·m), `PoundForceFeet` (lbf·ft), `PoundForceInches` (lbf·in), `KilogramForceMeters` (kgf·m) |
| `TorsionalStiffness` | N·m/rad | `NewtonMetersPerRadian` | `NewtonMetersPerRadian` (N·m/rad), `NewtonMetersPerDegree` (N·m/°) |
| `Velocity` | m/s | `MetersPerSecond` | `MetersPerSecond` (m/s), `KilometersPerHour` (km/h), `MilesPerHour` (mph), `Knots` (kn), `FeetPerSecond` (ft/s), `FeetPerMinute` (ft/min) |
| `Voltage` | V | `Volts` | `Volts` (V) |
| `VoltageChangeRate` | V/s | `VoltsPerSecond` | `VoltsPerSecond` (V/s), `VoltsPerMicrosecond` (V/μs) |
| `Volume` | m³ | - | `CubicMeters` (m³), `Liters` (L), `Milliliters` (mL), `USGallons` (gal), `ImperialGallons` (imp gal), `CubicFeet` (ft³), `CubicInches` (in³), `CubicCentimeters` (cm³), `CubicMillimeters` (mm³), `OilBarrels` (bbl), `USFluidOunces` (fl oz) |
| `VolumeFlowRate` | m³/s | - | `CubicMetersPerSecond` (m³/s), `LitersPerSecond` (L/s), `LitersPerMinute` (L/min), `CubicMetersPerHour` (m³/h), `USGallonsPerMinute` (gal/min), `CubicFeetPerMinute` (ft³/min) |
| `VolumetricHeatCapacity` | J/(m³·K) | `JoulesPerCubicMeterKelvin` | `JoulesPerCubicMeterKelvin` (J/(m³·K)) |
| `Wavelength` | m | `Meters` | `Meters` (m), `Angstroms` (Å) |
| `Wavenumber` | m⁻¹ | - | `ReciprocalMeters` (m⁻¹), `ReciprocalCentimeters` (cm⁻¹) |
| `Work` | J | `Joules` | `Joules` (J), `Calories` (cal), `InternationalTableCalories` (cal(IT)), `Kilocalories` (kcal), `WattHours` (W·h), `KilowattHours` (kW·h), `BritishThermalUnits` (BTU), `Electronvolts` (eV), `Ergs` (erg), `FootPoundsForce` (ft·lbf) |
| `YoungModulus` | Pa | `Pascals` | `Pascals` (Pa), `Psi` (psi), `Ksi` (ksi) |
