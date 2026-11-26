# 8. Serialization

A quantity is stored as its value in SI units. The unit it was made in is not stored, because a quantity does not have
one ([chapter 2](02-quantities-and-units.md)). Every typed quantity carries a System.Text.Json converter and a data contract, so it is written and
read by both serializers without any setup. `XmlSerializer` does not work with quantities; the last section says why.

## System.Text.Json

In JSON a quantity is a number: its value in SI units. A class with quantities as properties needs nothing more:

```csharp
using System.Text.Json;
using Etalon.Quantities;

var beam = new Beam { Span = Length.FromFeet(20), Load = Force.FromKips(5) };

string json = JsonSerializer.Serialize(beam);
Beam read = JsonSerializer.Deserialize<Beam>(json)!;

Console.WriteLine(json);
Console.WriteLine(read.Span.ToString(Length.Units.Feet));
Console.WriteLine(read.Load.ToString(Force.Units.Kips));

public class Beam
{
    public Length Span { get; set; }
    public Force Load { get; set; }
}
```

```text
{"Span":6.096,"Load":22241.1080763025}
20 ft
5 kip
```

The number is read and written as a `double` is, so the `NumberHandling` of the serializer's options holds for it too:
`JsonNumberHandling.AllowReadingFromString` reads a number in quotes, and `AllowNamedFloatingPointLiterals` writes and
reads `NaN` and the infinities as text. Without that option, a value that is not finite cannot be written, as for a
`double`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Etalon.Quantities;

Length unknown = Length.FromMeters(double.NaN);
var named = new JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

Console.WriteLine(JsonSerializer.Serialize(unknown, named));

try
{
    JsonSerializer.Serialize(unknown);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.GetType().Name);
}
```

```text
"NaN"
ArgumentException
```

A quantity can also be the key of a dictionary, where it is written as the text of its number:

```csharp
using System.Text.Json;
using Etalon.Quantities;

var vaporPressure = new Dictionary<Temperature, Pressure>
{
    [Temperature.FromKelvins(300)] = Pressure.FromPascals(3537),
    [Temperature.FromKelvins(350)] = Pressure.FromPascals(41682),
};

Console.WriteLine(JsonSerializer.Serialize(vaporPressure));
```

```text
{"300":3537,"350":41682}
```

Two limits of System.Text.Json itself reach a quantity: a `[JsonNumberHandling]` attribute on a class is not passed to a
converter, so it does not apply to the quantities in that class, and the serializer refuses the attribute on a property
of a quantity type. Set the number handling in the options instead.

The JSON of a `PhysicalQuantity` is an object with its value, type and exponent ([chapter 9](09-runtime-layer.md)).

## Data contracts

Every quantity is a data contract with one member, `Value`, in SI units, so `DataContractSerializer` writes and reads
it, alone or as a member of another contract:

```csharp
using System.Runtime.Serialization;
using System.Text;
using Etalon.Quantities;

var serializer = new DataContractSerializer(typeof(Length));
using var stream = new MemoryStream();

serializer.WriteObject(stream, Length.FromFeet(2));
Console.WriteLine(Encoding.UTF8.GetString(stream.ToArray()));

stream.Position = 0;
var read = (Length)serializer.ReadObject(stream)!;
Console.WriteLine(read.ToString(Length.Units.Feet));
```

```text
<Length xmlns="http://schemas.datacontract.org/2004/07/Etalon.Quantities" xmlns:i="http://www.w3.org/2001/XMLSchema-instance"><Value>0.6096</Value></Length>
2 ft
```

The member is required: an element without its `Value` is not read, and neither is a `PhysicalQuantity` that its
constructor would refuse, such as one with the exponent zero.

## XmlSerializer does not work

`XmlSerializer` writes only the members it can set, and a quantity has none: its `Value` is read-only, since a
quantity is immutable. It therefore writes each quantity as an empty element and reads it back as zero, without an
exception:

```csharp
using System.Xml.Serialization;
using Etalon.Quantities;

var serializer = new XmlSerializer(typeof(Beam));
var writer = new StringWriter();

serializer.Serialize(writer, new Beam { Span = Length.FromMeters(6), Load = Force.FromNewtons(2000) });
Console.WriteLine(writer);

var read = (Beam)serializer.Deserialize(new StringReader(writer.ToString()))!;
Console.WriteLine($"{read.Span}, {read.Load}");

public class Beam
{
    public Length Span { get; set; }
    public Force Load { get; set; }
}
```

```text
<?xml version="1.0" encoding="utf-16"?>
<Beam xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
  <Span />
  <Load />
</Beam>
0 m, 0 N
```

Where XML is needed, use `DataContractSerializer`, or give the class a `double` property in SI units for the serializer
and convert it with `FromSI` and `Value`.
