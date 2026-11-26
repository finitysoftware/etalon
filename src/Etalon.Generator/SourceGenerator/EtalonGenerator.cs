using System.Linq;
using Microsoft.CodeAnalysis;

namespace Etalon.Generator.SourceGenerator;

[Generator]
public class EtalonGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(output => DefinitionChecks.ShowingTheCause(() => GenerateAllStructs(output)));
    }

    private void GenerateAllStructs(IncrementalGeneratorPostInitializationContext context)
    {
        DefinitionChecks.Check();

        // ── 1. Shared interface ──
        context.AddSource("IPhysicalQuantity.g.cs", @"#nullable enable
        namespace Etalon.Quantities
        {
            public interface IPhysicalQuantity
            {
                double Value { get; }
                string UnitSymbol { get; }
                string BaseFormula { get; }
            }

            public interface IPhysicalQuantity<TSelf> : IPhysicalQuantity where TSelf : IPhysicalQuantity<TSelf>
            {
                static abstract TSelf FromSI(double siValue);
            }
        }");

        context.AddSource("PhysicalQuantityJsonConverter.g.cs", @"#nullable enable
        using System;
        using System.Globalization;
        using System.Text.Encodings.Web;
        using System.Text.Json;
        using System.Text.Json.Serialization;

        namespace Etalon.Quantities
        {
            /// <summary>
            /// Reads and writes a quantity as a JSON number: its value in SI base units. It is read and written as a
            /// double is, so the number handling of the options, such as NaN written as a string, holds for it too.
            /// </summary>
            public sealed class PhysicalQuantityJsonConverter<T> : JsonConverter<T> where T : struct, IPhysicalQuantity<T>
            {
                public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                    T.FromSI(reader.TokenType == JsonTokenType.String
                        ? FromText(reader.GetString()!, options.NumberHandling)
                        : reader.GetDouble());

                public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
                {
                    var number = value.Value;
                    var named = !double.IsFinite(number) && options.NumberHandling.HasFlag(JsonNumberHandling.AllowNamedFloatingPointLiterals);
                    if (named || options.NumberHandling.HasFlag(JsonNumberHandling.WriteAsString))
                        // Written raw, as the serializer writes a double in a string: a string value would escape the plus
                        // sign of an exponent.
                        writer.WriteRawValue('""' + number.ToString(""R"", CultureInfo.InvariantCulture) + '""');
                    else
                        writer.WriteNumberValue(number);
                }

                // As the key of a dictionary a quantity is its number, written as a double is: a key is always text.
                public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                    T.FromSI(FromText(reader.GetString()!, JsonNumberHandling.AllowReadingFromString));

                public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
                {
                    // A double that is not finite is no key under any number handling, and neither is a quantity.
                    if (!double.IsFinite(value.Value))
                        throw new ArgumentException(""A value that is not finite cannot be written as the key of a JSON object."", nameof(value));

                    // Encoded here, so that the writer does not escape the plus sign of an exponent.
                    writer.WritePropertyName(JsonEncodedText.Encode(
                        value.Value.ToString(""R"", CultureInfo.InvariantCulture), JavaScriptEncoder.UnsafeRelaxedJsonEscaping));
                }

                // A number in a string, where the options allow it for a double: the three names of what is not finite,
                // and with AllowReadingFromString a number in quotes. The converter of a double does this itself only
                // inside the serializer, so it is written out here.
                private static double FromText(string text, JsonNumberHandling handling)
                {
                    var quoted = handling.HasFlag(JsonNumberHandling.AllowReadingFromString);
                    if (quoted || handling.HasFlag(JsonNumberHandling.AllowNamedFloatingPointLiterals))
                    {
                        if (text == ""NaN"") return double.NaN;
                        if (text == ""Infinity"") return double.PositiveInfinity;
                        if (text == ""-Infinity"") return double.NegativeInfinity;
                    }

                    // Digits, a sign, a point and an exponent, and nothing a culture or another spelling would add.
                    const NumberStyles plain = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                    // A number too large for a double parses as an infinity, which the serializer does not take for one.
                    if (quoted && text.AsSpan().IndexOfAnyExcept(""0123456789+-.eE"") < 0
                        && double.TryParse(text, plain, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number))
                        return number;

                    throw new JsonException($""The JSON value could not be converted to {typeof(T)}."");
                }
            }
        }");

        context.AddSource("QuantityText.g.cs", @"#nullable enable
        using System;
        using System.Globalization;

        namespace Etalon.Quantities
        {
            internal static class QuantityText
            {
                // The number in the format, or in six significant digits as the default text of a quantity is, and
                // after it the symbol, where the unit has one.
                public static string Write(double number, string symbol, string? format, IFormatProvider? provider)
                {
                    var text = number.ToString(format ?? ""G6"", provider);
                    return symbol.Length == 0 ? text : text + "" "" + symbol;
                }

                // Splits ""12.5 mV"" into 12.5 and ""mV"": the unit is whatever follows the last digit. A value that is not
                // finite has no digit: its text starts with one of the three symbols of the culture, as ToString writes it.
                public static bool TrySplit(string? s, IFormatProvider? provider, out double number, out ReadOnlySpan<char> unit)
                {
                    var text = s.AsSpan().Trim();
                    var end = text.Length;
                    while (end > 0 && !char.IsDigit(text[end - 1])) end--;
                    if (end == 0)
                    {
                        var symbols = NumberFormatInfo.GetInstance(provider);
                        return TrySymbol(text, symbols.NaNSymbol, double.NaN, out number, out unit)
                            || TrySymbol(text, symbols.NegativeInfinitySymbol, double.NegativeInfinity, out number, out unit)
                            || TrySymbol(text, symbols.PositiveInfinitySymbol, double.PositiveInfinity, out number, out unit);
                    }

                    unit = text.Slice(end).Trim();
                    return double.TryParse(text.Slice(0, end), NumberStyles.Float, provider, out number);
                }

                private static bool TrySymbol(
                    ReadOnlySpan<char> text, string symbol, double value, out double number, out ReadOnlySpan<char> unit)
                {
                    var found = text.StartsWith(symbol, StringComparison.Ordinal);
                    number = value;
                    unit = found ? text.Slice(symbol.Length).Trim() : default;
                    return found;
                }
            }
        }");

        context.AddSource("Unit.g.cs", @"#nullable enable
        using System;

        namespace Etalon.Quantities
        {
            /// <summary>
            /// A unit of a quantity whose type is known only at run time: chosen from a list, or named in data.
            /// </summary>
            public interface IUnit
            {
                /// <summary>The name of the readback property, which is also that of the factory method without ""From"".</summary>
                string Name { get; }

                string Symbol { get; }

                /// <summary>The quantity that is this many of the unit.</summary>
                IPhysicalQuantity From(double value);

                /// <summary>The quantity in this unit. Throws for a quantity of another type.</summary>
                double Of(IPhysicalQuantity quantity);
            }

            /// <summary>
            /// A unit of the quantity <typeparamref name=""T""/>. Each quantity lists its own in its nested Units class.
            /// </summary>
            public sealed class Unit<T> : IUnit where T : struct, IPhysicalQuantity<T>
            {
                private readonly Func<double, T> _from;
                private readonly Func<T, double> _of;

                internal Unit(string name, string symbol, Func<double, T> from, Func<T, double> of)
                {
                    Name = name;
                    Symbol = symbol;
                    _from = from;
                    _of = of;
                }

                /// <summary>The name of the readback property, which is also that of the factory method without ""From"".</summary>
                public string Name { get; }

                public string Symbol { get; }

                /// <summary>The quantity that is this many of the unit.</summary>
                public T From(double value) => _from(value);

                /// <summary>The quantity in this unit.</summary>
                public double Of(T quantity) => _of(quantity);

                IPhysicalQuantity IUnit.From(double value) => From(value);

                double IUnit.Of(IPhysicalQuantity quantity)
                {
                    ArgumentNullException.ThrowIfNull(quantity);
                    return quantity is T own
                        ? Of(own)
                        : throw new ArgumentException($""A unit of {typeof(T).Name} cannot read a {quantity.GetType().Name}."", nameof(quantity));
                }
            }
        }");

        // ── 2. Runtime infrastructure ──
        context.AddSource("PhysicalQuantityType.g.cs",
            RuntimeEmitter.EmitPhysicalQuantityTypeEnum());

        context.AddSource("DimensionalFormula.g.cs",
            RuntimeEmitter.EmitRuntimeDimensionalFormula());

        context.AddSource("DimensionalAnalysisEngine.g.cs",
            RuntimeEmitter.EmitDimensionalAnalysisEngine());

        context.AddSource("PhysicalQuantity.g.cs",
            RuntimeEmitter.EmitPhysicalQuantityStruct());

        // ── 3. Typed structs ──
        var operatorsByType = Operators.All();

        var allTypes = PhysicsDefinitions.Dimensions.Keys
            .Where(t => t != QType.Dimensionless)
            .ToList();

        foreach (var type in allTypes)
        {
            var operators = operatorsByType[type];
            var divResult = Operators.SameTypeQuotient(type);
            var siblings = Operators.GetConflictSiblings(type);

            var source = CodeEmitter.EmitStruct(type, operators, divResult, siblings);
            context.AddSource($"{PhysicsDefinitions.GetStructName(type)}.g.cs", source);
        }

        // ── 4. UnitConversion — display dispatch for converters ──
        context.AddSource("UnitConversion.g.cs",
            UnitConversionEmitter.Emit());

        // ── 5. Physical constants ──
        context.AddSource("PhysicalConstants.g.cs",
            ConstantsEmitter.Emit());

        // ── 6. Dimensionless numbers ──
        context.AddSource("DimensionlessNumbers.g.cs",
            DimensionlessNumbersEmitter.Emit());
    }
}
