# Etalon user manual

This manual explains how to work with Etalon, from a first calculation to quantities whose type is known only while
the program runs, and where the library stops. Every chapter shows code examples together with the output they print.

## Chapters

1. [Getting started](01-getting-started.md) - installing the package, a first calculation, and what the compiler refuses
2. [Quantities and units](02-quantities-and-units.md) - making a quantity, reading it back, SI prefixes and other units
3. [Units as values](03-units-as-values.md) - `Unit<T>`, `In` and `ToString(unit)`, and `IUnit` for a type known only at run time
4. [Operators](04-operators.md) - sums, scaling, products and quotients, powers, comparisons, and what does not compile and why
5. [Quantities that share their units](05-shared-units.md) - siblings with `As...()`, kinds with `To...()`, and temperatures
6. [Named formulas and constants](06-formulas-and-constants.md) - the formulas an operator cannot carry, dimensionless numbers and physical constants
7. [Text](07-text.md) - `ToString`, formats and units, cultures, `Parse` and `TryParse`
8. [Serialization](08-serialization.md) - System.Text.Json, data contracts, and why `XmlSerializer` does not work
9. [The runtime layer](09-runtime-layer.md) - `PhysicalQuantity`, dimensional analysis, and the way back to a typed quantity
10. [Pitfalls and known limits](10-pitfalls-and-limits.md) - what to write, what to avoid, and what the library does not do
11. [Coming from UnitsNet](11-coming-from-unitsnet.md) - the names that differ, the quantities only one library has, and what to know when moving code

## About the examples

Every example is a complete C# program with top-level statements for .NET 8 or later, and each one has been compiled
and run against the library as it is described here. An example that starts with `using Etalon.Quantities;` shows the
directive once; the others leave it out, as if it were a global using of the project. The output under an example is
what the program prints in the `en-US` culture: in another culture the decimal separator and the number format differ
([chapter 7](07-text.md)).

An example of something that does not compile marks each refused line with the error code the C# compiler gives, such
as `// error CS0019`.
