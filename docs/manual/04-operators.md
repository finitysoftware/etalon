# 4. Operators

The operators of Etalon follow physics. A quantity can be added to a quantity of its own type, scaled by a number, and
multiplied or divided by another quantity where a formula of physics says what the result is. This chapter goes
through each kind of operator and then through what does not compile, and why.

## Sums and differences

Two quantities of the same type add and subtract, whatever units they were made in, since both are held in SI units.
A quantity can also be negated.

```csharp
Length total = Length.FromMeters(1) + Length.FromFeet(1);
Length left = Length.FromMeters(5) - Length.FromCentimeters(30);

Console.WriteLine(total);
Console.WriteLine(left);
Console.WriteLine(-left);
```

```text
1.3048 m
4.7 m
-4.7 m
```

## Scaling by a number

A quantity times or over a number stays the quantity it was. A quantity over a quantity of the same type is a plain
`double`, the ratio of the two. The one exception is a length over a length, which is a `Ratio` (see below).

```csharp
Length side = Length.FromMeters(5);
Voltage supply = Voltage.FromVolts(10);

Console.WriteLine(side * 3);
Console.WriteLine(2 * side);
Console.WriteLine(side / 2);
Console.WriteLine(supply / Voltage.FromVolts(4));
```

```text
15 m
10 m
2.5 m
2.5
```

`Ratio` is the quantity of a fraction: a strain, a slope, an efficiency. Besides `DecimalFractions`, the plain fraction, it has
the units `Percent`, `PartsPerMillion` and `PartsPerBillion`, and it scales whatever a number scales, leaving the quantity what it was:

```csharp
Ratio slope = Ratio.FromPercent(8);
Length run = Length.FromMeters(250);
Length rise = run * slope;

Console.WriteLine(rise);
Console.WriteLine(slope);
Console.WriteLine(slope.ToString(Ratio.Units.Percent));
Console.WriteLine(rise / run);
```

```text
20 m
0.08
8 %
0.08
```

A ratio has no unit symbol, so its default text is the bare number. Where a formula of physics says otherwise, a ratio
does not just scale: a Young modulus times a strain is a `Stress`.

## Products and quotients

An operator between two quantities exists only where a relation of physics gives it. Each relation, such as
`Force = Mass × Acceleration`, is stated once in the definitions of the library, and it gives the product in both orders
and both quotients:

```csharp
Mass mass = Mass.FromKilograms(1200);
Acceleration acceleration = Acceleration.FromMetersPerSecondSquared(2.5);

Force force = mass * acceleration;
Force same = acceleration * mass;
Acceleration back = force / mass;
Mass massBack = force / acceleration;

Console.WriteLine(force);
Console.WriteLine(same);
Console.WriteLine(back);
Console.WriteLine(massBack);
```

```text
3000 N
3000 N
2.5 m/s²
1200 kg
```

There are relations for mechanics, rotation, electricity, magnetism, hydraulics, heat, light, waves, radiation and
chemistry. Many formulas a textbook writes with these letters work as they are written:

```csharp
ElectricCurrent current = Voltage.FromVolts(12) / Resistance.FromOhms(4);
Power power = Pressure.FromBars(200) * VolumeFlowRate.FromLitersPerMinute(30);
Work work = Force.FromNewtons(50) * Length.FromMeters(4);
Velocity wave = Wavelength.FromMeters(0.5) * Frequency.FromHertz(680);
Momentum momentum = Mass.FromKilograms(2) * Velocity.FromMetersPerSecond(3);
Charge charge = ElectricCurrent.FromAmperes(2) * Time.FromMinutes(5);

Console.WriteLine(current);
Console.WriteLine(power);
Console.WriteLine(work);
Console.WriteLine(wave);
Console.WriteLine(momentum);
Console.WriteLine(charge);
```

```text
3 A
10000 W
200 J
340 m/s
6 N·s
600 C
```

A force times a length is a `Work`, which is the energy of a force along a path; [chapter 5](05-shared-units.md) shows how it becomes an
`Energy` or a `Torque`.

## Formulas of three factors

A formula of three factors compiles when its intermediate product is a quantity of its own. The force on a wire in a
magnetic field, F = B·I·l, compiles through the force on each meter of the wire, `current * magneticField`, which is a
`ForcePerLength`:

```csharp
MagneticField field = MagneticField.FromTeslas(0.5);
ElectricCurrent current = ElectricCurrent.FromAmperes(10);
Length wire = Length.FromMeters(0.2);

ForcePerLength perMeter = current * field;
Force force = perMeter * wire;

Console.WriteLine(perMeter);
Console.WriteLine(force);
```

```text
5 N/m
1 N
```

Where no quantity stands for the intermediate product, the formula does not compile in any order. It is then a named
formula ([chapter 6](06-formulas-and-constants.md)), or it is written on the SI values.

## Powers, roots and reciprocals

