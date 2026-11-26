# 9. The runtime layer

The typed quantities of the earlier chapters need their types while the program is compiled. Some programs learn them
only while they run: a calculator where the user builds a formula, or data that names its quantities. For these there
is `PhysicalQuantity`, a single type that carries its quantity type and an exponent beside its value, and that finds
the type of a product or a quotient by dimensional analysis when the operation runs. A mistake the compiler would have
refused is then an exception.

## Making a runtime quantity

A `PhysicalQuantity` is made from a value in SI units, a `PhysicalQuantityType` and, optionally, an exponent. Every
typed quantity also converts to one implicitly, and a `PhysicalQuantity` converts back to a typed quantity with a cast:

```csharp
var voltage = new PhysicalQuantity(230, PhysicalQuantityType.Voltage);
PhysicalQuantity current = ElectricCurrent.FromAmperes(4);

PhysicalQuantity power = voltage * current;
Power typed = (Power)power;

Console.WriteLine(power);
Console.WriteLine(power.Type);
Console.WriteLine(typed.ToString(Power.Units.Kilowatts));
```

```text
920 W
Power
0.92 kW
```

`PhysicalQuantityType` has a member for each of the 118 quantities, with the same names as the typed quantities with
one exception: the type of `ElectricCurrent` is `PhysicalQuantityType.Current`. The number of each member never
changes, so it can be stored.

## Dimensional analysis

A product or a quotient of two runtime quantities has the dimension that the units of its operands give. Its type is
taken first from the relations of physics that the typed layer is built on, and where no relation speaks, from the
units:

```csharp
PhysicalQuantity force = Force.FromNewtons(1000);
PhysicalQuantity area = Area.FromSquareCentimeters(50);
PhysicalQuantity speed = Velocity.FromMetersPerSecond(3);
PhysicalQuantity side = Length.FromMeters(2);

PhysicalQuantity pressure = force / area;
PhysicalQuantity speedSquared = speed * speed;
PhysicalQuantity cube = side * side * side;

Console.WriteLine($"{pressure} is a {pressure.Type}");
Console.WriteLine($"{speedSquared} is a {speedSquared.Type}");
Console.WriteLine($"{cube} is a {cube.Type}");
```

```text
200000 Pa is a Pressure
9 J/kg is a SpecificEnergy
8 m³ is a Volume
```

## Exponents

A runtime quantity can be any whole power of a quantity type, which a typed quantity cannot. `Exponent` is that power,
and `EffectiveFormula` the dimension it has. `Identify()` returns the quantity type that has that dimension, if there is
one, and `Normalize()` gives the quantity that type:

```csharp
var powerToTheNinth = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 9);
var timeSquared = new PhysicalQuantity(4, PhysicalQuantityType.Time, exponent: 2);
var squaredLength = new PhysicalQuantity(9, PhysicalQuantityType.Length, exponent: 2);

Console.WriteLine(powerToTheNinth);
Console.WriteLine(powerToTheNinth.BaseFormula);
Console.WriteLine(timeSquared.Identify() is null);
Console.WriteLine(squaredLength.Identify());
Console.WriteLine(squaredLength.Normalize());
```

```text
2 W⁹
kg⁹·m¹⁸·s⁻²⁷
True
Area
9 m²
```

The exponent zero is refused with an `ArgumentOutOfRangeException`, because a quantity to the power zero is a plain
number, and so is a `PhysicalQuantityType` that names no quantity. An exponent that takes the dimension out of the range
of an `int` throws an `OverflowException`.

## What the runtime layer refuses

The runtime layer keeps the rules of the typed layer and throws an `InvalidOperationException` where the compiler would
have refused the expression. It does not add quantities of different dimensions or of different kinds, it does not add
two absolute temperatures, and it does not give a product a name that a stated formula reserves for the other side of
a conversion:

```csharp
Try(() => (PhysicalQuantity)Force.FromNewtons(1) + Velocity.FromMetersPerSecond(1));
Try(() => (PhysicalQuantity)Frequency.FromHertz(1) + AngularVelocity.FromRadiansPerSecond(1));
Try(() => (PhysicalQuantity)Temperature.FromKelvins(300) + Temperature.FromKelvins(10));
Try(() => (PhysicalQuantity)Length.FromMeters(1) * Frequency.FromHertz(1));

static void Try(Func<PhysicalQuantity> operation)
{
    try
    {
        Console.WriteLine(operation());
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine(e.Message);
    }
}
```

