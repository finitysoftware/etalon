using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Etalon.Quantities;

namespace Etalon.Tests.Shared;

public record Measurement(Length Distance, Length? Tolerance);

[JsonSerializable(typeof(Measurement))]
public partial class MeasurementJsonContext : JsonSerializerContext;

[TestFixture]
public class QuantityJsonTests
{
    [Test]
    public void Quantity_IsWrittenAsItsSIValue()
    {
        var length = Length.FromMillimeters(500);

        var json = JsonSerializer.Serialize(length);

        Assert.That(json, Is.EqualTo("0.5"));
    }

    [Test]
    public void Quantity_IsReadFromItsSIValue()
    {
        var json = "0.5";

        var length = JsonSerializer.Deserialize<Length>(json);

        Assert.That(length.Meters, Is.EqualTo(0.5));
    }

    [Test]
    public void Record_IsWrittenWithTheSIValuesOfItsQuantities()
    {
        var measurement = new Measurement(Length.FromKilometers(12), null);

        var json = JsonSerializer.Serialize(measurement);

        Assert.That(json, Is.EqualTo("{\"Distance\":12000,\"Tolerance\":null}"));
    }

    [Test]
    public void Record_IsReadFromTheSIValuesOfItsQuantities()
    {
        var json = "{\"Distance\":12000,\"Tolerance\":0.5}";

        var measurement = JsonSerializer.Deserialize<Measurement>(json);

        Assert.That(measurement, Is.EqualTo(new Measurement(Length.FromMeters(12000), Length.FromMeters(0.5))));
    }

    [Test]
    public void SourceGeneratedContext_WritesTheSameFormat()
    {
        var measurement = new Measurement(Length.FromKilometers(12), Length.FromMeters(0.5));

        var json = JsonSerializer.Serialize(measurement, MeasurementJsonContext.Default.Measurement);

        Assert.That(json, Is.EqualTo("{\"Distance\":12000,\"Tolerance\":0.5}"));
    }

    [Test]
    public void SourceGeneratedContext_ReadsTheSameFormat()
    {
        var json = "{\"Distance\":12000,\"Tolerance\":null}";

        var measurement = JsonSerializer.Deserialize(json, MeasurementJsonContext.Default.Measurement);

        Assert.That(measurement, Is.EqualTo(new Measurement(Length.FromMeters(12000), null)));
    }

    [TestCase("\"12 m\"")]
    [TestCase("null")]
    [TestCase("{}")]
    public void Quantity_IsNotReadFromAValueThatIsNotANumber(string json)
    {
        var read = () => JsonSerializer.Deserialize<Length>(json);

        Assert.That(read, Throws.TypeOf<JsonException>());
    }

    [Test]
    public void Quantity_IsWrittenAsTheKeyOfADictionaryAsADoubleIs()
    {
        var byLength = new Dictionary<Length, int> { [Length.FromMeters(1.5)] = 1, [Length.FromMeters(0.1)] = 2 };
        var byNumber = new Dictionary<double, int> { [1.5] = 1, [0.1] = 2 };

        var json = JsonSerializer.Serialize(byLength);

        Assert.That(json, Is.EqualTo(JsonSerializer.Serialize(byNumber)));
    }

    [TestCase(1.5)]
    [TestCase(1.0 / 3)]
    [TestCase(1e300)]
    [TestCase(-0.0)]
    public void Quantity_IsReadBackAsTheKeyOfADictionary(double meters)
    {
        var byLength = new Dictionary<Length, int> { [Length.FromMeters(meters)] = 1 };

        var read = JsonSerializer.Deserialize<Dictionary<Length, int>>(JsonSerializer.Serialize(byLength))!;

        Assert.That(read.Keys.Single().Meters, Is.EqualTo(meters));
    }

    [Test]
    public void Quantity_IsNotReadFromAKeyThatIsNoNumber()
    {
        var read = () => JsonSerializer.Deserialize<Dictionary<Length, int>>("{\"12 m\":1}");

        Assert.That(read, Throws.TypeOf<JsonException>());
    }

