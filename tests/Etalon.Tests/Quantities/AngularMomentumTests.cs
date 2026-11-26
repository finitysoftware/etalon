using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AngularMomentumTests
{
    [Test]
    public void SIUnit_IsTheNewtonMeterSecond()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(angularMomentum.Value, Is.EqualTo(5.0));
            Assert.That(angularMomentum.UnitSymbol, Is.EqualTo("N·m·s"));
            Assert.That(AngularMomentum.Symbol, Is.EqualTo("N·m·s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecond()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(1);

        Assert.That(angularMomentum.BaseFormula, Is.EqualTo("kg·m²·s⁻¹"));
    }

    [Test]
    public void AngularMomentum_IsMomentOfInertiaTimesAngularVelocity()
    {
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        AngularMomentum angularMomentum = momentOfInertia * angularVelocity;
        AngularMomentum reversed = angularVelocity * momentOfInertia;

        Assert.Multiple(() =>
        {
            Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeterSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AngularMomentum_IsTorqueTimesTime()
    {
        var torque = Torque.FromNewtonMeters(2);
        var time = Time.FromSeconds(5);

        AngularMomentum angularMomentum = torque * time;
        AngularMomentum reversed = time * torque;

        Assert.Multiple(() =>
        {
            Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeterSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AngularMomentum_IsEnergyOverAngularVelocity()
    {
        var energy = Energy.FromJoules(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        AngularMomentum angularMomentum = energy / angularVelocity;

        Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularMomentum_IsMomentumOverAngularWavenumber()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(5);

        AngularMomentum angularMomentum = momentum / angularWavenumber;

        Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void ToPhysicalAction_MultipliesByTwoPi()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(1);

        PhysicalAction physicalAction = angularMomentum.ToPhysicalAction();

        Assert.That(physicalAction.JouleSeconds, Is.EqualTo(6.283185307179586).Within(1e-12));
    }

    [Test]
    public void AngularMomentum_IsMomentumTimesLength()
    {
        var momentum = Momentum.FromNewtonSeconds(2);
        var length = Length.FromMeters(5);

        AngularMomentum angularMomentum = momentum * length;
        AngularMomentum reversed = length * momentum;

        Assert.Multiple(() =>
        {
            Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeterSeconds, Is.EqualTo(10.0));
        });
    }
}
