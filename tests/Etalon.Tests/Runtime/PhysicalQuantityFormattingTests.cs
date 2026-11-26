using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityFormattingTests
{
    [Test]
    public void ToString_WritesTheNumberAndTheSIUnitSymbol()
    {
        var mass = new PhysicalQuantity(2, PhysicalQuantityType.Mass);

        var text = mass.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("2 kg"));
    }

    [TestCase(PhysicalQuantityType.Dimensionless)]
    [TestCase(PhysicalQuantityType.Ratio)]
    public void ToString_OfAQuantityWithoutAUnit_IsTheNumberAlone(PhysicalQuantityType type)
    {
        IPhysicalQuantity quantity = new PhysicalQuantity(2, type);

        var text = ((PhysicalQuantity)quantity).ToString(null, CultureInfo.InvariantCulture);

        Assert.That((text, quantity.UnitSymbol), Is.EqualTo(("2", "")));
    }

    [TestCase(3, "2 W³")]
    [TestCase(12, "2 W¹²")]
    [TestCase(-2, "2 W⁻²")]
    public void ToString_WritesTheExponentAsASuperscript(int exponent, string expected)
    {
        var poweredPower = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent);

        var text = poweredPower.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo(expected));
    }

    [TestCase(PhysicalQuantityType.Acceleration, "4 (m/s²)²")]
    [TestCase(PhysicalQuantityType.Area, "4 (m²)²")]
    [TestCase(PhysicalQuantityType.Torque, "4 (N·m)²")]
    public void ToString_PutsACompoundUnitInParenthesesUnderTheExponent(PhysicalQuantityType type, string expected)
    {
        var squared = new PhysicalQuantity(4, type, exponent: 2);

        var text = squared.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo(expected));
    }

    [Test]
    [SetCulture("sv-SE")]
    public void ToString_WritesANegativeExponentTheSameInEveryCulture()
    {
        var poweredPower = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: -2);

        var text = poweredPower.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("2 W⁻²"));
    }

    [Test]
    public void ToString_RoundsToSixSignificantDigitsWithoutAFormat()
    {
        var voltage = new PhysicalQuantity(1.23456789, PhysicalQuantityType.Voltage);

        var text = voltage.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("1.23457 V"));
    }

    [Test]
    public void ToString_AppliesTheFormatString()
    {
        var voltage = new PhysicalQuantity(4700, PhysicalQuantityType.Voltage);

        var text = voltage.ToString("F2", CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("4700.00 V"));
    }

    [Test]
    public void ToString_UsesTheGivenCulture()
    {
        var voltage = new PhysicalQuantity(1.5, PhysicalQuantityType.Voltage);

        var text = voltage.ToString(null, CultureInfo.GetCultureInfo("de-DE"));

        Assert.That(text, Is.EqualTo("1,5 V"));
    }

    [Test]
    [SetCulture("de-DE")]
    public void ToString_UsesTheCurrentCultureByDefault()
    {
        var voltage = new PhysicalQuantity(1.5, PhysicalQuantityType.Voltage);

        var text = voltage.ToString();

        Assert.That(text, Is.EqualTo("1,5 V"));
    }

    [Test]
    [SetCulture("de-DE")]
    public void ToString_WithOnlyAFormat_UsesTheCurrentCulture()
    {
        var voltage = new PhysicalQuantity(1.5, PhysicalQuantityType.Voltage);

        var text = voltage.ToString("F2");

        Assert.That(text, Is.EqualTo("1,50 V"));
    }

    [Test]
    public void Interpolation_PassesTheFormatAndTheCultureOn()
    {
        var voltage = new PhysicalQuantity(1.5, PhysicalQuantityType.Voltage);

        var text = string.Create(CultureInfo.GetCultureInfo("de-DE"), $"{voltage:F2}");

        Assert.That(text, Is.EqualTo("1,50 V"));
    }

    [Test]
    public void UnitSymbol_ThroughTheInterface_IncludesTheExponent()
    {
        IPhysicalQuantity squaredPower = new PhysicalQuantity(2, PhysicalQuantityType.Power, exponent: 2);

        var symbol = squaredPower.UnitSymbol;

        Assert.That(symbol, Is.EqualTo("W²"));
    }

    [Test]
    [SetCulture("sv-SE")]
    public void Messages_WriteANegativeExponentTheSameInEveryCulture()
    {
        var perSecond = new PhysicalQuantity(1, PhysicalQuantityType.Time, exponent: -1);
        var length = new PhysicalQuantity(1, PhysicalQuantityType.Length);
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);
        var perHertz = new PhysicalQuantity(1, PhysicalQuantityType.Frequency, exponent: -1);
        var perRadianPerSecond = new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity, exponent: -1);

        Assert.Multiple(() =>
        {
            Assert.That(() => perSecond.As(PhysicalQuantityType.Length),
                Throws.InvalidOperationException.With.Message.EqualTo("Cannot reinterpret Time^-1 (s⁻¹) as Length (m)."));
            Assert.That(() => frequency.As(PhysicalQuantityType.Time),
                Throws.InvalidOperationException.With.Message.StartsWith("Cannot reinterpret Frequency as Time^-1:"));
            Assert.That(() => perHertz.CompareTo(perRadianPerSecond),
                Throws.InvalidOperationException.With.Message.StartsWith("Cannot compare Frequency^-1 and AngularVelocity^-1: "));
            Assert.That(() => perSecond + length,
                Throws.InvalidOperationException.With.Message.EqualTo("Cannot add Time^-1 (s⁻¹) and Length (m): they have different dimensional formulas."));
            Assert.That(() => (Length)perSecond,
                Throws.TypeOf<InvalidCastException>().With.Message.EqualTo("Cannot cast Time^-1 (s⁻¹) to Length (m)."));
        });
    }
}