    [Test]
    public void Quantity_AsTheKeyOfADictionary_IsWrittenAsADoubleIsUnderEveryNumberHandling()
    {
        var values = new[] { 1.5, 1e300, -0.0, double.NaN, double.PositiveInfinity, double.NegativeInfinity };

        Assert.Multiple(() =>
        {
            foreach (var handling in NumberHandlings)
            foreach (var value in values)
            {
                var options = new JsonSerializerOptions { NumberHandling = handling };

                var quantity = Outcome(() => JsonSerializer.Serialize(new Dictionary<Length, int> { [Length.FromSI(value)] = 1 }, options));
                var number = Outcome(() => JsonSerializer.Serialize(new Dictionary<double, int> { [value] = 1 }, options));

                Assert.That(quantity, Is.EqualTo(number), $"{value} with {handling}");
            }
        });
    }

    [Test]
    public void Quantity_AsTheKeyOfADictionary_IsReadAsADoubleIsUnderEveryNumberHandling()
    {
        var keys = new[] { "1.5", "1e3", "1e400", "NaN", "Infinity", "-Infinity", "abc", " 1.5", "1,5", "" };

        Assert.Multiple(() =>
        {
            foreach (var handling in NumberHandlings)
            foreach (var key in keys)
            {
                var options = new JsonSerializerOptions { NumberHandling = handling };
                var json = $"{{\"{key}\":1}}";

                var quantity = Outcome(() => Written(JsonSerializer.Deserialize<Dictionary<Length, int>>(json, options)!.Keys.Single().Value));
                var number = Outcome(() => Written(JsonSerializer.Deserialize<Dictionary<double, int>>(json, options)!.Keys.Single()));

                Assert.That(quantity, Is.EqualTo(number), $"{key} with {handling}");
            }
        });
    }

    private static readonly JsonNumberHandling[] NumberHandlings =
    {
        JsonNumberHandling.Strict,
        JsonNumberHandling.AllowReadingFromString,
        JsonNumberHandling.WriteAsString,
        JsonNumberHandling.AllowNamedFloatingPointLiterals,
        JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString,
        JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
        JsonNumberHandling.WriteAsString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
    };

    [Test]
    public void Quantity_IsWrittenAsADoubleIsUnderEveryNumberHandling()
    {
        var values = new[] { 1.5, 1e300, -0.0, double.NaN, double.PositiveInfinity, double.NegativeInfinity };

        Assert.Multiple(() =>
        {
            foreach (var handling in NumberHandlings)
            foreach (var value in values)
            {
                var options = new JsonSerializerOptions { NumberHandling = handling };

                var quantity = Outcome(() => JsonSerializer.Serialize(Length.FromSI(value), options));
                var number = Outcome(() => JsonSerializer.Serialize(value, options));

                Assert.That(quantity, Is.EqualTo(number), $"{value} with {handling}");
            }
        });
    }

    [Test]
    public void Quantity_IsReadAsADoubleIsUnderEveryNumberHandling()
    {
        var texts = new[]
        {
            "1.5", "\"1.5\"", "\"1e3\"", "\"1e400\"", "\"NaN\"", "\"Infinity\"", "\"-Infinity\"",
            "\"abc\"", "\"nan\"", "\"+Infinity\"", "\" 1.5\"", "\"1,5\"", "\"\"",
        };

        Assert.Multiple(() =>
        {
            foreach (var handling in NumberHandlings)
            foreach (var text in texts)
            {
                var options = new JsonSerializerOptions { NumberHandling = handling };

                var quantity = Outcome(() => Written(JsonSerializer.Deserialize<Length>(text, options).Value));
                var number = Outcome(() => Written(JsonSerializer.Deserialize<double>(text, options)));

                Assert.That(quantity, Is.EqualTo(number), $"{text} with {handling}");
            }
        });
    }

    // What an attempt gives: its result, or the kind of exception it ends in.
    private static string Outcome(Func<string> attempt)
    {
        try
        {
            return attempt();
        }
        catch (Exception exception)
        {
            return exception.GetType().Name;
        }
    }

    private static string Written(double number) => number.ToString("R", CultureInfo.InvariantCulture);
}
