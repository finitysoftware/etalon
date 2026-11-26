# 7. Text

A quantity writes itself as a number followed by the symbol of a unit, and reads itself back from such a text. This
chapter covers the default text, formats and units, cultures, and what `Parse` and `TryParse` accept.

## The default text

`ToString()` writes the value in the SI unit with six significant digits, the .NET format `G6`. Very large and very
small values switch to an exponent, as a `double` does:

```csharp
Console.WriteLine(Length.FromMeters(1.23456789));
Console.WriteLine(Length.FromMeters(123456789));
Console.WriteLine(Length.FromMeters(0.000123456789));
Console.WriteLine(Pressure.FromBars(2.5));
```

```text
1.23457 m
1.23457E+08 m
0.000123457 m
250000 Pa
```

The default text is meant for reading. It is not the value: six digits lose the rest, so a quantity written with
`ToString()` and parsed again is in general not the same quantity. For a text that must come back exactly, use the
format `R` (see below).

## Formats and units

`ToString(format)` formats the number with any .NET numeric format, and the quantity is `IFormattable`, so a format
works in string interpolation as well. The number is always in the SI unit; to write it in another unit, pass the unit:

```csharp
Length distance = Length.FromKilometers(1.5);

Console.WriteLine(distance.ToString("F1"));
Console.WriteLine($"{distance:F1}");
Console.WriteLine(distance.ToString(Length.Units.Kilometers));
Console.WriteLine(distance.ToString(Length.Units.Miles, "F3"));
Console.WriteLine($"{distance.Kilometers:F2} km");
```

```text
1500.0 m
1500.0 m
1.5 km
0.932 mi
1.50 km
```

A quantity without a unit symbol, such as a `Ratio`, writes only its number, and in one of its units the symbol of
that unit: a ratio of 0.25 is `0.25`, and in `Ratio.Units.Percent` it is `25 %`.

## Cultures

Every `ToString` takes an `IFormatProvider` as its last argument, and without one it uses the current culture, as a
`double` does. The culture decides the decimal separator; the default format has no group separators, and a format such
as `N1` adds them. The symbols of the units are the same in every culture.

```csharp
using System.Globalization;
using Etalon.Quantities;

CultureInfo german = CultureInfo.GetCultureInfo("de-DE");
Length length = Length.FromMeters(1234.5);

Console.WriteLine(length.ToString(null, german));
Console.WriteLine(length.ToString("N1", german));
Console.WriteLine(length.ToString(Length.Units.Kilometers, "F3", german));
Console.WriteLine(length.ToString(null, CultureInfo.InvariantCulture));
```

```text
1234,5 m
1.234,5 m
1,234 km
1234.5 m
```

Text that is stored or sent to another program should be written with `CultureInfo.InvariantCulture`, so that it reads
the same on every machine.

## Writing a value that reads back exactly

The format `R` writes the shortest text that a `double` reads back as the same value. With it, `Parse` gives back the
quantity that was written:

```csharp
using System.Globalization;
using Etalon.Quantities;

Length board = Length.FromFeet(1.7);

string roughly = board.ToString(null, CultureInfo.InvariantCulture);
string exactly = board.ToString("R", CultureInfo.InvariantCulture);

Console.WriteLine(roughly);
Console.WriteLine(exactly);
Console.WriteLine(Length.Parse(roughly, CultureInfo.InvariantCulture) == board);
Console.WriteLine(Length.Parse(exactly, CultureInfo.InvariantCulture) == board);
```

```text
0.51816 m
0.5181600000000001 m
False
True
```

## Parsing

Every quantity implements `IParsable<T>`: `Parse(text, provider)` reads a quantity and throws a `FormatException` for a
text it cannot read, and `TryParse(text, provider, out quantity)` returns `false` instead. The text is a number in the
given culture, followed by the symbol of any unit of that quantity. Spaces around the number and between the number
and the symbol are allowed, and so is no space at all.

```csharp
using System.Globalization;
using Etalon.Quantities;

CultureInfo invariant = CultureInfo.InvariantCulture;

Console.WriteLine(Length.Parse("1.5 km", invariant));
Console.WriteLine(Length.Parse("12ft", invariant));
Console.WriteLine(Length.Parse("  -2.5   mi ", invariant));
Console.WriteLine(Length.Parse("1e3 mm", invariant));
Console.WriteLine(Resistance.Parse("4.7 kΩ", invariant));
Console.WriteLine(Resistance.Parse("4.7 kΩ", invariant));
Console.WriteLine(Length.Parse("5 µm", invariant).Micrometers);
Console.WriteLine(Temperature.Parse("68 °F", invariant).ToString(Temperature.Units.DegreesCelsius));
Console.WriteLine(Energy.Parse("5 kW·h", invariant));
Console.WriteLine(Length.Parse("1,5 km", CultureInfo.GetCultureInfo("de-DE")));
```

```text
1500 m
3.6576 m
-4023.36 m
1 m
4700 Ω
4700 Ω
5
20 °C
1.8E+07 J
1500 m
```

The micro sign and the ohm each exist as two characters in Unicode, and both are read: `µ` (U+00B5) and `μ` (U+03BC),
and `Ω` (U+2126) and `Ω` (U+03A9). The library writes `μ` and `Ω` (U+03A9).

`Parse` reads only the symbols the library writes. A symbol of another quantity, another way of writing a unit, a group
separator and a translated symbol are all refused:

```csharp
using System.Globalization;
using Etalon.Quantities;

CultureInfo invariant = CultureInfo.InvariantCulture;

Console.WriteLine(Energy.TryParse("5 kWh", invariant, out _));
Console.WriteLine(Area.TryParse("5 m2", invariant, out _));
Console.WriteLine(Area.TryParse("5 m^2", invariant, out _));
Console.WriteLine(Length.TryParse("1,000 m", invariant, out _));

try
{
    Length.Parse("5 kg", invariant);
}
catch (FormatException e)
{
    Console.WriteLine(e.Message);
}
```

```text
False
False
False
False
Cannot parse '5 kg' as Length.
```

A program that takes text from users should show the symbols it expects, for example from `Units.All` ([chapter 3](03-units-as-values.md)).

## Parsing a quantity whose type is known at run time

`UnitConversion.TryParse(type, text, provider, out quantity)` reads a quantity of a type that is known only at run
time. It returns `false` for a text it cannot read, and throws for a type that is not a quantity, since that is a
mistake of the program and not of the text:

```csharp
using System.Globalization;
using Etalon.Quantities;

Type type = typeof(Voltage);

if (UnitConversion.TryParse(type, "12 mV", CultureInfo.InvariantCulture, out IPhysicalQuantity? quantity))
    Console.WriteLine($"{quantity} ({quantity.GetType().Name})");

Console.WriteLine(UnitConversion.TryParse(type, "12 mA", CultureInfo.InvariantCulture, out _));
```

```text
0.012 V (Voltage)
False
```

The text of a `PhysicalQuantity`, the type of the runtime layer, is described in [chapter 9](09-runtime-layer.md).
