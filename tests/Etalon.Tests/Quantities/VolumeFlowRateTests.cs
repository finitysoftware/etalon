using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VolumeFlowRateTests
{
    [Test]
    public void SIUnit_IsTheCubicMeterPerSecond()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(volumeFlowRate.Value, Is.EqualTo(5.0));
            Assert.That(volumeFlowRate.UnitSymbol, Is.EqualTo("m³/s"));
            Assert.That(VolumeFlowRate.Symbol, Is.EqualTo("m³/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterCubedPerSecond()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(1);

        Assert.That(volumeFlowRate.BaseFormula, Is.EqualTo("m³·s⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(VolumeFlowRate).GetMethod("FromKilocubicMetersPerSecond");
        var unprefixed = typeof(VolumeFlowRate).GetMethod("FromCubicMetersPerSecond");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void LiterPerSecond_IsAThousandthOfACubicMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromLitersPerSecond(1).CubicMetersPerSecond, Is.EqualTo(0.001));
            Assert.That(VolumeFlowRate.FromCubicMetersPerSecond(1).LitersPerSecond, Is.EqualTo(1000.0));
            Assert.That(VolumeFlowRate.Parse("1 L/s", CultureInfo.InvariantCulture).CubicMetersPerSecond, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void LiterPerMinute_IsASixtyThousandthOfACubicMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromLitersPerMinute(1).CubicMetersPerSecond, Is.EqualTo(1.6666666666666667e-5).Within(1e-17));
            Assert.That(VolumeFlowRate.FromCubicMetersPerSecond(1).LitersPerMinute, Is.EqualTo(60000.0));
            Assert.That(VolumeFlowRate.Parse("1 L/min", CultureInfo.InvariantCulture).CubicMetersPerSecond, Is.EqualTo(1.6666666666666667e-5).Within(1e-17));
        });
    }

    [Test]
    public void LiterPerMinute_IsExactlyASixtyThousandthOfACubicMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromLitersPerMinute(5).CubicMetersPerSecond, Is.EqualTo(5.0 / 60000.0));
            Assert.That(VolumeFlowRate.FromCubicMetersPerHour(3).CubicMetersPerSecond, Is.EqualTo(3.0 / 3600.0));
        });
    }

    [Test]
    public void CubicMeterPerHour_IsAThreeThousandSixHundredthOfACubicMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromCubicMetersPerHour(1).CubicMetersPerSecond, Is.EqualTo(0.0002777777777777778).Within(1e-16));
            Assert.That(VolumeFlowRate.FromCubicMetersPerSecond(1).CubicMetersPerHour, Is.EqualTo(3600.0));
            Assert.That(VolumeFlowRate.Parse("1 m³/h", CultureInfo.InvariantCulture).CubicMetersPerSecond, Is.EqualTo(0.0002777777777777778).Within(1e-16));
        });
    }

    [Test]
    public void VolumeFlowRate_IsVelocityTimesArea()
    {
        var velocity = Velocity.FromMetersPerSecond(2);
        var area = Area.FromSquareMeters(5);

        VolumeFlowRate volumeFlowRate = velocity * area;
        VolumeFlowRate reversed = area * velocity;

        Assert.Multiple(() =>
        {
            Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void VolumeFlowRate_IsVolumeTimesAngularVelocity()
    {
        var volume = Volume.FromCubicMeters(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        VolumeFlowRate volumeFlowRate = volume * angularVelocity;
        VolumeFlowRate reversed = angularVelocity * volume;

        Assert.Multiple(() =>
        {
            Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void VolumeFlowRate_IsVolumeTimesFrequency()
    {
        var volume = Volume.FromCubicMeters(2);
        var frequency = Frequency.FromHertz(5);

        VolumeFlowRate volumeFlowRate = volume * frequency;
        VolumeFlowRate reversed = frequency * volume;

        Assert.Multiple(() =>
        {
            Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMetersPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void VolumeFlowRate_IsMassFlowRateOverDensity()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        VolumeFlowRate volumeFlowRate = massFlowRate / density;

        Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void VolumeFlowRate_IsPowerOverPressure()
    {
        var power = Power.FromWatts(10);
        var pressure = Pressure.FromPascals(5);

        VolumeFlowRate volumeFlowRate = power / pressure;

        Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void VolumeFlowRate_IsVolumeOverTime()
    {
        var volume = Volume.FromCubicMeters(10);
        var time = Time.FromSeconds(5);

        VolumeFlowRate volumeFlowRate = volume / time;

        Assert.That(volumeFlowRate.CubicMetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void USGallonPerMinute_IsAUSGallonInSixtySeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromUSGallonsPerMinute(21).CubicMetersPerSecond, Is.EqualTo(0.0013248941244));
            Assert.That(VolumeFlowRate.FromCubicMetersPerSecond(1).USGallonsPerMinute, Is.EqualTo(15850.323141488905).Within(1e-9));
            Assert.That(VolumeFlowRate.Parse("21 gal/min", CultureInfo.InvariantCulture).CubicMetersPerSecond, Is.EqualTo(0.0013248941244));
        });
    }

    [Test]
    public void CubicFootPerMinute_IsACubicFootInSixtySeconds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VolumeFlowRate.FromCubicFeetPerMinute(129).CubicMetersPerSecond, Is.EqualTo(0.0608812201728));
            Assert.That(VolumeFlowRate.FromCubicMetersPerSecond(1).CubicFeetPerMinute, Is.EqualTo(2118.8800032893155).Within(1e-10));
            Assert.That(VolumeFlowRate.Parse("129 ft³/min", CultureInfo.InvariantCulture).CubicMetersPerSecond, Is.EqualTo(0.0608812201728));
        });
    }
}