```text
Cannot add Force (kg·m·s⁻²) and Velocity (m·s⁻¹): they have different dimensional formulas.
Cannot add Frequency and AngularVelocity: they share their units but are different kinds of quantity.
Cannot add two absolute Temperature values: the scale has an arbitrary zero. Add a TemperatureDifference to one of them instead.
Cannot multiply Length and Frequency: the formula is stated for AngularVelocity, and a Frequency is not the same number. Convert it first.
```

A product whose units no quantity and no power of a quantity has is refused as well, with a message that names the
units. A temperature minus a temperature is a `TemperatureDifference`, as in the typed layer.

## Back to a typed quantity

A cast from a `PhysicalQuantity` to a typed quantity checks the dimension and the kind, and throws an
`InvalidCastException` for one that does not fit. Between two kinds, the message names the conversion to use:

```csharp
PhysicalQuantity force = Force.FromNewtons(1);
PhysicalQuantity spin = AngularVelocity.FromRadiansPerSecond(1);

try
{
    var velocity = (Velocity)force;
}
catch (InvalidCastException e)
{
    Console.WriteLine(e.Message);
}

try
{
    var frequency = (Frequency)spin;
}
catch (InvalidCastException e)
{
    Console.WriteLine(e.Message);
}
```

```text
Cannot cast Force (kg·m·s⁻²) to Velocity (m·s⁻¹).
Cannot cast AngularVelocity to Frequency: they share their units but are different kinds of quantity. Cast to AngularVelocity and call ToFrequency().
```

`As(type)` relabels a runtime quantity as a sibling of the same units, as `As...()` does in the typed layer, and throws
for a quantity of another dimension or another kind.

## Equality

`==` between a typed quantity and a `PhysicalQuantity` converts the typed one and compares the two, like an `int`
beside a `long`. `Equals` and `CompareTo` of a typed quantity take only its own type, so a typed quantity never equals
a boxed `PhysicalQuantity`:

```csharp
PhysicalQuantity runtime = Length.FromMeters(1);

Console.WriteLine(runtime == Length.FromMeters(1));
Console.WriteLine(Length.FromMeters(1).Equals(runtime));
```

```text
True
False
```

Two runtime quantities are equal when they have the same dimension, the same kind and the same value.

## Text and JSON

A runtime quantity writes its value with the symbol of its type, raised to its exponent, and in JSON it is an object
with its value, its type and its exponent:

```csharp
using System.Text.Json;
using Etalon.Quantities;

var speedSquared = new PhysicalQuantity(9, PhysicalQuantityType.Velocity, exponent: 2);

Console.WriteLine(speedSquared);
Console.WriteLine(JsonSerializer.Serialize(speedSquared));
```

```text
9 (m/s)²
{"Value":9,"Type":"Velocity","Exponent":2}
```

## The dimensional formula

`DimensionalAnalysisEngine` answers questions about the quantity types themselves. `GetFormula(type)` gives the
`DimensionalFormula` of a type, the exponents of its seven base dimensions, `GetSymbol(type)` the symbol of its SI unit,
and `GetSiblings(type)` the types that share its units and can be relabelled as it:

```csharp
Console.WriteLine(DimensionalAnalysisEngine.GetFormula(PhysicalQuantityType.Voltage));
Console.WriteLine(DimensionalAnalysisEngine.GetSymbol(PhysicalQuantityType.Voltage));
Console.WriteLine(string.Join(", ", DimensionalAnalysisEngine.GetSiblings(PhysicalQuantityType.Pressure)));
```

```text
kg·m²·s⁻³·A⁻¹
V
Stress, YoungModulus, EnergyDensity, ShearModulus, BulkModulus
```

## Where the runtime layer differs from the typed one

The runtime layer knows units and whatever it can take over from the relations, while the typed layer knows only the
relations. So a few things that the typed layer refuses are possible at run time:

- **It names a product by its units where no relation speaks,** unless an operand is a kind of its own. The units are
  right; the name is not a law of physics.
- **It adds siblings:** an energy and a torque add up to an energy.
- **`AngularAcceleration` and `AngularMomentum` are not declared kinds,** while their partners `FrequencyDrift` and
  `PhysicalAction` are, so some results give one of the two the name of another quantity by its units.

```csharp
PhysicalQuantity sum = (PhysicalQuantity)Energy.FromJoules(5) + Torque.FromNewtonMeters(1);
Console.WriteLine($"{sum} ({sum.Type})");
```

```text
6 J (Energy)
```

These are known limits of the library, listed with the others in [chapter 10](10-pitfalls-and-limits.md). Where a result matters, cast it back to
the typed quantity it must be: the cast checks the dimension and the kind.
