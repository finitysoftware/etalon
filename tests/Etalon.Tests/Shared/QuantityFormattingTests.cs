using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityFormattingTests
{
    [Test]
    public void ToString_WritesTheNumberAndTheUnitSymbol()
    {
        var length = Length.FromMeters(5);

        var text = length.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("5 m"));
    }

    [Test]
    public void ToString_RoundsToSixSignificantDigitsWithoutAFormat()
    {
        var length = Length.FromMeters(1.23456789);

        var text = length.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("1.23457 m"));
    }

    [Test]
    public void ToString_AppliesTheFormatString()
    {
        var length = Length.FromMeters(4700);

        var text = length.ToString("F2", CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("4700.00 m"));
    }

    [Test]
    public void ToString_UsesTheGivenCulture()
    {
        var length = Length.FromMeters(1.5);

        var text = length.ToString(null, CultureInfo.GetCultureInfo("de-DE"));

        Assert.That(text, Is.EqualTo("1,5 m"));
    }

    [Test]
    [SetCulture("de-DE")]
    public void ToString_UsesTheCurrentCultureByDefault()
    {
        var length = Length.FromMeters(1.5);

        var text = length.ToString();

        Assert.That(text, Is.EqualTo("1,5 m"));
    }

    [Test]
    [SetCulture("de-DE")]
    public void ToString_WithOnlyAFormat_UsesTheCurrentCulture()
    {
        var length = Length.FromMeters(1.5);

        var text = length.ToString("F2");

        Assert.That(text, Is.EqualTo("1,50 m"));
    }

    [Test]
    public void Interpolation_PassesTheFormatAndTheCultureOn()
    {
        var length = Length.FromMeters(1.5);

        var text = string.Create(CultureInfo.GetCultureInfo("de-DE"), $"{length:F3}");

        Assert.That(text, Is.EqualTo("1,500 m"));
    }
}
