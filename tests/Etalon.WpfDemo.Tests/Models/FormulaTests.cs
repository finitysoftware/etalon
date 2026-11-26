using Etalon.Quantities;
using Etalon.WpfDemo.Models.Electricity;
using Etalon.WpfDemo.Models.Thermal;
using Etalon.WpfDemo.Models.Mechanics;
using Etalon.WpfDemo.Models.Rotation;

namespace Etalon.WpfDemo.Tests.Models;

[TestFixture]
public class FormulaTests
{
    [Test]
    public void OhmsLaw_GivesTheCurrentThePowerAndTheConductance()
    {
        var law = new OhmsLaw { Voltage = Voltage.FromVolts(10), Resistance = Resistance.FromOhms(5) };

        Assert.That(
            (law.Current, law.Power, law.Conductance),
            Is.EqualTo((ElectricCurrent.FromAmperes(2), Power.FromWatts(20), Conductance.FromSiemens(0.2))));
    }

    [Test]
    public void OhmsLaw_SaysWhichResultsAnInputChanges()
    {
        var law = new OhmsLaw();
        var changed = Changes.Of(law);

        law.Voltage = Voltage.FromVolts(10);

        Assert.That(changed, Is.EquivalentTo(new[] { nameof(law.Voltage), nameof(law.Current), nameof(law.Power) }));
    }

    [Test]
    public void Reactance_GoesThroughTheAngularFrequency()
    {
        var reactance = new Reactances
        {
            Frequency = Frequency.FromHertz(50), Inductance = Inductance.FromHenries(2), Capacitance = Capacitance.FromFarads(0.01),
        };

        Assert.Multiple(() =>
        {
            Assert.That(reactance.AngularFrequency.RadiansPerSecond, Is.EqualTo(2 * Math.PI * 50));
            Assert.That(reactance.InductiveReactance.Ohms, Is.EqualTo(2 * 2 * Math.PI * 50));
            Assert.That(reactance.CapacitiveSusceptance.Siemens, Is.EqualTo(0.01 * (2 * Math.PI * 50)));
        });
    }

    [Test]
    public void RcCircuit_GivesTheTimeConstantAndTheStoredCharge()
    {
        var circuit = new RcCircuit
        {
            Supply = Voltage.FromVolts(5), Resistance = Resistance.FromOhms(1000), Capacitance = Capacitance.FromFarads(0.002),
        };

        Assert.That((circuit.TimeConstant, circuit.Charge), Is.EqualTo((Time.FromSeconds(2), Charge.FromCoulombs(0.01))));
    }

    [Test]
    public void ForceAndPressure_FollowFromMassAccelerationAndArea()
    {
        var push = new ForceAndPressure
        {
            Mass = Mass.FromKilograms(2), Acceleration = Acceleration.FromMetersPerSecondSquared(5), Area = Area.FromSquareMeters(2),
        };

        Assert.That((push.Force, push.Pressure), Is.EqualTo((Force.FromNewtons(10), Pressure.FromPascals(5))));
    }

    [Test]
    public void Motion_GivesTheMomentumAndTheKineticEnergyWithItsHalf()
    {
        var motion = new Motion { Mass = Mass.FromKilograms(2), Velocity = Velocity.FromMetersPerSecond(3) };

        Assert.That((motion.Momentum, motion.KineticEnergy), Is.EqualTo((Momentum.FromNewtonSeconds(6), Energy.FromJoules(9))));
    }

    [Test]
    public void WorkAndPower_FollowFromForceDistanceAndDuration()
    {
        var work = new WorkAndPower { Force = Force.FromNewtons(10), Distance = Length.FromMeters(6), Duration = Time.FromSeconds(3) };

        Assert.That(
            (work.Work, work.Power, work.Velocity),
            Is.EqualTo((Work.FromJoules(60), Power.FromWatts(20), Velocity.FromMetersPerSecond(2))));
    }

    [Test]
    public void Shaft_GivesThePowerOfATorqueAtAnAngularVelocity()
    {
        var shaft = new Shaft { Torque = Torque.FromNewtonMeters(2), Speed = AngularVelocity.FromRadiansPerSecond(50) };

        Assert.That(shaft.Power, Is.EqualTo(Power.FromWatts(100)));
    }

    [Test]
    public void Cycle_GivesAFrequencyAndAnAngularVelocityThatDifferByTwoPi()
    {
        var cycle = new Cycle { Period = Period.FromSeconds(0.5) };

        Assert.That((cycle.Frequency.Hertz, cycle.AngularVelocity.RadiansPerSecond), Is.EqualTo((2.0, 2 * Math.PI * 2.0)));
    }

    [Test]
    public void Wheel_GivesTheArcOfAnAngleAndTheVelocityOfTheRim()
    {
        var wheel = new Wheel
        {
            Radius = Length.FromMeters(2), Angle = Angle.FromRadians(1.5), Speed = AngularVelocity.FromRadiansPerSecond(4),
        };

        Assert.That((wheel.Arc, wheel.RimVelocity), Is.EqualTo((Length.FromMeters(3), Velocity.FromMetersPerSecond(8))));
    }

    [Test]
    public void Warming_GivesTheRiseBetweenTwoTemperatures()
    {
        var warming = new Warming { Initial = Temperature.FromKelvins(290), Final = Temperature.FromKelvins(350) };

        Assert.That(warming.Rise, Is.EqualTo(TemperatureDifference.FromKelvins(60)));
    }

    [Test]
    public void Heating_GivesTheHeatCapacityTheHeatAndThePower()
    {
        var heating = new Heating
        {
            Mass = Mass.FromKilograms(2), SpecificHeat = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(4000),
            Rise = TemperatureDifference.FromKelvins(10), Duration = Time.FromSeconds(100),
        };

        Assert.That(
            (heating.HeatCapacity, heating.Heat, heating.Power),
            Is.EqualTo((HeatCapacity.FromJoulesPerKelvin(8000), Heat.FromJoules(80000), Power.FromWatts(800))));
    }
}
