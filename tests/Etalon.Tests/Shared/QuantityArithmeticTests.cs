using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityArithmeticTests
{
    [Test]
    public void Addition_AddsTheValues()
    {
        var first = Length.FromMeters(3);
        var second = Length.FromMeters(2);

        Length sum = first + second;

        Assert.That(sum.Meters, Is.EqualTo(5.0));
    }

    [Test]
    public void Subtraction_SubtractsTheValues()
    {
        var first = Length.FromMeters(10);
        var second = Length.FromMeters(3);

        Length difference = first - second;

        Assert.That(difference.Meters, Is.EqualTo(7.0));
    }

    [Test]
    public void Negation_FlipsTheSign()
    {
        var length = Length.FromMeters(5);

        Length negated = -length;

        Assert.That(negated.Meters, Is.EqualTo(-5.0));
    }

    [Test]
    public void MultiplicationByANumber_ScalesTheValue()
    {
        var length = Length.FromMeters(10);

        Length scaled = length * 3.0;
        Length reversed = 3.0 * length;

        Assert.Multiple(() =>
        {
            Assert.That(scaled.Meters, Is.EqualTo(30.0));
            Assert.That(reversed.Meters, Is.EqualTo(30.0));
        });
    }

    [Test]
    public void DivisionByANumber_ScalesTheValue()
    {
        var length = Length.FromMeters(30);

        Length scaled = length / 3.0;

        Assert.That(scaled.Meters, Is.EqualTo(10.0));
    }

    [Test]
    public void RatioOfTwoValues_IsANumber()
    {
        var first = Voltage.FromVolts(10);
        var second = Voltage.FromVolts(5);

        double ratio = first / second;

        Assert.That(ratio, Is.EqualTo(2.0));
    }

    [Test]
    public void MultiplicationByARatio_ScalesTheValue()
    {
        var length = Length.FromMeters(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Length scaled = length * ratio;
        Length reversed = ratio * length;

        Assert.Multiple(() =>
        {
            Assert.That(scaled.Meters, Is.EqualTo(5.0));
            Assert.That(reversed.Meters, Is.EqualTo(5.0));
        });
    }

    [Test]
    public void DivisionByARatio_ScalesTheValue()
    {
        var length = Length.FromMeters(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Length scaled = length / ratio;

        Assert.That(scaled.Meters, Is.EqualTo(20.0));
    }

    [Test]
    public void MultiplicationByARatio_KeepsAQuantityThatSharesItsUnits()
    {
        var heat = Heat.FromJoules(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Heat scaled = heat * ratio;
        Heat reversed = ratio * heat;

        Assert.Multiple(() =>
        {
            Assert.That(scaled.Joules, Is.EqualTo(5.0));
            Assert.That(reversed.Joules, Is.EqualTo(5.0));
        });
    }

    [Test]
    public void DivisionByARatio_KeepsAQuantityThatSharesItsUnits()
    {
        var heat = Heat.FromJoules(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Heat scaled = heat / ratio;

        Assert.That(scaled.Joules, Is.EqualTo(20.0));
    }

    [Test]
    public void MultiplicationByARatio_ScalesARotationQuantity()
    {
        var torque = Torque.FromNewtonMeters(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Torque scaled = torque * ratio;
        Torque reversed = ratio * torque;

        Assert.Multiple(() =>
        {
            Assert.That(scaled.NewtonMeters, Is.EqualTo(5.0));
            Assert.That(reversed.NewtonMeters, Is.EqualTo(5.0));
        });
    }

    [Test]
    public void DivisionByARatio_ScalesARotationQuantity()
    {
        var torque = Torque.FromNewtonMeters(10);
        var ratio = Ratio.FromDecimalFractions(0.5);

        Torque scaled = torque / ratio;

        Assert.That(scaled.NewtonMeters, Is.EqualTo(20.0));
    }

    [Test]
    public void ScalingByARatio_ExistsForEveryQuantityANumberScales()
    {
        var scalable = QuantityTypes.All.Where(type => type.GetMethod("op_Multiply", new[] { type, typeof(double) }) is not null);

        var missing = scalable
            .Where(type => type.GetMethod("op_Multiply", new[] { type, typeof(Ratio) }) is null
                || typeof(Ratio).GetMethod("op_Multiply", new[] { typeof(Ratio), type }) is null
                || type.GetMethod("op_Division", new[] { type, typeof(Ratio) }) is null)
            .Select(type => type.Name)
            .ToArray();

        Assert.That(missing, Is.Empty);
    }

    [TestCase(-5.0)]
    [TestCase(5.0)]
    public void Abs_IsTheMagnitude(double meters)
    {
        var length = Length.FromMeters(meters);

        Length magnitude = length.Abs();

        Assert.That(magnitude.Meters, Is.EqualTo(5.0));
    }

    [TestCase(3.0, 7.0)]
    [TestCase(7.0, 3.0)]
    public void Min_ReturnsTheSmallerValue(double first, double second)
    {
        var a = Length.FromMeters(first);
        var b = Length.FromMeters(second);

        Length smaller = Length.Min(a, b);

        Assert.That(smaller.Meters, Is.EqualTo(3.0));
    }

    [TestCase(3.0, 7.0)]
    [TestCase(7.0, 3.0)]
    public void Max_ReturnsTheLargerValue(double first, double second)
    {
        var a = Length.FromMeters(first);
        var b = Length.FromMeters(second);

        Length larger = Length.Max(a, b);

        Assert.That(larger.Meters, Is.EqualTo(7.0));
    }

    [TestCase(double.NaN, 3.0)]
    [TestCase(3.0, double.NaN)]
    public void MinAndMax_OfNaNAndAValue_AreNaNInEitherOrder(double first, double second)
    {
        var a = Length.FromMeters(first);
        var b = Length.FromMeters(second);

        Assert.Multiple(() =>
        {
            Assert.That(Length.Min(a, b).Meters, Is.NaN);
            Assert.That(Length.Max(a, b).Meters, Is.NaN);
        });
    }

    [Test]
    public void Zero_HasTheValueZero()
    {
        var zero = Length.Zero;

        Assert.That(zero.Meters, Is.EqualTo(0.0));
    }
}
