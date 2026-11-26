using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AngularWavenumberTests
{
    [Test]
    public void SIUnit_IsTheRadianPerMeter()
    {
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(angularWavenumber.Value, Is.EqualTo(5.0));
            Assert.That(angularWavenumber.UnitSymbol, Is.EqualTo("rad/m"));
            Assert.That(AngularWavenumber.Symbol, Is.EqualTo("rad/m"));
        });
    }

    [Test]
    public void BaseFormula_IsPerMeter()
    {
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(1);

        Assert.That(angularWavenumber.BaseFormula, Is.EqualTo("m⁻¹"));
    }

    [Test]
    public void FromWavelength_IsTwoPiOverTheWavelength()
    {
        var wavelength = Wavelength.FromMeters(2);

        AngularWavenumber angularWavenumber = AngularWavenumber.FromWavelength(wavelength);

        Assert.That(angularWavenumber.RadiansPerMeter, Is.EqualTo(Math.PI).Within(1e-12));
    }

    [Test]
    public void ToWavenumber_DividesByTwoPi()
    {
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(2 * Math.PI);

        Wavenumber wavenumber = angularWavenumber.ToWavenumber();

        Assert.That(wavenumber.ReciprocalMeters, Is.EqualTo(1.0).Within(1e-12));
    }

    [TestCase(typeof(AngularWavenumber), "AsWavenumber", typeof(Pressure), "AsStress")]
    [TestCase(typeof(Wavenumber), "AsAngularWavenumber", typeof(Stress), "AsPressure")]
    public void AngularWavenumber_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void FromPhase_IsThePhaseOverTheDistance()
    {
        var phase = Angle.FromRadians(10);
        var distance = Length.FromMeters(5);

        AngularWavenumber angularWavenumber = AngularWavenumber.FromPhase(phase, distance);

        Assert.That(angularWavenumber.RadiansPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularWavenumber_IsNotAnAngleOverALength_WhichIsAsMuchACurvature()
    {
        var missing = typeof(Angle).GetMethod("op_Division", new[] { typeof(Angle), typeof(Length) });
        var neighbour = typeof(Angle).GetMethod("op_Division", new[] { typeof(Angle), typeof(AngularWavenumber) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void AngularWavenumber_IsAngularVelocityOverVelocity()
    {
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        AngularWavenumber angularWavenumber = angularVelocity / velocity;

        Assert.That(angularWavenumber.RadiansPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AngularWavenumber_IsMomentumOverAngularMomentum()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(5);

        AngularWavenumber angularWavenumber = momentum / angularMomentum;

        Assert.That(angularWavenumber.RadiansPerMeter, Is.EqualTo(2.0));
    }
}
