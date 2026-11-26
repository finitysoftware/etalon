# 3. Units as values

The factory methods and properties of [chapter 2](02-quantities-and-units.md) name a unit in the code. Often the unit is not known while the code is
written: a user chooses it in a setting, or a file names it. For that a unit is a value of its own, which can be stored,
passed to a method and listed. This chapter shows `Unit<T>` for a quantity whose type is known, and `IUnit` for one
whose type is known only at run time.

## A unit of a quantity

Each quantity lists its units in its nested class `Units`, under the same names as its properties: `Length.Units.Feet`,
`Pressure.Units.Bars`, `Energy.Units.KilowattHours`. Each is a `Unit<T>` of that quantity, with the name and the symbol
of the unit, `From` to make a quantity of so many units, and `Of` to read a quantity in it.

```csharp
Unit<Length> feet = Length.Units.Feet;

Console.WriteLine(feet.Name);
Console.WriteLine(feet.Symbol);
Console.WriteLine(feet.From(3));
Console.WriteLine(feet.Of(Length.FromMeters(1)));
```

```text
Feet
ft
0.9144 m
3.280839895013123
```

`Name` is the name of the property that reads the unit, so `FromFeet`, `Feet` and `Length.Units.Feet` belong
together.

## Reading and writing in a unit

`In(unit)` reads a quantity in a unit, as the property of that unit does. `ToString(unit)` writes it in the unit,
followed by the unit's symbol, and takes a format and a culture as `ToString` does ([chapter 7](07-text.md)).

```csharp
Pressure pressure = Pressure.FromPsi(30);

Console.WriteLine(pressure.In(Pressure.Units.Bars));
Console.WriteLine(pressure.ToString(Pressure.Units.Bars));
Console.WriteLine(pressure.ToString(Pressure.Units.Bars, "F3"));
Console.WriteLine(pressure.ToString(Pressure.Units.Kilopascals, "F1"));
```

```text
2.0684271879505083
2.06843 bar
2.068 bar
206.8 kPa
```

Because a unit is a value, the unit a program shows can be a setting. Here one method writes a span in whatever unit
the user chose:

```csharp
Length span = Length.FromMeters(6.1);

Console.WriteLine(Describe(span, Length.Units.Meters));
Console.WriteLine(Describe(span, Length.Units.Feet));

static string Describe(Length span, Unit<Length> unit) => $"Span: {span.ToString(unit, "F2")}";
```

```text
Span: 6.10 m
Span: 20.01 ft
```

## Every unit of a quantity

`Units.All` lists the units of a quantity from the smallest to the largest, which is the order a list in a user
interface wants:

```csharp
foreach (Unit<Volume> unit in Volume.Units.All)
    Console.WriteLine($"{unit.Name} ({unit.Symbol})");
```

```text
CubicMillimeters (mm³)
Milliliters (mL)
CubicCentimeters (cm³)
CubicInches (in³)
USFluidOunces (fl oz)
Liters (L)
USGallons (gal)
ImperialGallons (imp gal)
CubicFeet (ft³)
OilBarrels (bbl)
CubicMeters (m³)
```

A quantity with every SI prefix has a long list: `Length.Units.All` holds 35 units, from quectometers to quettameters.

## A unit belongs to one quantity

A `Unit<T>` reads only the quantity it belongs to. A heat and an energy are both measured in calories, but
`Heat.Units.Calories` is not a unit of `Energy`, and the compiler refuses to mix them:

```csharp
Energy energy = Energy.FromJoules(4184);

Console.WriteLine(energy.In(Heat.Units.Calories)); // error CS1503
```

The error is `Argument 1: cannot convert from 'Etalon.Quantities.Unit<Etalon.Quantities.Heat>' to
'Etalon.Quantities.Unit<Etalon.Quantities.Energy>'`. [Chapter 5](05-shared-units.md) explains why a heat and an energy are two types.

## Generic code

`Unit<T>` is constrained to `T : struct, IPhysicalQuantity<T>`, which every typed quantity implements. A generic
method can take any quantity together with units of it:

```csharp
Console.WriteLine(InEach(Mass.FromKilograms(1), Mass.Units.Pounds, Mass.Units.Ounces));
Console.WriteLine(InEach(Velocity.FromKilometersPerHour(100), Velocity.Units.MilesPerHour, Velocity.Units.Knots));

static string InEach<T>(T quantity, params Unit<T>[] units) where T : struct, IPhysicalQuantity<T> =>
    string.Join(" = ", units.Select(unit => $"{unit.Of(quantity):F2} {unit.Symbol}"));
```

```text
2.20 lb = 35.27 oz
62.14 mph = 54.00 kn
```

## When the type is known only at run time

A program that works with quantities chosen at run time, such as a converter where the user picks the quantity, does
not know the type while it is compiled. For it the same units are an `IUnit`, and the quantities an
`IPhysicalQuantity`:

- `UnitConversion.QuantityTypes` lists the type of every quantity, in alphabetical order.
- `UnitConversion.GetUnits(type)` lists the units of a quantity type, in the same order as its `Units.All`.
- `IUnit.From(value)` makes the quantity, and `IUnit.Of(quantity)` reads one in the unit.
- `UnitConversion.TryParse(type, text, provider, out quantity)` reads a quantity of that type from text ([chapter 7](07-text.md)).

```csharp
Type type = UnitConversion.QuantityTypes.First(t => t.Name == "Pressure");
IReadOnlyList<IUnit> units = UnitConversion.GetUnits(type);

IUnit psi = units.First(unit => unit.Name == "Psi");
IUnit bars = units.First(unit => unit.Symbol == "bar");

IPhysicalQuantity pressure = psi.From(30);

Console.WriteLine(pressure.GetType().Name);
Console.WriteLine(pressure);
Console.WriteLine(bars.Of(pressure));
```

```text
Pressure
206843 Pa
2.0684271879505083
```

The `IUnit` in that list is the same object as the `Unit<T>` in the quantity's `Units` class, so a value found at run
time can be cast back to the typed quantity: `(Pressure)pressure`. An `IUnit` of one quantity refuses a quantity of
another type with an `ArgumentException`, and `GetUnits` refuses a type that is not a quantity:

```csharp
IUnit feet = Length.Units.Feet;

try
{
    feet.Of(Pressure.FromBars(1));
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

try
{
    UnitConversion.GetUnits(typeof(string));
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}
```

```text
A unit of Length cannot read a Pressure. (Parameter 'quantity')
Unknown quantity type: String (Parameter 'type')
```

`GetUnits` and `TryParse` also take the nullable type of a quantity, such as `typeof(Length?)`, so that the type of a
property bound to a form can be passed as it is.

The runtime layer of [chapter 9](09-runtime-layer.md) is a different thing: `PhysicalQuantity` is a quantity that does arithmetic whose result
type is found while the program runs. `IUnit` and `IPhysicalQuantity` only make, read and list the typed quantities.
