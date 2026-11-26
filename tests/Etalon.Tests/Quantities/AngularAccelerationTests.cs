using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AngularAccelerationTests
{
    [Test]
    public void SIUnit_IsTheRadianPerSecondSquared()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(5);

        Assert.Multiple(() =>
        {
            Assert.That(angularAcceleration.Value, Is.EqualTo(5.0));
            Assert.That(angularAcceleration.UnitSymbol, Is.EqualTo("rad/s²"));
            Assert.That(AngularAcceleration.Symbol, Is.EqualTo("rad/s²"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecondSquared()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(1);

        Assert.That(angularAcceleration.BaseFormula, Is.EqualTo("s⁻²"));
    }

    [Test]
    public void AngularAcceleration_IsAccelerationOverLength()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var length = Length.FromMeters(5);

        AngularAcceleration angularAcceleration = acceleration / length;

        Assert.That(angularAcceleration.RadiansPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularAcceleration_IsAngularVelocityOverTime()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(10);
        var time = Time.FromSeconds(5);

        AngularAcceleration angularAcceleration = angularVelocity / time;

        Assert.That(angularAcceleration.RadiansPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularAcceleration_IsTorqueOverMomentOfInertia()
    {
        var torque = Torque.FromNewtonMeters(10);
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(5);

        AngularAcceleration angularAcceleration = torque / momentOfInertia;

        Assert.That(angularAcceleration.RadiansPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void ToFrequencyDrift_DividesByTwoPi()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(1);

        FrequencyDrift frequencyDrift = angularAcceleration.ToFrequencyDrift();

        Assert.That(frequencyDrift.HertzPerSecond, Is.EqualTo(0.15915494309189535).Within(1e-13));
    }

    [Test]
    public void AngularAcceleration_GetsNoSquareRootFromUnitsAlone()
    {
        var missing = typeof(AngularAcceleration).GetMethod("Sqrt", Type.EmptyTypes);
        var neighbour = typeof(Area).GetMethod("Sqrt", Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
