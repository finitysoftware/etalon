using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AccelerationTests
{
    [Test]
    public void SIUnit_IsTheMeterPerSecondSquared()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Assert.Multiple(() =>
        {
            Assert.That(acceleration.Value, Is.EqualTo(5.0));
            Assert.That(acceleration.UnitSymbol, Is.EqualTo("m/s²"));
            Assert.That(Acceleration.Symbol, Is.EqualTo("m/s²"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterPerSecondSquared()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(1);

        Assert.That(acceleration.BaseFormula, Is.EqualTo("m·s⁻²"));
    }

    [Test]
    public void Acceleration_IsAngularAccelerationTimesLength()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(2);
        var length = Length.FromMeters(5);

        Acceleration acceleration = angularAcceleration * length;
        Acceleration reversed = length * angularAcceleration;

        Assert.Multiple(() =>
        {
            Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecondSquared, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Acceleration_IsVelocityTimesAngularVelocity()
    {
        var velocity = Velocity.FromMetersPerSecond(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Acceleration acceleration = velocity * angularVelocity;
        Acceleration reversed = angularVelocity * velocity;

        Assert.Multiple(() =>
        {
            Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecondSquared, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Acceleration_IsForceOverMass()
    {
        var force = Force.FromNewtons(10);
        var mass = Mass.FromKilograms(5);

        Acceleration acceleration = force / mass;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void Acceleration_IsPressureOverAreaDensity()
    {
        var pressure = Pressure.FromPascals(10);
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(5);

        Acceleration acceleration = pressure / areaDensity;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void Acceleration_IsSpecificEnergyOverLength()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var length = Length.FromMeters(5);

        Acceleration acceleration = specificEnergy / length;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void Acceleration_IsSpecificPowerOverVelocity()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Acceleration acceleration = specificPower / velocity;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void Acceleration_IsVelocityOverTime()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var time = Time.FromSeconds(5);

        Acceleration acceleration = velocity / time;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }

    [Test]
    public void StandardGravity_IsItsDefiningNumberOfMetersPerSecondSquared()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Acceleration.FromStandardGravity(1).MetersPerSecondSquared, Is.EqualTo(9.80665));
            Assert.That(Acceleration.FromMetersPerSecondSquared(19.6133).StandardGravity, Is.EqualTo(2.0));
            Assert.That(Acceleration.Parse("1 g", CultureInfo.InvariantCulture).MetersPerSecondSquared, Is.EqualTo(9.80665));
        });
    }

    [Test]
    public void FootPerSecondSquared_ConvertsToMetersPerSecondSquared()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Acceleration.FromFeetPerSecondSquared(1).MetersPerSecondSquared, Is.EqualTo(0.3048));
            Assert.That(Acceleration.FromMetersPerSecondSquared(1).FeetPerSecondSquared, Is.EqualTo(3.280839895013123).Within(1e-14));
            Assert.That(Acceleration.Parse("1 ft/s²", CultureInfo.InvariantCulture).MetersPerSecondSquared, Is.EqualTo(0.3048));
        });
    }

    [Test]
    public void Acceleration_IsJerkTimesTime()
    {
        var jerk = Jerk.FromMetersPerSecondCubed(2);
        var time = Time.FromSeconds(5);

        Acceleration acceleration = jerk * time;
        Acceleration reversed = time * jerk;

        Assert.Multiple(() =>
        {
            Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecondSquared, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Acceleration_IsSpecificWeightOverDensity()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        Acceleration acceleration = specificWeight / density;

        Assert.That(acceleration.MetersPerSecondSquared, Is.EqualTo(2.0));
    }
}
