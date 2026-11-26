using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityRuntimeCastTests
{
    [Test]
    public void ConversionToPhysicalQuantity_KeepsTheValue()
    {
        var length = Length.FromMeters(12);

        PhysicalQuantity runtime = length;

        Assert.That(runtime.Value, Is.EqualTo(12.0));
    }

    [Test]
    public void ConversionToPhysicalQuantity_KeepsTheType()
    {
        var length = Length.FromMeters(12);

        PhysicalQuantity runtime = length;

        Assert.That(runtime.Type, Is.EqualTo(PhysicalQuantityType.Length));
    }

    [Test]
    public void ConversionToPhysicalQuantity_HasTheExponentOne()
    {
        var length = Length.FromMeters(12);

        PhysicalQuantity runtime = length;

        Assert.That(runtime.Exponent, Is.EqualTo(1));
    }

    [Test]
    public void CastFromPhysicalQuantity_KeepsTheValue()
    {
        var runtime = new PhysicalQuantity(12, PhysicalQuantityType.Length);

        var length = (Length)runtime;

        Assert.That(length.Meters, Is.EqualTo(12.0));
    }

    [Test]
    public void CastFromPhysicalQuantity_ThrowsForAnotherDimension()
    {
        PhysicalQuantity mass = Mass.FromKilograms(3);

        var cast = () => (Length)mass;

        Assert.That(cast, Throws.TypeOf<InvalidCastException>().With.Message.EqualTo("Cannot cast Mass (kg) to Length (m)."));
    }

    [Test]
    public void CastFromPhysicalQuantity_AcceptsAnotherQuantityOfTheSameDimension()
    {
        var pressure = new PhysicalQuantity(100, PhysicalQuantityType.Pressure);

        var stress = (Stress)pressure;

        Assert.That(stress.Pascals, Is.EqualTo(100.0));
    }

    [Test]
    public void CastFromPhysicalQuantity_ThrowsForAnotherKindOfTheSameDimension()
    {
        PhysicalQuantity luminousIntensity = LuminousIntensity.FromCandelas(1);

        var cast = () => (LuminousFlux)luminousIntensity;

        Assert.That(cast, Throws.TypeOf<InvalidCastException>().With.Message.EqualTo(
            "Cannot cast LuminousIntensity to LuminousFlux: they share their units but are different kinds of quantity."));
    }

    [Test]
    public void CastFromPhysicalQuantity_NamesTheConversionBetweenTwoKinds()
    {
        PhysicalQuantity frequency = Frequency.FromHertz(1);

        var cast = () => (AngularVelocity)frequency;

        Assert.That(cast, Throws.TypeOf<InvalidCastException>().With.Message.EqualTo(
            "Cannot cast Frequency to AngularVelocity: they share their units but are different kinds of quantity. " +
            "Cast to Frequency and call ToAngularVelocity()."));
    }

    [Test]
    public void CastFromPhysicalQuantity_ThrowsForAPowerOfAKindCastToAnotherKind()
    {
        var squaredAngularVelocity = new PhysicalQuantity(9, PhysicalQuantityType.AngularVelocity, exponent: 2);

        var cast = () => (FrequencyDrift)squaredAngularVelocity;

        Assert.That(cast, Throws.TypeOf<InvalidCastException>().With.Message.EqualTo(
            "Cannot cast AngularVelocity^2 to FrequencyDrift: they share their units but are different kinds of quantity."));
    }

    [Test]
    public void CastFromPhysicalQuantity_AcceptsAPowerOfAnotherQuantityAsAnyKind()
    {
        var perSecond = new PhysicalQuantity(2, PhysicalQuantityType.Time, exponent: -1);

        var angularVelocity = (AngularVelocity)perSecond;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void CastFromPhysicalQuantity_AcceptsAPowerWithTheSameDimension()
    {
        var squaredLength = new PhysicalQuantity(9, PhysicalQuantityType.Length, exponent: 2);

        var area = (Area)squaredLength;

        Assert.That(area.SquareMeters, Is.EqualTo(9.0));
    }
}
