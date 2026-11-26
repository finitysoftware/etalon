using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MomentumTests
{
    [Test]
    public void SIUnit_IsTheNewtonSecond()
    {
        var momentum = Momentum.FromNewtonSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(momentum.Value, Is.EqualTo(5.0));
            Assert.That(momentum.UnitSymbol, Is.EqualTo("N·s"));
            Assert.That(Momentum.Symbol, Is.EqualTo("N·s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterPerSecond()
    {
        var momentum = Momentum.FromNewtonSeconds(1);

        Assert.That(momentum.BaseFormula, Is.EqualTo("kg·m·s⁻¹"));
    }

    [Test]
    public void Momentum_IsAngularMomentumTimesAngularWavenumber()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(2);
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(5);

        Momentum momentum = angularMomentum * angularWavenumber;
        Momentum reversed = angularWavenumber * angularMomentum;

        Assert.Multiple(() =>
        {
            Assert.That(momentum.NewtonSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Momentum_IsForceTimesTime()
    {
        var force = Force.FromNewtons(2);
        var time = Time.FromSeconds(5);

        Momentum momentum = force * time;
        Momentum reversed = time * force;

        Assert.Multiple(() =>
        {
            Assert.That(momentum.NewtonSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Momentum_IsMassTimesVelocity()
    {
        var mass = Mass.FromKilograms(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        Momentum momentum = mass * velocity;
        Momentum reversed = velocity * mass;

        Assert.Multiple(() =>
        {
            Assert.That(momentum.NewtonSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Momentum_IsPhysicalActionTimesWavenumber()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(2);
        var wavenumber = Wavenumber.FromReciprocalMeters(5);

        Momentum momentum = physicalAction * wavenumber;
        Momentum reversed = wavenumber * physicalAction;

        Assert.Multiple(() =>
        {
            Assert.That(momentum.NewtonSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Momentum_IsAngularMomentumOverLength()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var length = Length.FromMeters(5);

        Momentum momentum = angularMomentum / length;

        Assert.That(momentum.NewtonSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Momentum_IsEnergyOverVelocity()
    {
        var energy = Energy.FromJoules(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Momentum momentum = energy / velocity;

        Assert.That(momentum.NewtonSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Momentum_IsForceOverAngularVelocity()
    {
        var force = Force.FromNewtons(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Momentum momentum = force / angularVelocity;

        Assert.That(momentum.NewtonSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Momentum_IsPhysicalActionOverWavelength()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(10);
        var wavelength = Wavelength.FromMeters(5);

        Momentum momentum = physicalAction / wavelength;

        Assert.That(momentum.NewtonSeconds, Is.EqualTo(2.0));
    }
}
