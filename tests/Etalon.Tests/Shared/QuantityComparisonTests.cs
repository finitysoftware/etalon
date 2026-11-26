using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityComparisonTests
{
    [TestCase(1.0, 10.0, true)]
    [TestCase(10.0, 1.0, false)]
    [TestCase(5.0, 5.0, false)]
    public void LessThan_IsTrueOnlyForASmallerValue(double left, double right, bool expected)
    {
        var a = Length.FromMeters(left);
        var b = Length.FromMeters(right);

        var result = a < b;

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(10.0, 1.0, true)]
    [TestCase(1.0, 10.0, false)]
    [TestCase(5.0, 5.0, false)]
    public void GreaterThan_IsTrueOnlyForALargerValue(double left, double right, bool expected)
    {
        var a = Length.FromMeters(left);
        var b = Length.FromMeters(right);

        var result = a > b;

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(1.0, 10.0, true)]
    [TestCase(5.0, 5.0, true)]
    [TestCase(10.0, 1.0, false)]
    public void LessThanOrEqual_IsTrueForASmallerOrEqualValue(double left, double right, bool expected)
    {
        var a = Length.FromMeters(left);
        var b = Length.FromMeters(right);

        var result = a <= b;

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(10.0, 1.0, true)]
    [TestCase(5.0, 5.0, true)]
    [TestCase(1.0, 10.0, false)]
    public void GreaterThanOrEqual_IsTrueForALargerOrEqualValue(double left, double right, bool expected)
    {
        var a = Length.FromMeters(left);
        var b = Length.FromMeters(right);

        var result = a >= b;

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Quantities_SortAsObjects()
    {
        var lengths = new object[] { Length.FromMeters(3), Length.FromMeters(1), Length.FromMeters(2) };

        Array.Sort(lengths);

        Assert.That(lengths, Is.EqualTo(new object[] { Length.FromMeters(1), Length.FromMeters(2), Length.FromMeters(3) }));
    }

    [Test]
    public void CompareTo_AnObject_PutsAQuantityAfterNothing()
    {
        IComparable length = Length.FromMeters(1);

        var order = length.CompareTo(null);

        Assert.That(order, Is.GreaterThan(0));
    }

    [Test]
    public void CompareTo_AnObject_ThrowsForAnotherQuantity()
    {
        IComparable length = Length.FromMeters(1);

        var compare = () => length.CompareTo(Mass.FromKilograms(1));

        Assert.That(compare, Throws.ArgumentException.With.Message.StartsWith("Object must be of type Length."));
    }

    [Test]
    public void CompareTo_SortsByValue()
    {
        var lengths = new List<Length> { Length.FromMeters(5), Length.FromMeters(1), Length.FromMeters(3) };

        lengths.Sort();

        Assert.That(lengths.Select(length => length.Meters), Is.EqualTo(new[] { 1.0, 3.0, 5.0 }));
    }
}
