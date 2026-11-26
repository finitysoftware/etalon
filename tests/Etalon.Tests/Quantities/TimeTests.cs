using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TimeTests
{
    [Test]
    public void SIUnit_IsTheSecond()
    {
        var time = Time.FromSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(time.Value, Is.EqualTo(5.0));
            Assert.That(time.UnitSymbol, Is.EqualTo("s"));
            Assert.That(Time.Symbol, Is.EqualTo("s"));
        });
    }

    [Test]
    public void BaseFormula_IsSecond()
    {
        var time = Time.FromSeconds(1);

        Assert.That(time.BaseFormula, Is.EqualTo("s"));
    }

    [Test]
    public void Minute_IsSixtySeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Time.FromMinutes(1).Seconds, Is.EqualTo(60.0));
            Assert.That(Time.FromSeconds(1).Minutes, Is.EqualTo(0.016666666666666666).Within(1e-14));
            Assert.That(Time.Parse("1 min", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(60.0));
        });
    }

    [Test]
    public void Hour_IsThreeThousandSixHundredSeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Time.FromHours(1).Seconds, Is.EqualTo(3600.0));
            Assert.That(Time.FromSeconds(1).Hours, Is.EqualTo(0.0002777777777777778).Within(1e-16));
            Assert.That(Time.Parse("1 h", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(3600.0));
        });
    }

    [Test]
    public void Day_ConvertsToSeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Time.FromDays(1).Seconds, Is.EqualTo(86400.0));
            Assert.That(Time.FromSeconds(1).Days, Is.EqualTo(1.1574074074074073e-5).Within(1e-17));
            Assert.That(Time.Parse("1 d", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(86400.0));
        });
    }

    [Test]
    public void Week_ConvertsToSeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Time.FromWeeks(1).Seconds, Is.EqualTo(604800.0));
            Assert.That(Time.FromSeconds(1).Weeks, Is.EqualTo(1.6534391534391535e-6).Within(1e-18));
            Assert.That(Time.Parse("1 wk", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(604800.0));
        });
    }

    [Test]
    public void Year_ConvertsToSeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Time.FromYears(1).Seconds, Is.EqualTo(31557600.0));
            Assert.That(Time.FromSeconds(1).Years, Is.EqualTo(3.168808781402895e-8).Within(1e-20));
            Assert.That(Time.Parse("1 yr", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(31557600.0));
        });
    }

    [Test]
    public void Time_IsResistanceTimesCapacitance()
    {
        var resistance = Resistance.FromOhms(2);
        var capacitance = Capacitance.FromFarads(5);

        Time time = resistance * capacitance;
        Time reversed = capacitance * resistance;

        Assert.Multiple(() =>
        {
            Assert.That(time.Seconds, Is.EqualTo(10.0));
            Assert.That(reversed.Seconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Time_IsAbsorbedDoseOverAbsorbedDoseRate()
    {
        var absorbedDose = AbsorbedDose.FromGrays(10);
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(5);

        Time time = absorbedDose / absorbedDoseRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsAngleOverAngularVelocity()
    {
        var angle = Angle.FromRadians(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Time time = angle / angularVelocity;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsAngularMomentumOverTorque()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var torque = Torque.FromNewtonMeters(5);

        Time time = angularMomentum / torque;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsAngularVelocityOverAngularAcceleration()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(10);
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(5);

        Time time = angularVelocity / angularAcceleration;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsChargeOverElectricCurrent()
    {
        var charge = Charge.FromCoulombs(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Time time = charge / electricCurrent;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsDoseEquivalentOverDoseEquivalentRate()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(10);
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(5);

        Time time = doseEquivalent / doseEquivalentRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsEnergyOverPower()
    {
        var energy = Energy.FromJoules(10);
        var power = Power.FromWatts(5);

        Time time = energy / power;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsFrequencyOverFrequencyDrift()
    {
        var frequency = Frequency.FromHertz(10);
        var frequencyDrift = FrequencyDrift.FromHertzPerSecond(5);

        Time time = frequency / frequencyDrift;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsHeatOverPower()
    {
        var heat = Heat.FromJoules(10);
        var power = Power.FromWatts(5);

        Time time = heat / power;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsInductanceOverResistance()
    {
        var inductance = Inductance.FromHenries(10);
        var resistance = Resistance.FromOhms(5);

        Time time = inductance / resistance;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsLengthOverVelocity()
    {
        var length = Length.FromMeters(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Time time = length / velocity;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsMagneticFluxOverVoltage()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var voltage = Voltage.FromVolts(5);

        Time time = magneticFlux / voltage;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsMassOverMassFlowRate()
    {
        var mass = Mass.FromKilograms(10);
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(5);

        Time time = mass / massFlowRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsMomentumOverForce()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var force = Force.FromNewtons(5);

        Time time = momentum / force;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsSpecificEnergyOverSpecificPower()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var specificPower = SpecificPower.FromWattsPerKilogram(5);

        Time time = specificEnergy / specificPower;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsVelocityOverAcceleration()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Time time = velocity / acceleration;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsVolumeOverVolumeFlowRate()
    {
        var volume = Volume.FromCubicMeters(10);
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        Time time = volume / volumeFlowRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsWorkOverPower()
    {
        var work = Work.FromJoules(10);
        var power = Power.FromWatts(5);

        Time time = work / power;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsVoltageOverVoltageChangeRate()
    {
        var voltage = Voltage.FromVolts(10);
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(5);

        Time time = voltage / voltageChangeRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsCurrentOverCurrentChangeRate()
    {
        var current = ElectricCurrent.FromAmperes(10);
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(5);

        Time time = current / currentChangeRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsAccelerationOverJerk()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var jerk = Jerk.FromMetersPerSecondCubed(5);

        Time time = acceleration / jerk;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsTemperatureDifferenceOverTemperatureChangeRate()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(5);

        Time time = temperatureDifference / temperatureChangeRate;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void Time_IsRadiantExposureOverPowerPerArea()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(10);
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(5);

        Time time = radiantExposure / powerPerArea;

        Assert.That(time.Seconds, Is.EqualTo(2.0));
    }
}
