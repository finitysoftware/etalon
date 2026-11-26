using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityEqualityTests
{
    [Test]
    public void Equals_IsTrueForTheSameValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(5);

        var equal = first.Equals(second);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void Equals_IsFalseForADifferentValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(6);

        var equal = first.Equals(second);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void Equals_IsExact()
    {
        var first = Length.FromMeters(1.0);
        var second = Length.FromMeters(1.0 + 1e-13);

        var equal = first.Equals(second);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualsObject_IsTrueForABoxedQuantityOfTheSameValue()
    {
        var length = Length.FromMeters(5);
        object boxed = Length.FromMeters(5);

        var equal = length.Equals(boxed);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualsObject_IsFalseForAnotherQuantityOfTheSameValue()
    {
        var length = Length.FromMeters(5);
        object time = Time.FromSeconds(5);

        var equal = length.Equals(time);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualityOperator_IsTrueForTheSameValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(5);

        var equal = first == second;

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualityOperator_IsFalseForADifferentValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(6);

        var equal = first == second;

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualityOperator_IsExact()
    {
        var first = Length.FromMeters(1.0);
        var second = Length.FromMeters(1.0 + 1e-13);

        var equal = first == second;

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualityOperator_IsFalseForNaNAsItIsForADouble()
    {
        var first = Length.FromMeters(double.NaN);
        var second = Length.FromMeters(double.NaN);

        Assert.Multiple(() =>
        {
            Assert.That(first == second, Is.False);
            Assert.That(first != second, Is.True);
            Assert.That(first.Equals(second), Is.True);
        });
    }

    [Test]
    public void InequalityOperator_IsTrueForADifferentValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(6);

        var unequal = first != second;

        Assert.That(unequal, Is.True);
    }

    [Test]
    public void InequalityOperator_IsFalseForTheSameValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(5);

        var unequal = first != second;

        Assert.That(unequal, Is.False);
    }

    [Test]
    public void GetHashCode_IsTheSameForTheSameValue()
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(5);

        var firstHash = first.GetHashCode();
        var secondHash = second.GetHashCode();

        Assert.That(firstHash, Is.EqualTo(secondHash));
    }

    [TestCase(-1e-12)]
    [TestCase(double.NaN)]
    public void ApproximatelyEquals_ThrowsForAToleranceThatIsNegativeOrNotANumber(double tolerance)
    {
        var first = Length.FromMeters(5);
        var second = Length.FromMeters(5);

        var compare = () => first.ApproximatelyEquals(second, tolerance);

        Assert.That(compare, Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("relativeTolerance"));
    }

    [Test]
    public void ApproximatelyEquals_AcceptsARelativeDifferenceWithinTheDefaultTolerance()
    {
        var first = Length.FromMeters(1e6);
        var second = Length.FromMeters(1e6 + 1e-7);

        var close = first.ApproximatelyEquals(second);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_RejectsARelativeDifferenceBeyondTheDefaultTolerance()
    {
        var first = Length.FromMeters(1.0);
        var second = Length.FromMeters(1.0 + 1e-11);

        var close = first.ApproximatelyEquals(second);

        Assert.That(close, Is.False);
    }

    [Test]
    public void ApproximatelyEquals_AcceptsADifferenceOfExactlyTheTolerance()
    {
        var first = Length.FromMeters(3);
        var second = Length.FromMeters(4);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.25);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_UsesTheGivenTolerance()
    {
        var first = Length.FromMeters(1.0);
        var second = Length.FromMeters(1.1);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.2);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_IsRelativeToTheLargerValue()
    {
        var first = Length.FromMeters(100);
        var second = Length.FromMeters(110);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.095);

        Assert.That(close, Is.True);
    }

    [TestCase(double.PositiveInfinity, 1.0)]
    [TestCase(1.0, double.PositiveInfinity)]
    [TestCase(double.PositiveInfinity, double.NegativeInfinity)]
    public void ApproximatelyEquals_IsFalseForAnInfinityAndAnyOtherValue(double first, double second)
    {
        var close = Length.FromMeters(first).ApproximatelyEquals(Length.FromMeters(second));

        Assert.That(close, Is.False);
    }
}
