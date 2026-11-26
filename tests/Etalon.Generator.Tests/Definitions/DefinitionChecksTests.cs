using Etalon.Generator.SourceGenerator;

namespace Etalon.Generator.Tests.Definitions;

[TestFixture]
public class DefinitionChecksTests
{
    [TestCase(0.0, 1.0, "the factor 0")]
    [TestCase(double.NaN, 1.0, "the factor NaN")]
    [TestCase(double.PositiveInfinity, 1.0, "the factor Infinity")]
    [TestCase(1609.344, 0.0, "the divisor 0")]
    public void Unit_ThrowsForAFactorOrADivisorThatIsZeroOrNoNumber(double factor, double divisor, string what)
    {
        var miles = new AltUnit("Miles", factor, divisor: divisor);

        Assert.That(
            () => DefinitionChecks.Unit(QType.Length, miles),
            Throws.InvalidOperationException.With.Message.EqualTo($"Miles of Length has {what}, which converts nothing."));
    }

    [Test]
    public void BaseUnit_ThrowsForAFactorThatIsNoSIPrefix()
    {
        Assert.That(
            () => DefinitionChecks.BaseUnit(QType.Mass, 0.002),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "The unit of Mass is declared as 0.002 of its SI unit, which no SI prefix is."));
    }

    [Test]
    public void Conversion_ThrowsBetweenQuantitiesOfTwoDimensions()
    {
        Assert.That(
            () => DefinitionChecks.Conversion(QType.Frequency, QType.AngularAcceleration, 2.0 * Math.PI),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "Frequency converts to AngularAcceleration, which has other units: a conversion is a factor between two quantities of one dimension."));
    }

    [TestCase(0.0, "0")]
    [TestCase(1.0, "1")]
    [TestCase(double.NaN, "NaN")]
    [TestCase(double.PositiveInfinity, "Infinity")]
    public void Conversion_ThrowsForAFactorThatConvertsNothing(double factor, string written)
    {
        Assert.That(
            () => DefinitionChecks.Conversion(QType.Frequency, QType.AngularVelocity, factor),
            Throws.InvalidOperationException.With.Message.EqualTo(
                $"Frequency converts to AngularVelocity by the factor {written}, which converts nothing."));
    }

    [Test]
    public void Conversion_ThrowsBetweenQuantitiesThatAreRelabelledAsOneAnother()
    {
        Assert.That(
            () => DefinitionChecks.Conversion(QType.Energy, QType.Torque, 2.0),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "Energy converts to Torque, and each is relabelled as the other with the same number: " +
                "a conversion is between two kinds of quantity."));
    }

    [TestCase(false, true, "dimensions")]
    [TestCase(true, false, "unit")]
    public void Declared_ThrowsForAQuantityWithoutDimensionsOrAUnit(bool hasDimensions, bool hasUnit, string missing)
    {
        Assert.That(
            () => DefinitionChecks.Declared(QType.Heat, hasDimensions, hasUnit),
            Throws.InvalidOperationException.With.Message.EqualTo($"Heat is a member of QType and has no {missing}."));
    }

    [Test]
    public void ShowingTheCause_ThrowsWhatATypeInitializerThrew()
    {
        var cause = new ArgumentException("An item with the same key has already been added. Key: Heat");
        Action generate = () => throw new TypeInitializationException("PhysicsDefinitions", cause);

        Assert.That(
            () => DefinitionChecks.ShowingTheCause(generate),
            Throws.InvalidOperationException.With.Message.EqualTo(
                "The definitions could not be read: An item with the same key has already been added. Key: Heat"));
    }
}
