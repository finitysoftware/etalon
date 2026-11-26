using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityParsingTests
{
    [Test]
    public void Parse_ReadsTheSIUnit()
    {
        var length = Length.Parse("12 m", CultureInfo.InvariantCulture);

        Assert.That(length.Meters, Is.EqualTo(12.0));
    }

    [TestCase("1 qm", 1e-30)]
    [TestCase("1 rm", 1e-27)]
    [TestCase("1 ym", 1e-24)]
    [TestCase("1 zm", 1e-21)]
    [TestCase("1 am", 1e-18)]
    [TestCase("1 fm", 1e-15)]
    [TestCase("1 pm", 1e-12)]
    [TestCase("1 nm", 1e-9)]
    [TestCase("1 μm", 1e-6)]
    [TestCase("1 mm", 1e-3)]
    [TestCase("1 cm", 1e-2)]
    [TestCase("1 dm", 1e-1)]
    [TestCase("1 dam", 1e1)]
    [TestCase("1 hm", 1e2)]
    [TestCase("1 km", 1e3)]
    [TestCase("1 Mm", 1e6)]
    [TestCase("1 Gm", 1e9)]
    [TestCase("1 Tm", 1e12)]
    [TestCase("1 Pm", 1e15)]
    [TestCase("1 Em", 1e18)]
    [TestCase("1 Zm", 1e21)]
    [TestCase("1 Ym", 1e24)]
    [TestCase("1 Rm", 1e27)]
    [TestCase("1 Qm", 1e30)]
    public void Parse_ReadsEachPrefixedSymbol(string text, double meters)
    {
        var length = Length.Parse(text, CultureInfo.InvariantCulture);

        Assert.That(length.Meters, Is.EqualTo(meters));
    }

    [Test]
    public void Parse_AcceptsTheMicroSignInPlaceOfTheGreekMu()
    {
        var length = Length.Parse("1 µm", CultureInfo.InvariantCulture);

        Assert.That(length.Meters, Is.EqualTo(1e-6));
    }

    [TestCase("4.7 k\u2126", 4700.0)]
    [TestCase("3 \u2126", 3.0)]
    [TestCase("2 \u03BC\u2126", 2e-6)]
    [TestCase("2 \u00B5\u2126", 2e-6)]
    public void Parse_AcceptsTheOhmSignInPlaceOfTheGreekOmega(string text, double ohms)
    {
        var resistance = Resistance.Parse(text, CultureInfo.InvariantCulture);

        Assert.That(resistance.Ohms, Is.EqualTo(ohms).Within(1e-18));
    }

    [Test]
    public void Parse_DoesNotNeedASpaceBeforeTheUnit()
    {
        var length = Length.Parse("12km", CultureInfo.InvariantCulture);

        Assert.That(length.Meters, Is.EqualTo(12000.0));
    }

    [Test]
    public void Parse_UsesTheGivenCulture()
    {
        var length = Length.Parse("1,5 m", CultureInfo.GetCultureInfo("de-DE"));

        Assert.That(length.Meters, Is.EqualTo(1.5));
    }

    [TestCase(double.NaN, "")]
    [TestCase(double.PositiveInfinity, "")]
    [TestCase(double.NegativeInfinity, "")]
    [TestCase(double.NaN, "sv-SE")]
    [TestCase(double.PositiveInfinity, "sv-SE")]
    [TestCase(double.NegativeInfinity, "sv-SE")]
    public void Parse_ReadsBackTheTextOfAValueThatIsNotFinite(double meters, string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        var text = Length.FromMeters(meters).ToString(null, culture);

        var length = Length.Parse(text, culture);

        Assert.That(length.Meters, Is.EqualTo(meters));
    }

    [Test]
    public void Parse_ThrowsForNullAsParsingANumberDoes()
    {
        var parse = () => Length.Parse(null!, CultureInfo.InvariantCulture);

        Assert.That(parse, Throws.ArgumentNullException);
    }

    [TestCase("12 m", TypeArgs = new[] { typeof(Length) })]
    public void Parse_WorksThroughIParsable<T>(string text) where T : IParsable<T>, IPhysicalQuantity<T>
    {
        var quantity = T.Parse(text, CultureInfo.InvariantCulture);

        Assert.That(quantity.Value, Is.EqualTo(12.0));
    }

    [Test]
    public void TryParse_AcceptsTextOfThatQuantity()
    {
        var parsed = Length.TryParse("12 m", CultureInfo.InvariantCulture, out _);

        Assert.That(parsed, Is.True);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("12")]
    [TestCase("12 kg")]
    [TestCase("twelve m")]
    [TestCase("m")]
    public void TryParse_RejectsTextThatIsNotThatQuantity(string? text)
    {
        var parsed = Length.TryParse(text, CultureInfo.InvariantCulture, out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_DoesNotTakeADecimalCommaForAGroupSeparator()
    {
        var parsed = Length.TryParse("1,5 m", CultureInfo.InvariantCulture, out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_GivesTheDefaultQuantityWhenItRejectsTheText()
    {
        Length.TryParse("12 kg", CultureInfo.InvariantCulture, out var length);

        Assert.That(length, Is.EqualTo(default(Length)));
    }

    [Test]
    public void Parse_ThrowsOnTextThatIsNotThatQuantity()
    {
        var parse = () => Length.Parse("12 kg", CultureInfo.InvariantCulture);

        Assert.That(parse, Throws.TypeOf<FormatException>().With.Message.EqualTo("Cannot parse '12 kg' as Length."));
    }
}
