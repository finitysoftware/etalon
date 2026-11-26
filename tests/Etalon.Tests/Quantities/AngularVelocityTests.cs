using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AngularVelocityTests
{
    [Test]
    public void SIUnit_IsTheRadianPerSecond()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(angularVelocity.Value, Is.EqualTo(5.0));
            Assert.That(angularVelocity.UnitSymbol, Is.EqualTo("rad/s"));
            Assert.That(AngularVelocity.Symbol, Is.EqualTo("rad/s"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecond()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(1);

        Assert.That(angularVelocity.BaseFormula, Is.EqualTo("s⁻¹"));
    }

    [Test]
    public void RevolutionPerMinute_IsPiOverThirtyRadiansPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AngularVelocity.FromRevolutionsPerMinute(1).RadiansPerSecond, Is.EqualTo(0.10471975511965978));
            Assert.That(AngularVelocity.FromRadiansPerSecond(1).RevolutionsPerMinute, Is.EqualTo(9.54929658551372).Within(1e-12));
            Assert.That(AngularVelocity.Parse("1 rpm", CultureInfo.InvariantCulture).RadiansPerSecond, Is.EqualTo(0.10471975511965978).Within(1e-13));
        });
    }

    [Test]
    public void DegreePerSecond_ConvertsToRadiansPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AngularVelocity.FromDegreesPerSecond(1).RadiansPerSecond, Is.EqualTo(0.017453292519943295).Within(1e-14));
            Assert.That(AngularVelocity.FromRadiansPerSecond(1).DegreesPerSecond, Is.EqualTo(57.29577951308232).Within(1e-11));
            Assert.That(AngularVelocity.Parse("1 °/s", CultureInfo.InvariantCulture).RadiansPerSecond, Is.EqualTo(0.017453292519943295).Within(1e-14));
        });
    }

    [Test]
    public void AngularVelocity_IsAngularAccelerationTimesTime()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(2);
        var time = Time.FromSeconds(5);

        AngularVelocity angularVelocity = angularAcceleration * time;
        AngularVelocity reversed = time * angularAcceleration;

        Assert.Multiple(() =>
        {
            Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.RadiansPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AngularVelocity_IsAngularWavenumberTimesVelocity()
    {
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        AngularVelocity angularVelocity = angularWavenumber * velocity;
        AngularVelocity reversed = velocity * angularWavenumber;

        Assert.Multiple(() =>
        {
            Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.RadiansPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AngularVelocity_IsAccelerationOverVelocity()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        AngularVelocity angularVelocity = acceleration / velocity;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsAngleOverTime()
    {
        var angle = Angle.FromRadians(10);
        var time = Time.FromSeconds(5);

        AngularVelocity angularVelocity = angle / time;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsAngularMomentumOverMomentOfInertia()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(5);

        AngularVelocity angularVelocity = angularMomentum / momentOfInertia;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsEnergyOverAngularMomentum()
    {
        var energy = Energy.FromJoules(10);
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(5);

        AngularVelocity angularVelocity = energy / angularMomentum;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsForceOverMomentum()
    {
        var force = Force.FromNewtons(10);
        var momentum = Momentum.FromNewtonSeconds(5);

        AngularVelocity angularVelocity = force / momentum;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsPowerOverTorque()
    {
        var power = Power.FromWatts(10);
        var torque = Torque.FromNewtonMeters(5);

        AngularVelocity angularVelocity = power / torque;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsVoltageOverMagneticFlux()
    {
        var voltage = Voltage.FromVolts(10);
        var magneticFlux = MagneticFlux.FromWebers(5);

        AngularVelocity angularVelocity = voltage / magneticFlux;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void FromPeriod_IsTwoPiOverThePeriod()
    {
        var period = Period.FromSeconds(2);

        AngularVelocity angularVelocity = AngularVelocity.FromPeriod(period);

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(Math.PI).Within(1e-13));
    }

    [Test]
    public void FromPeakCurrent_IsThePeakCurrentOverThePeakCharge()
    {
        var peakCurrent = ElectricCurrent.FromAmperes(10);
        var peakCharge = Charge.FromCoulombs(5);

        AngularVelocity angularVelocity = AngularVelocity.FromPeakCurrent(peakCurrent, peakCharge);

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void FromPeakFlowRate_IsThePeakFlowRateOverThePeakVolume()
    {
        var peakFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(10);
        var peakVolume = Volume.FromCubicMeters(5);

        AngularVelocity angularVelocity = AngularVelocity.FromPeakFlowRate(peakFlowRate, peakVolume);

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void ToFrequency_DividesByTwoPi()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(1);

        Frequency frequency = angularVelocity.ToFrequency();

        Assert.That(frequency.Hertz, Is.EqualTo(0.15915494309189535).Within(1e-13));
    }

    [Test]
    public void AngularVelocity_GetsNoOperatorFromUnitsAlone()
    {
        var missing = typeof(AngularVelocity).GetMethod("op_Multiply", new[] { typeof(AngularVelocity), typeof(Energy) });
        var neighbour = typeof(Frequency).GetMethod("op_Multiply", new[] { typeof(Frequency), typeof(Energy) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void AngularVelocity_GetsNoSquareFromUnitsAlone()
    {
        var missing = typeof(AngularVelocity).GetMethod("Pow2", Type.EmptyTypes);
        var neighbour = typeof(Length).GetMethod("Pow2", Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [TestCase(typeof(AngularVelocity), "AsFrequency", typeof(AngularVelocity), "ToFrequency")]
    [TestCase(typeof(AngularVelocity), "AsDecayConstant", typeof(Frequency), "AsDecayConstant")]
    [TestCase(typeof(Frequency), "AsAngularVelocity", typeof(Frequency), "ToAngularVelocity")]
    public void AngularVelocity_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void AngularVelocity_IsVelocityOverLength()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var length = Length.FromMeters(5);

        AngularVelocity angularVelocity = velocity / length;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsReactanceOverInductance()
    {
        var reactance = Reactance.FromOhms(10);
        var inductance = Inductance.FromHenries(5);

        AngularVelocity angularVelocity = reactance / inductance;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularVelocity_IsSusceptanceOverCapacitance()
    {
        var susceptance = Susceptance.FromSiemens(10);
        var capacitance = Capacitance.FromFarads(5);

        AngularVelocity angularVelocity = susceptance / capacitance;

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(2.0));
    }
}
