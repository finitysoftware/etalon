# Etalon

**Zero-overhead, compile-time type-safe physical quantities for .NET.** Wrong physics doesn't compile.

[User manual](https://github.com/finitysoftware/etalon/blob/master/docs/manual/README.md) |
[Installation](#installation) |
[Source code](https://github.com/finitysoftware/etalon)

---

Etalon gives every physical quantity a type of its own: `Length`, `Force`, `Voltage`, `Temperature` and 114 more. Each
is a `readonly struct` that holds one `double` in SI units, so a quantity is as small as the number it carries. An
operator between two quantities exists only where a formula of physics gives it, which means that an expression that
is dimensionally wrong, or that mixes two kinds of quantity, is refused by the compiler and never reaches run time.

```csharp
using Etalon.Quantities;

Mass mass = Mass.FromKilograms(2);
Acceleration acceleration = Acceleration.FromMetersPerSecondSquared(5);

Force force = mass * acceleration;
Velocity velocity = Length.FromMeters(20) / Time.FromSeconds(1);
Power power = force * velocity;

Console.WriteLine(force);
Console.WriteLine(power);
Console.WriteLine(power.ToString(Power.Units.Horsepower, "F3"));
```

```text
10 N
200 W
0.268 hp
```

The same quantities in a formula that makes no physical sense do not compile:

```csharp
using Etalon.Quantities;

Force force = Force.FromNewtons(10);
Velocity velocity = Velocity.FromMetersPerSecond(20);

var sum = force + velocity;      // error CS0019: a force and a velocity cannot be added
Force wrong = force * velocity;  // error CS0029: a force times a velocity is a Power, not a Force
```

The one idea behind the library is that the formulas come first. Each relation, such as `Power = Force × Velocity`, is
stated once in a file of definitions, and a source generator writes the operators for both orders of the product and
for both quotients. Matching units are not enough for an operator: an energy and a torque are both newton meters, and a
hertz and a radian per second are both one over a second, yet they are different quantities and stay different types.

## Features

| Area | What you get |
|---|---|
| **Quantities** | 118 typed quantities of mechanics, rotation, heat, electricity and magnetism, light, radiation and chemistry |
| **Operators** | Only those a stated formula gives: `Voltage / Resistance` is an `ElectricCurrent`, `Mass * Area` does not compile |
| **Units** | Every SI prefix from quecto to quetta, and the common units of US and imperial practice: feet, psi, BTU, horsepower, gallons |
| **Units as values** | `Length.Units.Feet` is a `Unit<Length>` to read, write and list a quantity in, also for a type known only at run time |
| **Kinds** | A frequency and an angular velocity, or a temperature and a temperature difference, are kept apart and converted exactly |
| **Named formulas** | Formulas an operator cannot carry, such as `Energy.Kinetic` (½·m·v²) and `Pressure.OfIdealGas` (n·R·T/V) |
| **Constants** | 24 physical constants of CODATA 2022, each as the quantity it is |
| **Text** | `ToString` with formats, units and cultures; `Parse` and `TryParse` through `IParsable<T>` |
| **Serialization** | A System.Text.Json converter and a data contract on every quantity, with no extra package |
| **Runtime layer** | `PhysicalQuantity`, with full dimensional analysis for quantities whose type is known only while the program runs |
| **Package** | No dependencies; compatible with trimming and native AOT, since it uses no reflection |

## User manual

The [user manual](https://github.com/finitysoftware/etalon/blob/master/docs/manual/README.md) walks through every part
of Etalon with examples and the output they print: making and reading quantities, units, operators and what does not
compile, quantities that share their units, named formulas and constants, text, serialization, the runtime layer and the
known limits.

## Requirements

- .NET 8 or later. The package targets `net8.0`.

## Installation

Add the package to a project with:

```bash
dotnet add package Etalon
```

Every quantity is in the namespace `Etalon.Quantities`.

## License

Etalon is released under the [MIT License](https://github.com/finitysoftware/etalon/blob/master/LICENSE). The name
Etalon belongs to the project, so a changed version of the library must be published under another name.

Made by [Finity Software](https://finitysoftware.io).