Where a formula gives them, a quantity has `Pow2()`, `Pow3()` and `Sqrt()`: a length squared is an area and cubed a
volume, the root of an area is a length, and the square of a velocity is a specific energy.

```csharp
Console.WriteLine(Length.FromMeters(3).Pow2());
Console.WriteLine(Length.FromMeters(2).Pow3());
Console.WriteLine(Area.FromSquareMeters(16).Sqrt());
Console.WriteLine(Velocity.FromMetersPerSecond(3).Pow2());
```

```text
9 m²
8 m³
4 m
9 J/kg
```

A number over a quantity is an operator only where its reciprocal is a quantity of its own: one over a period is a
frequency and one over a frequency a period, and the same holds between a resistance and a conductance, a resistivity
and a conductivity, a wavelength and a wavenumber, and a thermal resistance and a thermal conductance. One over a
curvature is the radius it bends with, a `Length`.

```csharp
Console.WriteLine(1 / Period.FromMilliseconds(20));
Console.WriteLine(1 / Frequency.FromHertz(50));
Console.WriteLine(1 / Resistance.FromKiloohms(2));
Console.WriteLine(1 / Curvature.FromReciprocalMeters(0.25));
```

```text
50 Hz
0.02 s
0.0005 S
4 m
```

## Comparisons

Two quantities of the same type compare with `==`, `!=`, `<`, `>`, `<=` and `>=`, and a quantity implements
`IComparable<T>`, so a list of them sorts. `Min`, `Max` and `Abs` are there as well.

```csharp
List<Length> lengths = [Length.FromFeet(3), Length.FromMeters(1), Length.FromInches(30)];
lengths.Sort();

Console.WriteLine(string.Join(", ", lengths));
Console.WriteLine(Length.FromMeters(1) > Length.FromFeet(3));
Console.WriteLine(Length.Max(Length.FromMeters(1), Length.FromFeet(3)));
Console.WriteLine(Length.FromMeters(-2).Abs());
```

```text
0.762 m, 0.9144 m, 1 m
True
1 m
2 m
```

`==` compares the two doubles exactly, and a value made in another unit may differ in its last bit. [Chapter 10](10-pitfalls-and-limits.md) shows
`ApproximatelyEquals` for the comparisons where that matters.

## What does not compile, and why

Every example in this section is refused by the compiler. Each error is one of two: `CS0019`, an operator that does
not exist for these types, or `CS0029`, a result that is another quantity than the type it is assigned to.

**Two different quantities are not added.** A force and a velocity have different units, and an energy and a torque
have the same units but are different quantities:

```csharp
var sum = Force.FromNewtons(10) + Velocity.FromMetersPerSecond(2);  // error CS0019
var mixed = Energy.FromJoules(5) + Torque.FromNewtonMeters(1);     // error CS0019
```

**A result is the quantity physics says it is.** A mass times a velocity is a momentum, and a torque is not an energy:

```csharp
Force force = Mass.FromKilograms(2) * Velocity.FromMetersPerSecond(3);  // error CS0029
Energy energy = Torque.FromNewtonMeters(5);                              // error CS0029
```

**Matching units are not enough.** A product exists only where a formula is stated, and units alone do not say which
quantity a product is. An acceleration times a dynamic viscosity has the units of a power per area, and no formula of
physics stands behind it. A mass times an area has the units of a moment of inertia, but the area in I = m·r² is the
square of a distance from the axis, so the moment of inertia of a point mass is the named formula
`MomentOfInertia.OfPointMass(mass, radius)`:

```csharp
var nonsense = Acceleration.FromMetersPerSecondSquared(1) * DynamicViscosity.FromPascalSeconds(1);  // error CS0019
var inertia = Mass.FromKilograms(1) * Area.FromSquareMeters(1);                                     // error CS0019
```

**A number over a time is no frequency.** A time does not say whether it is a period or a time constant: one over a
period is a frequency, and one over a time constant is an angular velocity. A period is a `Period` ([chapter 5](05-shared-units.md)):

```csharp
var rate = 1 / Time.FromSeconds(2);  // error CS0019
```

**An expression with two readings is no operator.** A current over a charge is the number of pulses in a second, each
carrying that charge, and it is just as much the angular velocity of a charge that swings, with peaks of that current
and that charge. The two are 2π apart, so neither is an operator, and each reading has a name: `Frequency.OfPulses` and
`AngularVelocity.FromPeakCurrent`.

```csharp
var ambiguous = ElectricCurrent.FromAmperes(1) / Charge.FromCoulombs(1);  // error CS0019
```

**A length over a length is a ratio, not an angle.** The angle an arc is seen under is `Angle.FromArc(arc, radius)`:

```csharp
Length arc = Length.FromMeters(1);
Length radius = Length.FromMeters(2);

Angle angle = arc / radius;  // error CS0029
```

Two more cases are in [chapter 5](05-shared-units.md): a frequency where an angular velocity is meant, and the sum of two temperatures.
