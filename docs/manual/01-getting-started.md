# 1. Getting started

Etalon is a library of physical quantities. Each quantity, such as a length, a force or a voltage, is a type of its
own: a `readonly struct` that holds one `double`, always in SI units. Because each quantity is its own type, the
compiler knows what an expression gives, and it refuses an expression that physics does not allow. This chapter
installs the package, makes a first calculation and shows what happens when a formula is wrong.

## Installing the package

The package targets `net8.0`, so it works in any project for .NET 8 or later. It has no dependencies.

It is added to a project with:

```bash
dotnet add package Etalon
```

Every type of the library is in the namespace `Etalon.Quantities`.

## A first calculation

A heater of 52.9 Ω is connected to 230 V. The current it draws is the voltage over the resistance, its power is the
voltage times the current, and the energy it uses in two hours is the power times the time:

```csharp
using Etalon.Quantities;

Voltage voltage = Voltage.FromVolts(230);
Resistance resistance = Resistance.FromOhms(52.9);

ElectricCurrent current = voltage / resistance;
Power power = voltage * current;
Energy energy = power * Time.FromHours(2);

Console.WriteLine(current);
Console.WriteLine(power);
Console.WriteLine(energy);
Console.WriteLine(energy.ToString(Energy.Units.KilowattHours));
```

```text
4.34783 A
1000 W
7.2E+06 J
2 kW·h
```

Each line of the formula has a type that says what it is. A quantity is made with a factory method named after its
unit, such as `Voltage.FromVolts` or `Time.FromHours`, and from then on it travels through the program in SI units:
the time of two hours is held as 7200 seconds. `ToString()` writes the value in the SI unit with six significant
digits, and `ToString(unit)` writes it in the unit you name ([chapter 3](03-units-as-values.md) and [chapter 7](07-text.md)).

## Reading a value back

A quantity is read back as a `double` through a property named after the unit. `Value` is the number in SI units.

```csharp
ElectricCurrent current = ElectricCurrent.FromMilliamperes(250);

Console.WriteLine(current.Amperes);
Console.WriteLine(current.Milliamperes);
Console.WriteLine(current.Value);
```

```text
0.25
250
0.25
```

[Chapter 2](02-quantities-and-units.md) lists the ways a quantity is made and read, with the SI prefixes and the other units.

## What the compiler refuses

A voltage and a current cannot be added, and a voltage over a current is a resistance, not a power. Neither compiles:

```csharp
Voltage voltage = Voltage.FromVolts(230);
ElectricCurrent current = ElectricCurrent.FromAmperes(4);

var sum = voltage + current;      // error CS0019
Power power = voltage / current;  // error CS0029
```

The compiler says `Operator '+' cannot be applied to operands of type 'Voltage' and 'ElectricCurrent'` for the first
line, and `Cannot implicitly convert type 'Etalon.Quantities.Resistance' to 'Etalon.Quantities.Power'` for the second.
An operator between two quantities exists only where a formula of physics gives it, so a mistake in a formula is found
while the program is written and not when it runs. [Chapter 4](04-operators.md) explains which operators exist and why the others do not.

The second error is found only because the result has its type written out. With `var power = voltage / current;` the
line compiles, and `power` is a `Resistance` under a misleading name. Write the type of a result wherever it matters;
[chapter 10](10-pitfalls-and-limits.md) shows where `var` hides a mistake that the type would have caught.

## The rest of this manual

[Chapter 2](02-quantities-and-units.md) and [chapter 3](03-units-as-values.md) cover quantities and units, [chapter 4](04-operators.md) and [chapter 5](05-shared-units.md) the operators and the quantities that
share their units, and [chapter 6](06-formulas-and-constants.md) the named formulas and constants. Text and serialization are in [chapter 7](07-text.md) and
[chapter 8](08-serialization.md). [Chapter 9](09-runtime-layer.md) describes `PhysicalQuantity`, the type for quantities that are not known until the program runs.
[Chapter 10](10-pitfalls-and-limits.md) collects the pitfalls and the known limits, and [chapter 11](11-coming-from-unitsnet.md) is for readers who know UnitsNet.
