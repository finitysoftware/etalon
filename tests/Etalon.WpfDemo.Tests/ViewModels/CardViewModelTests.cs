using Etalon.Quantities;
using Etalon.WpfDemo.Models.Electricity;
using Etalon.WpfDemo.Models.Thermal;
using Etalon.WpfDemo.Models.Mechanics;
using Etalon.WpfDemo.Models.Rotation;
using Etalon.WpfDemo.ViewModels.Electricity;
using Etalon.WpfDemo.ViewModels.Thermal;
using Etalon.WpfDemo.ViewModels.Mechanics;
using Etalon.WpfDemo.ViewModels.Rotation;

namespace Etalon.WpfDemo.Tests.ViewModels;

// Each card's view model hands what the view writes to its model, shows what the model computes and tells the view
// what changed.
[TestFixture]
public class CardViewModelTests
{
    [Test]
    public void OhmsLaw_IsShownOverItsModel()
    {
        var law = new OhmsLaw();
        var card = new OhmsLawViewModel(law);
        var changed = Changes.Of(card);

        card.Voltage = Voltage.FromVolts(10);
        card.Resistance = Resistance.FromOhms(5);

        Assert.That(
            (law.Voltage, law.Resistance, card.Voltage, card.Resistance, card.Current, card.Power, card.Conductance),
            Is.EqualTo((card.Voltage, card.Resistance, law.Voltage, law.Resistance, law.Current, law.Power, law.Conductance)));
        Assert.That(changed, Does.Contain(nameof(card.Current)).And.Contain(nameof(card.Conductance)));
    }

    [Test]
    public void Reactance_IsShownOverItsModel()
    {
        var reactance = new Reactances();
        var card = new ReactanceViewModel(reactance);
        var changed = Changes.Of(card);

        card.Frequency = Frequency.FromHertz(60);
        card.Inductance = Inductance.FromHenries(2);
        card.Capacitance = Capacitance.FromFarads(3);

        Assert.That(
            (reactance.Frequency, reactance.Inductance, reactance.Capacitance, card.AngularFrequency, card.InductiveReactance, card.CapacitiveSusceptance),
            Is.EqualTo((card.Frequency, card.Inductance, card.Capacitance, reactance.AngularFrequency, reactance.InductiveReactance, reactance.CapacitiveSusceptance)));
        Assert.That(changed, Does.Contain(nameof(card.InductiveReactance)));
    }

    [Test]
    public void RcCircuit_IsShownOverItsModel()
    {
        var circuit = new RcCircuit();
        var card = new RcCircuitViewModel(circuit);
        var changed = Changes.Of(card);

        card.Supply = Voltage.FromVolts(9);
        card.Resistance = Resistance.FromOhms(2);
        card.Capacitance = Capacitance.FromFarads(3);

        Assert.That(
            (circuit.Supply, circuit.Resistance, circuit.Capacitance, card.TimeConstant, card.Charge),
            Is.EqualTo((card.Supply, card.Resistance, card.Capacitance, circuit.TimeConstant, circuit.Charge)));
        Assert.That(changed, Does.Contain(nameof(card.TimeConstant)));
    }

    [Test]
    public void ForceAndPressure_IsShownOverItsModel()
    {
        var push = new ForceAndPressure();
        var card = new ForceAndPressureViewModel(push);
        var changed = Changes.Of(card);

        card.Mass = Mass.FromKilograms(2);
        card.Acceleration = Acceleration.FromMetersPerSecondSquared(5);
        card.Area = Area.FromSquareMeters(2);

        Assert.That(
            (push.Mass, push.Acceleration, push.Area, card.Force, card.Pressure),
            Is.EqualTo((card.Mass, card.Acceleration, card.Area, push.Force, push.Pressure)));
        Assert.That(changed, Does.Contain(nameof(card.Pressure)));
    }

