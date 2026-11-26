using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>What each library does with a value that is not a finite number, and with a division by zero.</summary>
[TestFixture]
public class NonFiniteTests
{
    [Test]
    public void NotANumber_IsRefusedByUnitsNet_AndHeldByEtalon()
    {
        var unitsNet = () => Un.Length.FromMeters(double.NaN);
        var unitsNetAtRuntime = () => Un.Quantity.From(double.NaN, Un.Units.LengthUnit.Meter);

        Assert.Multiple(() =>
        {
            Assert.That(unitsNet, Throws.ArgumentException.With.Message.Contains("NaN is not a valid number"));
            Assert.That(unitsNetAtRuntime, Throws.ArgumentException);
            Assert.That(Length.FromMeters(double.NaN).Meters, Is.NaN);
            Assert.That(new PhysicalQuantity(double.NaN, PhysicalQuantityType.Length).Value, Is.NaN);
        });
    }

    [Test]
    public void Infinity_IsRefusedByUnitsNet_AndHeldByEtalon()
    {
        var unitsNet = () => Un.Length.FromMeters(double.PositiveInfinity);

        Assert.Multiple(() =>
        {
            Assert.That(unitsNet, Throws.ArgumentException.With.Message.Contains("Infinity is not a valid number"));
            Assert.That(Length.FromMeters(double.PositiveInfinity).Meters, Is.EqualTo(double.PositiveInfinity));
        });
    }

    [Test]
    public void DividingByZero_ThrowsInUnitsNetWhereTheResultIsAQuantity_AndIsInfinityInEtalon()
    {
        var byNumber = () => Un.Length.FromMeters(1) / 0.0;
        var byQuantity = () => Un.Length.FromMeters(1) / Un.Duration.Zero;

        Assert.Multiple(() =>
        {
            Assert.That(byNumber, Throws.ArgumentException);
            Assert.That(byQuantity, Throws.ArgumentException);
            Assert.That((Length.FromMeters(1) / 0.0).Meters, Is.EqualTo(double.PositiveInfinity));
            Assert.That((Length.FromMeters(1) / Time.FromSeconds(0)).MetersPerSecond, Is.EqualTo(double.PositiveInfinity));
            Assert.That((new PhysicalQuantity(1, PhysicalQuantityType.Length) / new PhysicalQuantity(0, PhysicalQuantityType.Time)).Value, Is.EqualTo(double.PositiveInfinity));
        });
    }

    [Test]
    public void DividingByAZeroOfTheSameQuantity_IsInfinityInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.FromMeters(1) / Un.Length.Zero, Is.EqualTo(double.PositiveInfinity));
            Assert.That((Length.FromMeters(1) / Length.FromMeters(0)).DecimalFractions, Is.EqualTo(double.PositiveInfinity));
        });
    }
}
