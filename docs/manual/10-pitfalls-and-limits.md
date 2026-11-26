# 10. Pitfalls and known limits

The compiler catches most mistakes in a formula, but not all of them. This chapter collects what to write and what to
avoid, so that it can catch as many as it can, and then lists what the library does not do. The limits are how the
library is designed, not defects.

## Write the type of a result instead of `var`

Each operator is a formula that holds, but a chain of operators can end on the other side of a conversion, because a
quantity in the middle of the chain does not remember where it came from. With three operands the grouping alone
decides it: a power over a current is a voltage, and a voltage over a magnetic flux is an angular velocity by U = Φ·ω,
while a current times a flux is an energy, and a power over an energy is a frequency.

```csharp
Power power = Power.FromWatts(100);
ElectricCurrent current = ElectricCurrent.FromAmperes(2);
MagneticFlux flux = MagneticFlux.FromWebers(0.5);

var a = power / (current * flux);
var b = (power / current) / flux;

Console.WriteLine($"{a} ({a.GetType().Name})");
Console.WriteLine($"{b} ({b.GetType().Name})");
```

```text
100 Hz (Frequency)
100 rad/s (AngularVelocity)
```

The two results have the same number and are 2π apart as quantities. With `var` the difference stays hidden. With the
type written out, the compiler refuses the chain that ends elsewhere:

```csharp
Power power = Power.FromWatts(100);
ElectricCurrent current = ElectricCurrent.FromAmperes(2);
MagneticFlux flux = MagneticFlux.FromWebers(0.5);

Frequency frequency = (power / current) / flux;  // error CS0029
```

The same way an angle can appear or vanish: an acceleration times a time over a velocity is a plain number, and an
acceleration over a velocity times a time is an angle.

```csharp
Acceleration acceleration = Acceleration.FromMetersPerSecondSquared(2);
Time time = Time.FromSeconds(3);
Velocity velocity = Velocity.FromMetersPerSecond(4);

var first = (acceleration * time) / velocity;
var second = (acceleration / velocity) * time;

Console.WriteLine($"{first} ({first.GetType().Name})");
Console.WriteLine($"{second} ({second.GetType().Name})");
```

```text
1.5 (Double)
1.5 rad (Angle)
```

`var` is safe where the right-hand side is a factory method or a constant, because the type is written there.

## Write an angle as an `Angle`

A number where an angle is meant is a plain factor, and the compiler cannot tell 90 degrees from 90. An arc of a
quarter turn written with a number in degrees compiles and is wrong by a factor of 180/π:

```csharp
Length radius = Length.FromMeters(2);

Length wrong = radius * 90;
Length right = radius * Angle.FromDegrees(90);

Console.WriteLine(wrong);
Console.WriteLine(right);
```

```text
180 m
3.14159 m
```

An `Angle` also opens the formulas that need one: an angle over a time is an `AngularVelocity`, while a number over a
time does not compile ([chapter 4](04-operators.md)). `Math.Sin` and the other functions of `Math` take radians, so pass `angle.Radians`.

## Write a half as `0.5`, not `1 / 2`

In C#, `1 / 2` is a division of two integers and is zero. A formula with a half written that way compiles and gives
zero:

```csharp
Mass mass = Mass.FromKilograms(2);
Velocity velocity = Velocity.FromMetersPerSecond(3);

Energy wrong = 1 / 2 * mass * velocity * velocity;
Energy right = 0.5 * mass * velocity * velocity;
Energy named = Energy.Kinetic(mass, velocity);

Console.WriteLine(wrong);
Console.WriteLine(right);
Console.WriteLine(named);
```

```text
0 J
9 J
9 J
```

Better still, use the named formula, which has the half inside ([chapter 6](06-formulas-and-constants.md)). A momentum times a velocity is an energy
on its own, twice the kinetic energy, so leaving the half out entirely compiles as well.

## Compare with a tolerance across units

`==` compares the two doubles exactly. A value made in one unit and compared with the same value made in another can
differ in the last bit, as twelve inches and a foot do:

