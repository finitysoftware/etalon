using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class WavenumberTests
{
    [Test]
    public void SIUnit_IsTheReciprocalMeter()
    {
        var wavenumber = Wavenumber.FromReciprocalMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(wavenumber.Value, Is.EqualTo(5.0));
            Assert.That(wavenumber.UnitSymbol, Is.EqualTo("m⁻¹"));
            Assert.That(Wavenumber.Symbol, Is.EqualTo("m⁻¹"));
        });
    }

    [Test]
    public void BaseFormula_IsPerMeter()
    {
        var wavenumber = Wavenumber.FromReciprocalMeters(1);

        Assert.That(wavenumber.BaseFormula, Is.EqualTo("m⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(Wavenumber).GetMethod("FromKiloreciprocalMeters");
        var unprefixed = typeof(Wavenumber).GetMethod("FromReciprocalMeters");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void ReciprocalCentimeter_IsAHundredReciprocalMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Wavenumber.FromReciprocalCentimeters(1).ReciprocalMeters, Is.EqualTo(100.0));
            Assert.That(Wavenumber.FromReciprocalMeters(1).ReciprocalCentimeters, Is.EqualTo(0.01));
            Assert.That(Wavenumber.Parse("1 cm⁻¹", CultureInfo.InvariantCulture).ReciprocalMeters, Is.EqualTo(100.0));
        });
    }

    [Test]
    public void ToAngularWavenumber_MultipliesByTwoPi()
    {
        var wavenumber = Wavenumber.FromReciprocalMeters(1);

        AngularWavenumber angularWavenumber = wavenumber.ToAngularWavenumber();

        Assert.That(angularWavenumber.RadiansPerMeter, Is.EqualTo(6.283185307179586).Within(1e-12));
    }

    [Test]
    public void Wavenumber_IsFrequencyOverVelocity()
    {
        var frequency = Frequency.FromHertz(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Wavenumber wavenumber = frequency / velocity;

        Assert.That(wavenumber.ReciprocalMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Wavenumber_IsMomentumOverPhysicalAction()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var physicalAction = PhysicalAction.FromJouleSeconds(5);

        Wavenumber wavenumber = momentum / physicalAction;

        Assert.That(wavenumber.ReciprocalMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Wavenumber_IsANumberOverWavelength()
    {
        var wavelength = Wavelength.FromMeters(0.5);

        Wavenumber wavenumber = 1 / wavelength;

        Assert.That(wavenumber.ReciprocalMeters, Is.EqualTo(2.0));
    }
}
