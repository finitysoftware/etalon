using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TorsionalStiffnessTests
{
    [Test]
    public void SIUnit_IsTheNewtonMeterPerRadian()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Assert.Multiple(() =>
        {
            Assert.That(torsionalStiffness.Value, Is.EqualTo(5.0));
            Assert.That(torsionalStiffness.UnitSymbol, Is.EqualTo("N·m/rad"));
            Assert.That(TorsionalStiffness.Symbol, Is.EqualTo("N·m/rad"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquared()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(1);

        Assert.That(torsionalStiffness.BaseFormula, Is.EqualTo("kg·m²·s⁻²"));
    }

    [Test]
    public void NewtonMeterPerDegree_IsAHundredEightyOverPiNewtonMetersPerRadian()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TorsionalStiffness.FromNewtonMetersPerDegree(1).NewtonMetersPerRadian, Is.EqualTo(180.0 / Math.PI));
            Assert.That(TorsionalStiffness.FromNewtonMetersPerRadian(180.0 / Math.PI).NewtonMetersPerDegree, Is.EqualTo(1.0).Within(1e-15));
            Assert.That(TorsionalStiffness.Parse("1 N·m/°", CultureInfo.InvariantCulture).NewtonMetersPerRadian, Is.EqualTo(180.0 / Math.PI));
        });
    }

    [Test]
    public void TorsionalStiffness_IsTorqueOverAngle()
    {
        var torque = Torque.FromNewtonMeters(10);
        var angle = Angle.FromRadians(5);

        TorsionalStiffness torsionalStiffness = torque / angle;

        Assert.That(torsionalStiffness.NewtonMetersPerRadian, Is.EqualTo(2.0));
    }

    [Test]
    public void AsEnergy_KeepsTheValue()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Energy energy = torsionalStiffness.AsEnergy();

        Assert.That(energy.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsHeat_KeepsTheValue()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Heat heat = torsionalStiffness.AsHeat();

        Assert.That(heat.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorque_KeepsTheValue()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Torque torque = torsionalStiffness.AsTorque();

        Assert.That(torque.NewtonMeters, Is.EqualTo(5.0));
    }

    [Test]
    public void AsWork_KeepsTheValue()
    {
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Work work = torsionalStiffness.AsWork();

        Assert.That(work.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void OfShaft_IsTheShearModulusTimesThePolarMomentOverTheLength()
    {
        var shearModulus = ShearModulus.FromGigapascals(80);
        var polarMoment = SecondMomentOfArea.FromCentimetersToTheFourth(100);
        var length = Length.FromMeters(2);

        TorsionalStiffness stiffness = TorsionalStiffness.OfShaft(shearModulus, polarMoment, length);

        Assert.That(stiffness.NewtonMetersPerRadian, Is.EqualTo(40000.0).Within(1e-6));
    }
}
