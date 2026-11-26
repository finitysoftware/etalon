using Etalon.Quantities;
using Un = UnitsNet;
using UnUnits = UnitsNet.Units;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>A newton meter of torque and a joule of energy have the same units and are different quantities.</summary>
[TestFixture]
public class TorqueAndEnergyTests
{
    [Test]
    public void ForceTimesLength_IsAWorkInEtalon_AndATorqueInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Force), typeof(Length)), Is.EqualTo(typeof(Work)));
            Assert.That(Operators.Product(typeof(Un.Force), typeof(Un.Length)), Is.EqualTo(typeof(Un.Torque)));
        });
    }

    [Test]
    public void UnitsNet_HasNoWayToTheWorkOfAForceAlongAPath()
    {
        Assert.Multiple(() =>
        {
            Assert.That(typeof(Un.Force).Assembly.GetType("UnitsNet.Work"), Is.Null);
            Assert.That(Operators.Product(typeof(Un.Force), typeof(Un.Length)), Is.Not.EqualTo(typeof(Un.Energy)));
            Assert.That(Operators.Converts(typeof(Un.Torque), typeof(Un.Energy)), Is.False);
        });
    }

    [Test]
    public void TorqueAndEnergy_AreNotAddedInEitherTypedLayer()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Torque), typeof(Energy)), Is.Null);
            Assert.That(Operators.Sum(typeof(Un.Torque), typeof(Un.Energy)), Is.Null);
        });
    }

    [Test]
    public void Etalon_RelabelsATorqueAsAnEnergy_UnitsNetRefusesToConvertOne()
    {
        var convert = () => Un.UnitConverter.Convert(1, UnUnits.EnergyUnit.Joule, UnUnits.TorqueUnit.NewtonMeter);

        Assert.Multiple(() =>
        {
            Assert.That(Torque.FromNewtonMeters(3).AsEnergy().Joules, Is.EqualTo(3.0));
            Assert.That(Work.FromJoules(3).AsTorque().NewtonMeters, Is.EqualTo(3.0));
            Assert.That(convert, Throws.ArgumentException);
        });
    }

    [Test]
    public void EtalonsRuntimeLayer_AddsAnEnergyAndATorque_AsPlanMdStatesAmongTheKnownLimits()
    {
        var sum = new PhysicalQuantity(2, PhysicalQuantityType.Energy) + new PhysicalQuantity(3, PhysicalQuantityType.Torque);

        Assert.That(sum.Value, Is.EqualTo(5.0));
    }

    [Test]
    public void UnitsNet_GivesTorqueAndEnergyTheSameBaseDimensions()
    {
        Assert.That(Un.Torque.Info.BaseDimensions, Is.EqualTo(Un.Energy.Info.BaseDimensions));
    }

    [Test]
    public void TheSpinningShaft_PowerOverTorque_IsInBoth_ItsProductOnlyInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Quotient(typeof(Power), typeof(Torque)), Is.EqualTo(typeof(AngularVelocity)));
            Assert.That(Operators.Product(typeof(Torque), typeof(AngularVelocity)), Is.EqualTo(typeof(Power)));
            Assert.That(Operators.Product(typeof(AngularVelocity), typeof(Torque)), Is.EqualTo(typeof(Power)));
            Assert.That(Operators.Quotient(typeof(Un.Power), typeof(Un.Torque)), Is.EqualTo(typeof(Un.RotationalSpeed)));
            Assert.That(Operators.Quotient(typeof(Un.Power), typeof(Un.RotationalSpeed)), Is.EqualTo(typeof(Un.Torque)));
            Assert.That(Operators.Product(typeof(Un.Torque), typeof(Un.RotationalSpeed)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.RotationalSpeed), typeof(Un.Torque)), Is.Null);
        });
    }
}
