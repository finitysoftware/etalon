using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityEqualityTests
{
    [Test]
    public void Equals_IsTrueForTheSameValueAndType()
    {
        var first = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var equal = first.Equals(second);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void Equals_IsTrueForAnotherTypeOfTheSameDimension()
    {
        var pressure = new PhysicalQuantity(100, PhysicalQuantityType.Pressure);
        var stress = new PhysicalQuantity(100, PhysicalQuantityType.Stress);

        var equal = pressure.Equals(stress);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void Equals_IsFalseForAnotherDimension()
    {
        var voltage = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var force = new PhysicalQuantity(5, PhysicalQuantityType.Force);

        var equal = voltage.Equals(force);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void Equals_IsFalseForAnotherKindOfTheSameDimension()
    {
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);
        var angularVelocity = new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity);

        var equal = frequency.Equals(angularVelocity);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void Equals_IsFalseForAnAngularVelocityAndAPlainPerSecond()
    {
        var angularVelocity = new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity);
        var perSecond = new PhysicalQuantity(1, PhysicalQuantityType.Time, exponent: -1);

        var equal = angularVelocity.Equals(perSecond);

        Assert.That(equal, Is.False);
    }

    [Test]
    public void Equals_IsTrueForAFrequencyAndAPlainPerSecond()
    {
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);
        var perSecond = new PhysicalQuantity(1, PhysicalQuantityType.Time, exponent: -1);

        var equal = frequency.Equals(perSecond);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualsObject_IsTrueForABoxedQuantityOfTheSameValue()
    {
        var voltage = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        object boxed = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var equal = voltage.Equals(boxed);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualityOperator_IsTrueForTheSameValueAndType()
    {
        var first = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var equal = first == second;

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualityOperator_IsExact()
    {
        var first = new PhysicalQuantity(1.0, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(1.0 + 1e-13, PhysicalQuantityType.Voltage);

        var equal = first == second;

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualityOperator_IsFalseForNaNAsItIsForADouble()
    {
        var first = new PhysicalQuantity(double.NaN, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(double.NaN, PhysicalQuantityType.Voltage);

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
        var first = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(6, PhysicalQuantityType.Voltage);

        var unequal = first != second;

        Assert.That(unequal, Is.True);
    }

    [Test]
    public void GetHashCode_IsTheSameForAnotherTypeOfTheSameDimension()
    {
        var pressure = new PhysicalQuantity(100, PhysicalQuantityType.Pressure);
        var stress = new PhysicalQuantity(100, PhysicalQuantityType.Stress);

        var pressureHash = pressure.GetHashCode();
        var stressHash = stress.GetHashCode();

        Assert.That(pressureHash, Is.EqualTo(stressHash));
    }

    [TestCase(-1e-12)]
    [TestCase(double.NaN)]
    public void ApproximatelyEquals_ThrowsForAToleranceThatIsNegativeOrNotANumber(double tolerance)
    {
        var first = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var compare = () => first.ApproximatelyEquals(second, tolerance);

        Assert.That(compare, Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("relativeTolerance"));
    }

    [Test]
    public void ApproximatelyEquals_AcceptsARelativeDifferenceWithinTheDefaultTolerance()
    {
        var first = new PhysicalQuantity(1.0, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(1.0 + 1e-13, PhysicalQuantityType.Voltage);

        var close = first.ApproximatelyEquals(second);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_RejectsARelativeDifferenceBeyondTheDefaultTolerance()
    {
        var first = new PhysicalQuantity(1.0, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(1.1, PhysicalQuantityType.Voltage);

        var close = first.ApproximatelyEquals(second);

        Assert.That(close, Is.False);
    }

    [Test]
    public void ApproximatelyEquals_AcceptsADifferenceOfExactlyTheTolerance()
    {
        var first = new PhysicalQuantity(3, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(4, PhysicalQuantityType.Voltage);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.25);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_UsesTheGivenTolerance()
    {
        var first = new PhysicalQuantity(1.0, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(1.1, PhysicalQuantityType.Voltage);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.2);

        Assert.That(close, Is.True);
    }

    [Test]
    public void ApproximatelyEquals_IsRelativeToTheLargerValue()
    {
        var first = new PhysicalQuantity(100, PhysicalQuantityType.Voltage);
        var second = new PhysicalQuantity(110, PhysicalQuantityType.Voltage);

        var close = first.ApproximatelyEquals(second, relativeTolerance: 0.095);

        Assert.That(close, Is.True);
    }

    [TestCase(double.PositiveInfinity, 1.0)]
    [TestCase(1.0, double.PositiveInfinity)]
    [TestCase(double.PositiveInfinity, double.NegativeInfinity)]
    public void ApproximatelyEquals_IsFalseForAnInfinityAndAnyOtherValue(double first, double second)
    {
        var close = new PhysicalQuantity(first, PhysicalQuantityType.Voltage).ApproximatelyEquals(new PhysicalQuantity(second, PhysicalQuantityType.Voltage));

        Assert.That(close, Is.False);
    }

    [Test]
    public void ApproximatelyEquals_IsFalseForAnotherDimension()
    {
        var voltage = new PhysicalQuantity(1.0, PhysicalQuantityType.Voltage);
        var force = new PhysicalQuantity(1.0, PhysicalQuantityType.Force);

        var close = voltage.ApproximatelyEquals(force);

        Assert.That(close, Is.False);
    }

    [Test]
    public void ApproximatelyEquals_IsFalseForAnotherKindOfTheSameDimension()
    {
        var frequency = new PhysicalQuantity(1.0, PhysicalQuantityType.Frequency);
        var angularVelocity = new PhysicalQuantity(1.0, PhysicalQuantityType.AngularVelocity);

        var close = frequency.ApproximatelyEquals(angularVelocity);

        Assert.That(close, Is.False);
    }

    [TestCase(1.0, 3.0, -1)]
    [TestCase(3.0, 1.0, 1)]
    [TestCase(3.0, 3.0, 0)]
    public void CompareTo_OrdersQuantitiesOfOneTypeByValue(double first, double second, int expected)
    {
        var a = new PhysicalQuantity(first, PhysicalQuantityType.Voltage);
        var b = new PhysicalQuantity(second, PhysicalQuantityType.Voltage);

        var order = a.CompareTo(b);

        Assert.That(order, Is.EqualTo(expected));
    }

    [Test]
    public void Quantities_SortAsObjects()
    {
        var voltages = new object[] { new PhysicalQuantity(3, PhysicalQuantityType.Voltage), new PhysicalQuantity(1, PhysicalQuantityType.Voltage) };

        Array.Sort(voltages);

        Assert.That(voltages[0], Is.EqualTo(new PhysicalQuantity(1, PhysicalQuantityType.Voltage)));
    }

    [Test]
    public void CompareTo_AnObject_PutsAQuantityAfterNothing()
    {
        IComparable voltage = new PhysicalQuantity(1, PhysicalQuantityType.Voltage);

        var order = voltage.CompareTo(null);

        Assert.That(order, Is.GreaterThan(0));
    }

    [Test]
    public void CompareTo_AnObject_ThrowsForWhatIsNoPhysicalQuantity()
    {
        IComparable voltage = new PhysicalQuantity(1, PhysicalQuantityType.Voltage);

        var compare = () => voltage.CompareTo(Voltage.FromVolts(1));

        Assert.That(compare, Throws.ArgumentException.With.Message.StartsWith("Object must be of type PhysicalQuantity."));
    }

    [Test]
    public void CompareTo_ThrowsForAnotherDimension()
    {
        var length = new PhysicalQuantity(5, PhysicalQuantityType.Length);
        var mass = new PhysicalQuantity(3, PhysicalQuantityType.Mass);

        var compare = () => length.CompareTo(mass);

        Assert.That(compare, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot compare Length (m) and Mass (kg): they have different dimensional formulas."));
    }

    [Test]
    public void CompareTo_ThrowsForAnotherKindOfTheSameDimension()
    {
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);
        var angularVelocity = new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity);

        var compare = () => frequency.CompareTo(angularVelocity);

        Assert.That(compare, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot compare Frequency and AngularVelocity: they share their units but are different kinds of quantity."));
    }
}
