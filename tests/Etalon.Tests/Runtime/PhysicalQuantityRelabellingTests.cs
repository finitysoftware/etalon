using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityRelabellingTests
{
    [Test]
    public void Identify_OfExponentOne_IsItsOwnType()
    {
        var stress = new PhysicalQuantity(5, PhysicalQuantityType.Stress);

        var identified = stress.Identify();

        Assert.That(identified, Is.EqualTo(PhysicalQuantityType.Stress));
    }

    [TestCase(2, PhysicalQuantityType.Area)]
    [TestCase(3, PhysicalQuantityType.Volume)]
    public void Identify_OfAPower_IsTheTypeOfItsDimension(int exponent, PhysicalQuantityType expected)
    {
        var poweredLength = new PhysicalQuantity(25, PhysicalQuantityType.Length, exponent);

        var identified = poweredLength.Identify();

        Assert.That(identified, Is.EqualTo(expected));
    }

    [Test]
    public void Identify_OfADimensionWithoutAType_IsNull()
    {
        var poweredPower = new PhysicalQuantity(1, PhysicalQuantityType.Power, exponent: 99);

        var identified = poweredPower.Identify();

        Assert.That(identified, Is.Null);
    }

    [Test]
    public void Normalize_RelabelsAPowerAsTheTypeOfItsDimension()
    {
        var squaredLength = new PhysicalQuantity(25, PhysicalQuantityType.Length, exponent: 2);

        var normalized = squaredLength.Normalize();

        Assert.That((normalized.Value, normalized.Type, normalized.Exponent), Is.EqualTo((25.0, PhysicalQuantityType.Area, 1)));
    }

    [Test]
    public void Normalize_KeepsADimensionWithoutAType()
    {
        var poweredPower = new PhysicalQuantity(1, PhysicalQuantityType.Power, exponent: 99);

        var normalized = poweredPower.Normalize();

        Assert.That((normalized.Value, normalized.Type, normalized.Exponent), Is.EqualTo((1.0, PhysicalQuantityType.Power, 99)));
    }

    [Test]
    public void Normalize_KeepsAPowerWhoseUnitsBelongToTwoKinds()
    {
        var perSecond = new PhysicalQuantity(2, PhysicalQuantityType.Time, exponent: -1);

        var normalized = perSecond.Normalize();

        Assert.That((normalized.Value, normalized.Type, normalized.Exponent), Is.EqualTo((2.0, PhysicalQuantityType.Time, -1)));
    }

    [TestCase(PhysicalQuantityType.AngularVelocity, -1)]
    [TestCase(PhysicalQuantityType.AngularWavenumber, -3)]
    [TestCase(PhysicalQuantityType.Curvature, -2)]
    public void Normalize_KeepsAPowerOfAKindOfItsOwn(PhysicalQuantityType kind, int exponent)
    {
        var power = new PhysicalQuantity(2, kind, exponent);

        var normalized = power.Normalize();

        Assert.That((normalized.Value, normalized.Type, normalized.Exponent), Is.EqualTo((2.0, kind, exponent)));
    }

    [Test]
    public void As_ThrowsForAPowerOfAKindRelabelledAsAnotherKind()
    {
        var squaredAngularVelocity = new PhysicalQuantity(9, PhysicalQuantityType.AngularVelocity, exponent: 2);

        var relabel = () => squaredAngularVelocity.As(PhysicalQuantityType.FrequencyDrift);

        Assert.That(relabel, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot reinterpret AngularVelocity^2 as FrequencyDrift: they share their units but are different kinds of quantity."));
    }

    [Test]
    public void As_RelabelsAsAnotherTypeOfTheSameDimension()
    {
        var pressure = new PhysicalQuantity(100000, PhysicalQuantityType.Pressure);

        var stress = pressure.As(PhysicalQuantityType.Stress);

        Assert.That((stress.Value, stress.Type, stress.Exponent), Is.EqualTo((100000.0, PhysicalQuantityType.Stress, 1)));
    }

    [Test]
    public void As_RelabelsAsAPowerOfATypeWhoseDimensionDividesItsOwn()
    {
        var area = new PhysicalQuantity(9, PhysicalQuantityType.Area);

        var squaredLength = area.As(PhysicalQuantityType.Length);

        Assert.That((squaredLength.Value, squaredLength.Type, squaredLength.Exponent), Is.EqualTo((9.0, PhysicalQuantityType.Length, 2)));
    }

    [Test]
    public void As_ThrowsForAnotherDimension()
    {
        var voltage = new PhysicalQuantity(5, PhysicalQuantityType.Voltage);

        var relabel = () => voltage.As(PhysicalQuantityType.Force);

        Assert.That(relabel, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void As_ThrowsForAnotherKindOfTheSameDimension()
    {
        var frequency = new PhysicalQuantity(1, PhysicalQuantityType.Frequency);

        var relabel = () => frequency.As(PhysicalQuantityType.AngularVelocity);

        Assert.That(relabel, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot reinterpret Frequency as AngularVelocity: they share their units but are different kinds of quantity."));
    }

    [TestCase(PhysicalQuantityType.Frequency, PhysicalQuantityType.Time, "Cannot reinterpret Frequency as Time^-1: that would forget which kind of quantity it is.")]
    [TestCase(PhysicalQuantityType.AngularVelocity, PhysicalQuantityType.Time, "Cannot reinterpret AngularVelocity as Time^-1: that would forget which kind of quantity it is.")]
    [TestCase(PhysicalQuantityType.Angle, PhysicalQuantityType.Dimensionless, "Cannot reinterpret Angle as Dimensionless: that would forget which kind of quantity it is.")]
    public void As_ThrowsWhereTheNewNameWouldForgetTheKind(PhysicalQuantityType source, PhysicalQuantityType target, string message)
    {
        var quantity = new PhysicalQuantity(50, source);

        var relabel = () => quantity.As(target);

        Assert.That(relabel, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(message));
    }

    [Test]
    public void As_RelabelsAPowerAsAnotherPowerWhereTheUnitsBelongToTwoKinds()
    {
        var perSecondSquared = new PhysicalQuantity(4, PhysicalQuantityType.Time, exponent: -2);

        var squaredFrequency = perSecondSquared.As(PhysicalQuantityType.Frequency);

        Assert.That((squaredFrequency.Value, squaredFrequency.Type, squaredFrequency.Exponent), Is.EqualTo((4.0, PhysicalQuantityType.Frequency, 2)));
    }

    [Test]
    public void As_ThrowsForADimensionlessQuantity()
    {
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var relabel = () => ratio.As(PhysicalQuantityType.Length);

        Assert.That(relabel, Throws.TypeOf<InvalidOperationException>());
    }
}
