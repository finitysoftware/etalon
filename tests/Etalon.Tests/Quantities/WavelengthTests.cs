using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class WavelengthTests
{
    [Test]
    public void SIUnit_IsTheMeter()
    {
        var wavelength = Wavelength.FromMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(wavelength.Value, Is.EqualTo(5.0));
            Assert.That(wavelength.UnitSymbol, Is.EqualTo("m"));
            Assert.That(Wavelength.Symbol, Is.EqualTo("m"));
        });
    }

    [Test]
    public void BaseFormula_IsMeter()
    {
        var wavelength = Wavelength.FromMeters(1);

        Assert.That(wavelength.BaseFormula, Is.EqualTo("m"));
    }

    [Test]
    public void Angstrom_IsATenthOfANanometer()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Wavelength.FromAngstroms(1).Meters, Is.EqualTo(1e-10));
            Assert.That(Wavelength.FromMeters(1).Angstroms, Is.EqualTo(1e10));
            Assert.That(Wavelength.Parse("1 Å", CultureInfo.InvariantCulture).Meters, Is.EqualTo(1e-10));
        });
    }

    [Test]
    public void Wavelength_IsVelocityOverFrequency()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var frequency = Frequency.FromHertz(5);

        Wavelength wavelength = velocity / frequency;

        Assert.That(wavelength.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Wavelength_IsVelocityTimesPeriod()
    {
        var velocity = Velocity.FromMetersPerSecond(2);
        var period = Period.FromSeconds(5);

        Wavelength wavelength = velocity * period;
        Wavelength reversed = period * velocity;

        Assert.Multiple(() =>
        {
            Assert.That(wavelength.Meters, Is.EqualTo(10.0));
            Assert.That(reversed.Meters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Wavelength_IsANumberOverWavenumber()
    {
        var wavenumber = Wavenumber.FromReciprocalMeters(4);

        Wavelength wavelength = 1 / wavenumber;

        Assert.That(wavelength.Meters, Is.EqualTo(0.25));
    }

    [Test]
    public void Wavelength_IsPhysicalActionOverMomentum()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(10);
        var momentum = Momentum.FromNewtonSeconds(5);

        Wavelength wavelength = physicalAction / momentum;

        Assert.That(wavelength.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void OfPeakRadiation_IsTheWienConstantOverTheTemperature()
    {
        var temperature = Temperature.FromKelvins(5800);

        Wavelength wavelength = Wavelength.OfPeakRadiation(temperature);

        Assert.Multiple(() =>
        {
            Assert.That(wavelength.Meters, Is.EqualTo(PhysicalConstants.WienConstant / 5800));
            Assert.That(wavelength.Nanometers, Is.EqualTo(499.6).Within(0.1));
        });
    }

    [Test]
    public void AsLength_KeepsTheValue()
    {
        var wavelength = Wavelength.FromMeters(5);

        Length length = wavelength.AsLength();

        Assert.That(length.Meters, Is.EqualTo(5.0));
    }

    // A wavelength goes with what counts cycles. The formulas that turn in radians take a length.
    [TestCase(typeof(Wavelength), typeof(AngularVelocity))]
    [TestCase(typeof(Length), typeof(Frequency))]
    [TestCase(typeof(Momentum), typeof(Wavelength), typeof(AngularMomentum))]
    public void Wavelength_DoesNotStandInForALengthNorALengthForIt(Type left, Type right, Type? result = null)
    {
        var product = left.GetMethod("op_Multiply", new[] { left, right });

        Assert.That(product?.ReturnType, Is.Not.EqualTo(result ?? typeof(Velocity)));
    }
}
