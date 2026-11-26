using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VelocityTests
{
    [Test]
    public void SIUnit_IsTheMeterPerSecond()
    {
        var velocity = Velocity.FromMetersPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(velocity.Value, Is.EqualTo(5.0));
            Assert.That(velocity.UnitSymbol, Is.EqualTo("m/s"));
            Assert.That(Velocity.Symbol, Is.EqualTo("m/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterPerSecond()
    {
        var velocity = Velocity.FromMetersPerSecond(1);

        Assert.That(velocity.BaseFormula, Is.EqualTo("m·s⁻¹"));
    }

    [Test]
    public void KilometerPerHour_ConvertsToMetersPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromKilometersPerHour(1).MetersPerSecond, Is.EqualTo(0.2777777777777778).Within(1e-13));
            Assert.That(Velocity.FromMetersPerSecond(1).KilometersPerHour, Is.EqualTo(3.6).Within(1e-12));
            Assert.That(Velocity.Parse("1 km/h", CultureInfo.InvariantCulture).MetersPerSecond, Is.EqualTo(0.2777777777777778).Within(1e-13));
        });
    }

    [Test]
    public void KilometerPerHour_IsExactlyAThousandMetersInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromKilometersPerHour(7).MetersPerSecond, Is.EqualTo(7000.0 / 3600.0));
            Assert.That(Velocity.FromMetersPerSecond(10).KilometersPerHour, Is.EqualTo(36.0));
        });
    }

    [Test]
    public void MilePerHour_ConvertsToMetersPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromMilesPerHour(1).MetersPerSecond, Is.EqualTo(0.44704));
            Assert.That(Velocity.FromMetersPerSecond(1).MilesPerHour, Is.EqualTo(2.2369362920544025).Within(1e-12));
            Assert.That(Velocity.Parse("1 mph", CultureInfo.InvariantCulture).MetersPerSecond, Is.EqualTo(0.44704));
        });
    }

    [Test]
    public void Knot_ConvertsToMetersPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromKnots(1).MetersPerSecond, Is.EqualTo(0.5144444444444445).Within(1e-15));
            Assert.That(Velocity.FromMetersPerSecond(1).Knots, Is.EqualTo(1.9438444924406046).Within(1e-12));
            Assert.That(Velocity.Parse("1 kn", CultureInfo.InvariantCulture).MetersPerSecond, Is.EqualTo(0.5144444444444445).Within(1e-15));
        });
    }

    [Test]
    public void Knot_IsExactlyANauticalMileInAnHour()
    {
        Assert.That(Velocity.FromKnots(3).MetersPerSecond, Is.EqualTo(3.0 * 1852.0 / 3600.0));
    }

    [Test]
    public void FootPerSecond_ConvertsToMetersPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromFeetPerSecond(1).MetersPerSecond, Is.EqualTo(0.3048));
            Assert.That(Velocity.FromMetersPerSecond(1).FeetPerSecond, Is.EqualTo(3.2808398950131235).Within(1e-12));
            Assert.That(Velocity.Parse("1 ft/s", CultureInfo.InvariantCulture).MetersPerSecond, Is.EqualTo(0.3048));
        });
    }

    [Test]
    public void Velocity_IsAccelerationTimesTime()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(2);
        var time = Time.FromSeconds(5);

        Velocity velocity = acceleration * time;
        Velocity reversed = time * acceleration;

        Assert.Multiple(() =>
        {
            Assert.That(velocity.MetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Velocity_IsLengthTimesAngularVelocity()
    {
        var length = Length.FromMeters(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Velocity velocity = length * angularVelocity;
        Velocity reversed = angularVelocity * length;

        Assert.Multiple(() =>
        {
            Assert.That(velocity.MetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Velocity_IsAccelerationOverAngularVelocity()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Velocity velocity = acceleration / angularVelocity;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsAngularVelocityOverAngularWavenumber()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(10);
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(5);

        Velocity velocity = angularVelocity / angularWavenumber;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsCurrentDensityOverChargeDensity()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(10);
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(5);

        Velocity velocity = currentDensity / chargeDensity;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsElectricCurrentOverLinearChargeDensity()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(5);

        Velocity velocity = electricCurrent / linearChargeDensity;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsElectricFieldOverMagneticField()
    {
        var electricField = ElectricField.FromVoltsPerMeter(10);
        var magneticField = MagneticField.FromTeslas(5);

        Velocity velocity = electricField / magneticField;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsEnergyOverMomentum()
    {
        var energy = Energy.FromJoules(10);
        var momentum = Momentum.FromNewtonSeconds(5);

        Velocity velocity = energy / momentum;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsFrequencyOverWavenumber()
    {
        var frequency = Frequency.FromHertz(10);
        var wavenumber = Wavenumber.FromReciprocalMeters(5);

        Velocity velocity = frequency / wavenumber;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsLengthOverTime()
    {
        var length = Length.FromMeters(10);
        var time = Time.FromSeconds(5);

        Velocity velocity = length / time;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsMomentumOverMass()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var mass = Mass.FromKilograms(5);

        Velocity velocity = momentum / mass;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsPowerOverForce()
    {
        var power = Power.FromWatts(10);
        var force = Force.FromNewtons(5);

        Velocity velocity = power / force;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsSpecificEnergyOverVelocity()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var speed = Velocity.FromMetersPerSecond(5);

        Velocity velocity = specificEnergy / speed;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsSpecificPowerOverAcceleration()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Velocity velocity = specificPower / acceleration;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsVolumeFlowRateOverArea()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(10);
        var area = Area.FromSquareMeters(5);

        Velocity velocity = volumeFlowRate / area;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void Velocity_IsTheSquareRootOfSpecificEnergy()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(25);

        Velocity velocity = specificEnergy.Sqrt();

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void Velocity_IsWavelengthTimesFrequency()
    {
        var wavelength = Wavelength.FromMeters(2);
        var frequency = Frequency.FromHertz(5);

        Velocity velocity = wavelength * frequency;
        Velocity reversed = frequency * wavelength;

        Assert.Multiple(() =>
        {
            Assert.That(velocity.MetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.MetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Velocity_IsWavelengthOverPeriod()
    {
        var wavelength = Wavelength.FromMeters(10);
        var period = Period.FromSeconds(5);

        Velocity velocity = wavelength / period;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void FootPerMinute_IsAFootInSixtySeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Velocity.FromFeetPerMinute(3).MetersPerSecond, Is.EqualTo(0.01524));
            Assert.That(Velocity.FromMetersPerSecond(0.00508).FeetPerMinute, Is.EqualTo(1.0).Within(1e-12));
            Assert.That(Velocity.Parse("3 ft/min", CultureInfo.InvariantCulture).MetersPerSecond, Is.EqualTo(0.01524));
        });
    }

    [Test]
    public void Velocity_IsForceOverDampingCoefficient()
    {
        var force = Force.FromNewtons(10);
        var dampingCoefficient = DampingCoefficient.FromNewtonSecondsPerMeter(5);

        Velocity velocity = force / dampingCoefficient;

        Assert.That(velocity.MetersPerSecond, Is.EqualTo(2.0));
    }
}