```csharp
Length foot = Length.FromFeet(1);
Length twelveInches = Length.FromInches(12);

Console.WriteLine(foot == twelveInches);
Console.WriteLine(twelveInches.Feet);
Console.WriteLine(foot.ApproximatelyEquals(twelveInches));
Console.WriteLine(Length.FromMeters(1).ApproximatelyEquals(Length.FromMeters(1.001), relativeTolerance: 0.01));
```

```text
False
0.9999999999999998
True
True
```

`ApproximatelyEquals` compares with a relative tolerance, 10⁻¹² unless another is given. It is not transitive, so it is
not the equality of the type, and a negative tolerance throws an `ArgumentOutOfRangeException`.

## Not a number and infinity are accepted

No quantity checks its value. `NaN` and the infinities are held as a `double` holds them, and a division by zero gives
an infinite quantity:

```csharp
Console.WriteLine(Length.FromMeters(double.NaN));
Console.WriteLine(Length.FromMeters(1) / Time.FromSeconds(0));
Console.WriteLine(Temperature.FromKelvins(-5));
```

```text
NaN m
∞ m/s
-5 K
```

A temperature below absolute zero is accepted in the same way. Where a value comes from outside, check it, for example
with `double.IsFinite(quantity.Value)`.

## Operators that compile and can mislead

A few operators are formulas that hold, and still give a different quantity than a reader may expect:

- **A momentum times a velocity, an angular momentum times an angular velocity, a magnetic flux times a current and a
  charge times a voltage are an energy,** twice the energy stored in a moving body, a coil or a capacitor. The cases
  with the half are named formulas ([chapter 6](06-formulas-and-constants.md)).
- **A velocity over a length is an angular velocity,** by v = ω·r. The frequency of a wave is a velocity over a
  `Wavelength` ([chapter 5](05-shared-units.md)).
- **A voltage times a current is a power also where the current came through a reactance,** and it is then the
  reactive power, in var and not in watts. Apparent and reactive power are not in the library.
- **A power over an energy is a frequency.** Read as a rate of loss it is the same number.
- **An illuminance times an area is a luminous flux, and a luminous intensity over an area a luminance,** for an area
  that is a surface. For a point source at a distance, use `Illuminance.FromPointSource` and
  `LuminousIntensity.OfPointSource`.
- **A relabelling does what it is told,** also where it has no physical meaning ([chapter 5](05-shared-units.md)).

## Known limits

- **Only scalars.** A force times a length is a work whatever the angle between them.
- **No quantity checks its range.** `NaN`, the infinities and a temperature below absolute zero are accepted (see above).
- **A value is held in SI units.** Reading it back in the unit it was made in can change its last bit ([chapter 2](02-quantities-and-units.md)).
- **`Parse` reads only the symbols the library writes:** no `kWh`, `m2` or `m^2`, no group separators and no translated
  symbols ([chapter 7](07-text.md)).
- **`XmlSerializer` writes a quantity as an empty element and reads it back as zero** ([chapter 8](08-serialization.md)).
- **A chain of operators can end on the other side of a conversion,** in both layers (see the first section). Writing
  the type of each result catches it in the typed layer.
- **The runtime layer names a product by its units where no relation speaks, and adds siblings,** such as an energy and
  a torque ([chapter 9](09-runtime-layer.md)).
- **`AngularAcceleration` and `AngularMomentum` are not declared kinds,** while their partners `FrequencyDrift` and
  `PhysicalAction` are, so the runtime layer can give one of the two the name of another quantity by its units.

## Left out on purpose

These are not in the library, and not by oversight:

- Apparent and reactive power, impedance and admittance, which need a quantity with a phase. `Reactance` and
  `Susceptance` are magnitudes.
- Vectors and tensors.
- An eighth base dimension for the angle. An angle is a kind of quantity instead ([chapter 5](05-shared-units.md)).
- Logarithmic units, such as decibels.
- Spectral quantities.
- A compressibility: its only relation is one over a bulk modulus, and as a type it gave its name in the runtime layer
  to one over every pressure, stress and modulus.

A missing formula or unit is one line in the definitions of the library and can be added in a minor version. A wrong
operator, once published, can only be removed in a major one, so a formula is left out when in doubt.
