using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AngleTests
{
    [Test]
    public void SIUnit_IsTheRadian()
    {
        var angle = Angle.FromRadians(5);

        Assert.Multiple(() =>
        {
            Assert.That(angle.Value, Is.EqualTo(5.0));
            Assert.That(angle.UnitSymbol, Is.EqualTo("rad"));
            Assert.That(Angle.Symbol, Is.EqualTo("rad"));
        });
    }

    [Test]
    public void BaseFormula_IsOne()
    {
        var angle = Angle.FromRadians(1);

        Assert.That(angle.BaseFormula, Is.EqualTo("1"));
    }

    [Test]
    public void Degree_ConvertsToRadians()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Angle.FromDegrees(1).Radians, Is.EqualTo(0.017453292519943295).Within(1e-14));
            Assert.That(Angle.FromRadians(1).Degrees, Is.EqualTo(57.29577951308232).Within(1e-11));
            Assert.That(Angle.Parse("1 °", CultureInfo.InvariantCulture).Radians, Is.EqualTo(0.017453292519943295).Within(1e-14));
        });
    }

    [Test]
    public void Arcminute_IsASixtiethOfADegree()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Angle.FromArcminutes(1).Radians, Is.EqualTo(0.0002908882086657216));
            Assert.That(Angle.FromArcminutes(60).Radians, Is.EqualTo(Angle.FromDegrees(1).Radians));
            Assert.That(Angle.FromDegrees(1).Arcminutes, Is.EqualTo(60.0));
            Assert.That(Angle.Parse("1 ′", CultureInfo.InvariantCulture).Radians, Is.EqualTo(0.0002908882086657216));
        });
    }

    [Test]
    public void Revolution_IsTwoPiRadians()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Angle.FromRevolutions(1).Radians, Is.EqualTo(6.283185307179586).Within(1e-12));
            Assert.That(Angle.FromRadians(1).Revolutions, Is.EqualTo(0.15915494309189535).Within(1e-13));
            Assert.That(Angle.Parse("1 rev", CultureInfo.InvariantCulture).Radians, Is.EqualTo(6.283185307179586).Within(1e-12));
        });
    }

    [Test]
    public void Angle_IsAngularVelocityTimesTime()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(2);
        var time = Time.FromSeconds(5);

        Angle angle = angularVelocity * time;
        Angle reversed = time * angularVelocity;

        Assert.Multiple(() =>
        {
            Assert.That(angle.Radians, Is.EqualTo(10.0));
            Assert.That(reversed.Radians, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Angle_IsAngularWavenumberTimesLength()
    {
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(2);
        var length = Length.FromMeters(5);

        Angle angle = angularWavenumber * length;
        Angle reversed = length * angularWavenumber;

        Assert.Multiple(() =>
        {
            Assert.That(angle.Radians, Is.EqualTo(10.0));
            Assert.That(reversed.Radians, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Angle_IsCurvatureTimesLength()
    {
        var curvature = Curvature.FromReciprocalMeters(2);
        var length = Length.FromMeters(5);

        Angle angle = curvature * length;
        Angle reversed = length * curvature;

        Assert.Multiple(() =>
        {
            Assert.That(angle.Radians, Is.EqualTo(10.0));
            Assert.That(reversed.Radians, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Angle_IsTorqueOverTorsionalStiffness()
    {
        var torque = Torque.FromNewtonMeters(10);
        var torsionalStiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);

        Angle angle = torque / torsionalStiffness;

        Assert.That(angle.Radians, Is.EqualTo(2.0));
    }

    [Test]
    public void Angle_IsWorkOverTorque()
    {
        var work = Work.FromJoules(10);
        var torque = Torque.FromNewtonMeters(5);

        Angle angle = work / torque;

        Assert.That(angle.Radians, Is.EqualTo(2.0));
    }

    [Test]
    public void FromArc_IsTheArcOverTheRadius()
    {
        var arc = Length.FromMeters(10);
        var radius = Length.FromMeters(5);

        Angle angle = Angle.FromArc(arc, radius);

        Assert.That(angle.Radians, Is.EqualTo(2.0));
    }

    [TestCase(typeof(Mass), "op_Multiply", typeof(Angle), typeof(Mass), typeof(Ratio))]
    [TestCase(typeof(Angle), "op_Multiply", typeof(Mass), typeof(Ratio), typeof(Mass))]
    [TestCase(typeof(Voltage), "op_Division", typeof(Angle), typeof(Voltage), typeof(Ratio))]
    public void Angle_GetsNoOperatorFromUnitsAlone(Type left, string operatorName, Type right, Type neighbourLeft, Type neighbourRight)
    {
        var missing = left.GetMethod(operatorName, new[] { left, right });
        var neighbour = neighbourLeft.GetMethod(operatorName, new[] { neighbourLeft, neighbourRight });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [TestCase(typeof(Angle), "AsRatio", typeof(Pressure), "AsStress")]
    [TestCase(typeof(Ratio), "AsAngle", typeof(Stress), "AsPressure")]
    public void Angle_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void TurnedFromRest_IsHalfTheAngularAccelerationTimesTheTimeSquared()
    {
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(2);
        var time = Time.FromSeconds(5);

        Angle angle = Angle.TurnedFromRest(angularAcceleration, time);

        Assert.That(angle.Radians, Is.EqualTo(25.0));
    }

    [Test]
    public void Arcsecond_IsASixtiethOfAnArcminute()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Angle.FromArcseconds(1).Radians, Is.EqualTo(4.84813681109536e-06));
            Assert.That(Angle.FromRadians(Math.PI / 180).Arcseconds, Is.EqualTo(3600.0).Within(1e-9));
            Assert.That(Angle.Parse("1 ″", CultureInfo.InvariantCulture).Radians, Is.EqualTo(4.84813681109536e-06));
        });
    }

    [Test]
    public void Gradian_IsAHundredthOfARightAngle()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Angle.FromGradians(1).Radians, Is.EqualTo(0.015707963267948967));
            Assert.That(Angle.FromRadians(Math.PI / 2).Gradians, Is.EqualTo(100.0).Within(1e-12));
            Assert.That(Angle.Parse("1 gon", CultureInfo.InvariantCulture).Radians, Is.EqualTo(0.015707963267948967));
        });
    }
}
