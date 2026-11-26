using Etalon.Quantities;
using Un = UnitsNet;
using UnUnits = UnitsNet.Units;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>
/// A hertz and a radian per second have the same dimension and are 2π apart. Etalon makes them two kinds with a
/// conversion; UnitsNet has a frequency with a unit "radian per second", and a rotational speed of its own that does
/// not meet the frequency at all.
/// </summary>
[TestFixture]
public class FrequencyAndAngularVelocityTests
{
    [Test]
    public void Etalon_NeitherAddsNorRelabels_AndConvertsWithTwoPi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Frequency), typeof(AngularVelocity)), Is.Null);
            Assert.That(Operators.Converts(typeof(Frequency), typeof(AngularVelocity)), Is.False);
            Assert.That(typeof(Frequency).GetMethod("AsAngularVelocity", Type.EmptyTypes), Is.Null);
            Assert.That(Frequency.FromHertz(1).ToAngularVelocity().RadiansPerSecond, Is.EqualTo(2 * Math.PI));
            Assert.That(AngularVelocity.FromRadiansPerSecond(2 * Math.PI).ToFrequency().Hertz, Is.EqualTo(1.0));
        });
    }

    [Test]
    public void UnitsNet_HoldsARadianPerSecondAsAUnitOfFrequency_WithA2PiRoundedTo11Digits()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Frequency.FromHertz(1).RadiansPerSecond, Is.EqualTo(6.2831853072));
            Assert.That(Un.Frequency.FromRadiansPerSecond(2 * Math.PI).Hertz, Is.EqualTo(0.999999999996751));
            Assert.That((Un.Frequency.FromHertz(1) + Un.Frequency.FromRadiansPerSecond(2 * Math.PI)).Hertz, Is.EqualTo(1.999999999996751));
        });
    }

    [Test]
    public void UnitsNet_HasNoWayFromAFrequencyToARotationalSpeed()
    {
        var convert = () => Un.UnitConverter.Convert(1, UnUnits.FrequencyUnit.Hertz, UnUnits.RotationalSpeedUnit.RadianPerSecond);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Un.Frequency), typeof(Un.RotationalSpeed)), Is.Null);
            Assert.That(Operators.Converts(typeof(Un.Frequency), typeof(Un.RotationalSpeed)), Is.False);
            Assert.That(convert, Throws.ArgumentException);
        });
    }

    [Test]
    public void UnitsNet_ReadsAPerSecondOfAFrequencyAsOneHertz()
    {
        Assert.That(Un.Frequency.FromPerSecond(1).Hertz, Is.EqualTo(1.0));
    }

    [Test]
    public void InductanceTimesFrequency_IsNoOperatorInEither_AndEtalonsRuntimeLayerRefusesIt()
    {
        var multiply = () => new PhysicalQuantity(0.1, PhysicalQuantityType.Inductance) * new PhysicalQuantity(50, PhysicalQuantityType.Frequency);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Inductance), typeof(Frequency)), Is.Null);
            Assert.That(Operators.Product(typeof(Inductance), typeof(AngularVelocity)), Is.EqualTo(typeof(Reactance)));
            Assert.That(Operators.Product(typeof(Un.ElectricInductance), typeof(Un.Frequency)), Is.Null);
            Assert.That(multiply, Throws.InvalidOperationException.With.Message.Contains("the formula is stated for AngularVelocity"));
        });
    }

    [Test]
    public void TorqueTimesFrequency_IsNoOperatorInEither_TorqueTimesAngularVelocityOnlyInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Torque), typeof(Frequency)), Is.Null);
            Assert.That(Operators.Product(typeof(Torque), typeof(AngularVelocity)), Is.EqualTo(typeof(Power)));
            Assert.That(Operators.Product(typeof(Un.Torque), typeof(Un.Frequency)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.Torque), typeof(Un.RotationalSpeed)), Is.Null);
        });
    }

    [Test]
    public void EnergyTimesFrequency_IsAPowerInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Un.Energy), typeof(Un.Frequency)), Is.EqualTo(typeof(Un.Power)));
            Assert.That(Operators.Product(typeof(Energy), typeof(Frequency)), Is.EqualTo(typeof(Power)));
            Assert.That(Operators.Quotient(typeof(Power), typeof(Energy)), Is.EqualTo(typeof(Frequency)));
        });
    }
}
