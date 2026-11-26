<p align="center">
  <img src="assets/etalon.svg" width="112" alt="Etalon logo">
</p>

<h1 align="center">Etalon</h1>

<p align="center">
  <b>Zero-overhead, compile-time type-safe physical quantities for .NET.</b><br>
  Wrong physics doesn't compile.
</p>

<p align="center">
  <a href="https://github.com/finitysoftware/etalon/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/finitysoftware/etalon/ci.yml?label=CI" alt="CI status"></a>
  <a href="https://www.nuget.org/packages/Etalon"><img src="https://img.shields.io/nuget/v/Etalon?label=NuGet" alt="NuGet version"></a>
  <img src="https://img.shields.io/badge/.NET-8%2B-512BD4?logo=dotnet&logoColor=white" alt=".NET 8 or later">
  <img src="https://img.shields.io/badge/C%23-source%20generator-239120" alt="C# source generator">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-2EA44F" alt="MIT license"></a>
</p>

<p align="center">
  <a href="docs/manual/README.md">User manual</a> |
  <a href="#installation">Installation</a> |
  <a href="#development">Development</a>
</p>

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

The [user manual](docs/manual/README.md) walks through every part
of Etalon with examples and the output they print: making and reading quantities, units, operators and what does not
compile, quantities that share their units, named formulas and constants, text, serialization, the runtime layer and the
known limits.

## Requirements

- .NET 8 or later. The package targets `net8.0`.
- For development: the .NET SDK 10.0.403 (pinned in `global.json`), the .NET 8 runtime for the tests that run on it,
  and Windows for the WPF demo, which is part of the solution.

## Installation

Add the package to a project with:

```bash
dotnet add package Etalon
```

Every quantity is in the namespace `Etalon.Quantities`.

## Development

Build the solution and run the console demo:

```bash
dotnet build Etalon.sln
```

```bash
dotnet run --project src/Etalon.ConsoleDemo
```

All of the library's code is written by the source generator in `src/Etalon.Generator` while `src/Etalon` builds;
`src/Etalon` itself holds no source. The quantities, their units, the relations between them, the named formulas and
the constants are all in one file, `src/Etalon.Generator/SourceGenerator/PhysicsDefinitions.cs`. A relation whose units
do not match, or an expression that two relations would give differently, stops the build with a message that says
what is wrong. The known limits are listed in the
[last chapters of the manual](docs/manual/10-pitfalls-and-limits.md).

The library's public surface is held by four approved lists in `tests/Etalon.Tests/Snapshots`: every operator, the
numbers of `PhysicalQuantityType`, what the runtime layer names each product and quotient, and the chains of operators
that cross a conversion. After a change that moves them, `scripts/Approve-Snapshots.ps1` writes the new lists and shows
which changed; read the diff line by line before committing it.

## Running the tests

| What | Command |
|---|---|
| Everything in the solution | `dotnet test Etalon.sln` |
| The library, on .NET 8 and .NET 10 | `dotnet test tests/Etalon.Tests` |
| The generator's own checks | `dotnet test tests/Etalon.Generator.Tests` |
| The WPF demo's models and view models | `dotnet test tests/Etalon.WpfDemo.Tests` |
| The comparison tests, which are not in the solution and run on their own | `dotnet test tests/Etalon.Comparison.Tests` |
| Benchmarks, each beside the same work on bare doubles | `dotnet run -c Release --project tests/Etalon.Benchmarks -- --filter *` |

The build treats every warning as an error. The dependencies are locked, so `dotnet restore Etalon.sln --locked-mode`
must pass. GitHub Actions builds, tests and packs the solution on every push (`.github/workflows/ci.yml`).

## Packaging and releases

`scripts/Pack.ps1` packs the library into `artifacts/packages`: `Etalon.<version>.nupkg` and the matching `.snupkg`
with the symbols. A local build carries the version in `Directory.Build.props`, now 0.1.0.

A pushed tag of the form `v1.2.3` (or `v1.2.3-beta.1`) runs `.github/workflows/release.yml`, which builds, tests and
packs the library, publishes it to nuget.org and creates a GitHub release. Run by hand, the same workflow builds a
package and publishes nothing.

## Project structure

| Folder | What it holds |
|---|---|
| `src/Etalon` | The package; its code is emitted by the generator at build time |
| `src/Etalon.Generator` | The source generator and `PhysicsDefinitions.cs`, the single source of every quantity, unit and formula |
| `src/Etalon.ConsoleDemo` | A short console program |
| `src/Etalon.WpfDemo` | A Windows desktop demo: unit conversion, calculations of mechanics, rotation, electricity and heat, and the runtime layer |
| `tests/Etalon.Tests` | The library's tests, with one class per quantity and the approved lists of the public surface |
| `tests/Etalon.Generator.Tests` | The checks that fail the build for a wrong definition |
| `tests/Etalon.WpfDemo.Tests` | The demo's models and view models |
| `tests/Etalon.Comparison.Tests` | The comparison tests, run on their own |
| `tests/Etalon.Benchmarks` | BenchmarkDotNet measurements |
| `scripts` | Packing, approving the snapshots and measuring coverage |
| `docs/manual` | The user manual |

## Contributing

Bug reports and pull requests are welcome. For larger changes, please open an issue first so the approach can be
agreed on before any work starts.

To contribute, fork this repository on GitHub, make your changes in the fork and open a pull request. Please make sure
the checks in [Running the tests](#running-the-tests) pass, and that a change to the operators comes with the diff of
the approved lists.

## License

Etalon is released under the [MIT License](LICENSE). The name
Etalon belongs to the project, so a changed version of the library must be published under another name.

<p align="center">
  Made by <a href="https://finitysoftware.io">Finity Software</a>
</p>