    [Test]
    public void Motion_IsShownOverItsModel()
    {
        var motion = new Motion();
        var card = new MotionViewModel(motion);
        var changed = Changes.Of(card);

        card.Mass = Mass.FromKilograms(2);
        card.Velocity = Velocity.FromMetersPerSecond(3);

        Assert.That((motion.Mass, motion.Velocity, card.Momentum, card.KineticEnergy), Is.EqualTo((card.Mass, card.Velocity, motion.Momentum, motion.KineticEnergy)));
        Assert.That(changed, Does.Contain(nameof(card.KineticEnergy)));
    }

    [Test]
    public void WorkAndPower_IsShownOverItsModel()
    {
        var work = new WorkAndPower();
        var card = new WorkAndPowerViewModel(work);
        var changed = Changes.Of(card);

        card.Force = Force.FromNewtons(10);
        card.Distance = Length.FromMeters(6);
        card.Duration = Time.FromSeconds(3);

        Assert.That(
            (work.Force, work.Distance, work.Duration, card.Work, card.Power, card.Velocity),
            Is.EqualTo((card.Force, card.Distance, card.Duration, work.Work, work.Power, work.Velocity)));
        Assert.That(changed, Does.Contain(nameof(card.Power)));
    }

    [Test]
    public void Shaft_IsShownOverItsModel()
    {
        var shaft = new Shaft();
        var card = new ShaftViewModel(shaft);
        var changed = Changes.Of(card);

        card.Torque = Torque.FromNewtonMeters(2);
        card.Speed = AngularVelocity.FromRadiansPerSecond(50);

        Assert.That((shaft.Torque, shaft.Speed, card.Power), Is.EqualTo((card.Torque, card.Speed, shaft.Power)));
        Assert.That(changed, Does.Contain(nameof(card.Power)));
    }

    [Test]
    public void Cycle_IsShownOverItsModel()
    {
        var cycle = new Cycle();
        var card = new CycleViewModel(cycle);
        var changed = Changes.Of(card);

        card.Period = Period.FromSeconds(0.5);

        Assert.That((cycle.Period, card.Frequency, card.AngularVelocity), Is.EqualTo((card.Period, cycle.Frequency, cycle.AngularVelocity)));
        Assert.That(changed, Does.Contain(nameof(card.Frequency)).And.Contain(nameof(card.AngularVelocity)));
    }

    [Test]
    public void Wheel_IsShownOverItsModel()
    {
        var wheel = new Wheel();
        var card = new WheelViewModel(wheel);
        var changed = Changes.Of(card);

        card.Radius = Length.FromMeters(2);
        card.Angle = Angle.FromRadians(1.5);
        card.Speed = AngularVelocity.FromRadiansPerSecond(4);

        Assert.That(
            (wheel.Radius, wheel.Angle, wheel.Speed, card.Arc, card.RimVelocity),
            Is.EqualTo((card.Radius, card.Angle, card.Speed, wheel.Arc, wheel.RimVelocity)));
        Assert.That(changed, Does.Contain(nameof(card.RimVelocity)));
    }

    [Test]
    public void Warming_IsShownOverItsModel()
    {
        var warming = new Warming();
        var card = new WarmingViewModel(warming);
        var changed = Changes.Of(card);

        card.Initial = Temperature.FromKelvins(290);
        card.Final = Temperature.FromKelvins(350);

        Assert.That((warming.Initial, warming.Final, card.Rise), Is.EqualTo((card.Initial, card.Final, warming.Rise)));
        Assert.That(changed, Does.Contain(nameof(card.Rise)));
    }

    [Test]
    public void Heating_IsShownOverItsModel()
    {
        var heating = new Heating();
        var card = new HeatingViewModel(heating);
        var changed = Changes.Of(card);

        card.Mass = Mass.FromKilograms(2);
        card.SpecificHeat = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(4000);
        card.Rise = TemperatureDifference.FromKelvins(10);
        card.Duration = Time.FromSeconds(100);

        Assert.That(
            (heating.Mass, heating.SpecificHeat, heating.Rise, heating.Duration, card.HeatCapacity, card.Heat, card.Power),
            Is.EqualTo((card.Mass, card.SpecificHeat, card.Rise, card.Duration, heating.HeatCapacity, heating.Heat, heating.Power)));
        Assert.That(changed, Does.Contain(nameof(card.Heat)));
    }
}
