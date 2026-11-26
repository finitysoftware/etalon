using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PeriodTests
{
    [Test]
    public void SIUnit_IsTheSecond()
    {
        var period = Period.FromSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(period.Value, Is.EqualTo(5.0));
            Assert.That(period.UnitSymbol, Is.EqualTo("s"));
            Assert.That(Period.Symbol, Is.EqualTo("s"));
        });
    }

    [Test]
    public void BaseFormula_IsSecond()
    {
        var period = Period.FromSeconds(1);

        Assert.That(period.BaseFormula, Is.EqualTo("s"));
    }

    [Test]
    public void Day_IsEightySixThousandFourHundredSeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Period.FromDays(1).Seconds, Is.EqualTo(86400.0));
            Assert.That(Period.FromSeconds(86400).Days, Is.EqualTo(1.0));
            Assert.That(Period.Parse("1 d", CultureInfo.InvariantCulture).Seconds, Is.EqualTo(86400.0));
        });
    }

    [Test]
    public void Period_IsANumberOverFrequency()
    {
        var frequency = Frequency.FromHertz(4);

        Period period = 1 / frequency;

        Assert.That(period.Seconds, Is.EqualTo(0.25));
    }

    [Test]
    public void Period_IsWavelengthOverVelocity()
    {
        var wavelength = Wavelength.FromMeters(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Period period = wavelength / velocity;

        Assert.That(period.Seconds, Is.EqualTo(2.0));
    }

    [Test]
    public void AsTime_KeepsTheValue()
    {
        var period = Period.FromSeconds(5);

        Time time = period.AsTime();

        Assert.That(time.Seconds, Is.EqualTo(5.0));
    }

    // One over a time that is not said to be a period stays no operator: it may be a time constant.
    [Test]
    public void Period_DoesNotLendItsReciprocalToATime()
    {
        var ofATime = typeof(Time).GetMethod("op_Division", new[] { typeof(double), typeof(Time) });
        var ofAPeriod = typeof(Period).GetMethod("op_Division", new[] { typeof(double), typeof(Period) });

        Assert.That(ofATime, Is.Null);
        Assert.That(ofAPeriod, Is.Not.Null);
    }
}
