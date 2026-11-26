using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TorqueTests
{
    [Test]
    public void SIUnit_IsTheNewtonMeter()
    {
        var torque = Torque.FromNewtonMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(torque.Value, Is.EqualTo(5.0));
            Assert.That(torque.UnitSymbol, Is.EqualTo("N·m"));
            Assert.That(Torque.Symbol, Is.EqualTo("N·m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquared()
    {
        var torque = Torque.FromNewtonMeters(1);

        Assert.That(torque.BaseFormula, Is.EqualTo("kg·m²·s⁻²"));
    }

    [Test]
    public void KilonewtonMeter_IsAThousandNewtonMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Torque.FromKilonewtonMeters(1).NewtonMeters, Is.EqualTo(1000.0));
            Assert.That(Torque.FromNewtonMeters(1).KilonewtonMeters, Is.EqualTo(0.001));
            Assert.That(Torque.Parse("1 kN·m", CultureInfo.InvariantCulture).NewtonMeters, Is.EqualTo(1000.0));
        });
    }

    [Test]
    public void Torque_IsMomentOfInertiaTimesAngularAcceleration()
    {
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(2);
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(5);

        Torque torque = momentOfInertia * angularAcceleration;
        Torque reversed = angularAcceleration * momentOfInertia;

        Assert.Multiple(() =>
        {
            Assert.That(torque.NewtonMeters, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Torque_IsStressTimesSectionModulus()
    {
        var stress = Stress.FromPascals(2);
        var sectionModulus = SectionModulus.FromCubicMeters(5);

        Torque torque = stress * sectionModulus;
        Torque reversed = sectionModulus * stress;

        Assert.Multiple(() =>
        {
            Assert.That(torque.NewtonMeters, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Torque_IsTorsionalStiffnessTimesAngle()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(2);
        var angle = Angle.FromRadians(5);

        Torque torque = torsionalStiffness * angle;
        Torque reversed = angle * torsionalStiffness;

        Assert.Multiple(() =>
        {
            Assert.That(torque.NewtonMeters, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Torque_IsAngularMomentumOverTime()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var time = Time.FromSeconds(5);

        Torque torque = angularMomentum / time;

        Assert.That(torque.NewtonMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Torque_IsPowerOverAngularVelocity()
    {
        var power = Power.FromWatts(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Torque torque = power / angularVelocity;

        Assert.That(torque.NewtonMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Torque_IsWorkOverAngle()
    {
        var work = Work.FromJoules(10);
        var angle = Angle.FromRadians(5);

        Torque torque = work / angle;

        Assert.That(torque.NewtonMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void AsEnergy_KeepsTheValue()
    {
        var torque = Torque.FromNewtonMeters(5);

        Energy energy = torque.AsEnergy();

        Assert.That(energy.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsHeat_KeepsTheValue()
    {
        var torque = Torque.FromNewtonMeters(5);

        Heat heat = torque.AsHeat();

        Assert.That(heat.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorsionalStiffness_KeepsTheValue()
    {
        var torque = Torque.FromNewtonMeters(5);

        TorsionalStiffness torsionalStiffness = torque.AsTorsionalStiffness();

        Assert.That(torsionalStiffness.NewtonMetersPerRadian, Is.EqualTo(5.0));
    }

    [Test]
    public void AsWork_KeepsTheValue()
    {
        var torque = Torque.FromNewtonMeters(5);

        Work work = torque.AsWork();

        Assert.That(work.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void Torque_GetsNoOperatorFromUnitsAlone()
    {
        var missing = typeof(Torque).GetMethod("op_Multiply", new[] { typeof(Torque), typeof(Frequency) });
        var neighbour = typeof(Torque).GetMethod("op_Multiply", new[] { typeof(Torque), typeof(AngularVelocity) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void PoundForceFoot_IsAPoundForceOnAFoot()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Torque.FromPoundForceFeet(1).NewtonMeters, Is.EqualTo(1.3558179483314004));
            Assert.That(Torque.FromNewtonMeters(1).PoundForceFeet, Is.EqualTo(0.7375621492772654).Within(1e-15));
            Assert.That(Torque.Parse("1 lbf·ft", CultureInfo.InvariantCulture).NewtonMeters, Is.EqualTo(1.3558179483314004));
        });
    }

    [Test]
    public void PoundForceInch_IsAPoundForceOnAnInch()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Torque.FromPoundForceInches(1).NewtonMeters, Is.EqualTo(0.1129848290276167));
            Assert.That(Torque.FromNewtonMeters(1.3558179483314004).PoundForceInches, Is.EqualTo(12.0).Within(1e-13));
            Assert.That(Torque.Parse("1 lbf·in", CultureInfo.InvariantCulture).NewtonMeters, Is.EqualTo(0.1129848290276167));
        });
    }

    [Test]
    public void KilogramForceMeter_IsAKilogramForceOnAMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Torque.FromKilogramForceMeters(1).NewtonMeters, Is.EqualTo(9.80665));
            Assert.That(Torque.FromNewtonMeters(19.6133).KilogramForceMeters, Is.EqualTo(2.0));
            Assert.That(Torque.Parse("1 kgf·m", CultureInfo.InvariantCulture).NewtonMeters, Is.EqualTo(9.80665));
        });
    }
}
