using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MomentOfInertiaTests
{
    [Test]
    public void SIUnit_IsTheKilogramSquareMeter()
    {
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(momentOfInertia.Value, Is.EqualTo(5.0));
            Assert.That(momentOfInertia.UnitSymbol, Is.EqualTo("kg·m²"));
            Assert.That(MomentOfInertia.Symbol, Is.EqualTo("kg·m²"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquared()
    {
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(1);

        Assert.That(momentOfInertia.BaseFormula, Is.EqualTo("kg·m²"));
    }

    [Test]
    public void GramSquareMeter_IsAThousandthOfAKilogramSquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MomentOfInertia.FromGramSquareMeters(1).KilogramSquareMeters, Is.EqualTo(0.001));
            Assert.That(MomentOfInertia.FromKilogramSquareMeters(1).GramSquareMeters, Is.EqualTo(1000.0));
            Assert.That(MomentOfInertia.Parse("1 g·m²", CultureInfo.InvariantCulture).KilogramSquareMeters, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void OfPointMass_IsMassTimesTheRadiusSquared()
    {
        var mass = Mass.FromKilograms(2);
        var radius = Length.FromMeters(5);

        MomentOfInertia momentOfInertia = MomentOfInertia.OfPointMass(mass, radius);

        Assert.That(momentOfInertia.KilogramSquareMeters, Is.EqualTo(50.0));
    }

    [Test]
    public void MomentOfInertia_IsNotMassTimesArea()
    {
        var missing = typeof(Mass).GetMethod("op_Multiply", new[] { typeof(Mass), typeof(Area) });
        var neighbour = typeof(Mass).GetMethod("op_Multiply", new[] { typeof(Mass), typeof(Acceleration) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void MomentOfInertia_IsAngularMomentumOverAngularVelocity()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        MomentOfInertia momentOfInertia = angularMomentum / angularVelocity;

        Assert.That(momentOfInertia.KilogramSquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void MomentOfInertia_IsTorqueOverAngularAcceleration()
    {
        var torque = Torque.FromNewtonMeters(10);
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(5);

        MomentOfInertia momentOfInertia = torque / angularAcceleration;

        Assert.That(momentOfInertia.KilogramSquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void MomentOfInertia_GetsNoOperatorFromUnitsAlone()
    {
        var missing = typeof(MomentOfInertia).GetMethod("op_Multiply", new[] { typeof(MomentOfInertia), typeof(Frequency) });
        var neighbour = typeof(MomentOfInertia).GetMethod("op_Multiply", new[] { typeof(MomentOfInertia), typeof(AngularVelocity) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
