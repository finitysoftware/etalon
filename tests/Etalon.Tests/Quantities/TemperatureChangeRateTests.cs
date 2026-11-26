using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TemperatureChangeRateTests
{
    [Test]
    public void SIUnit_IsTheKelvinPerSecond()
    {
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(temperatureChangeRate.Value, Is.EqualTo(5.0));
            Assert.That(temperatureChangeRate.UnitSymbol, Is.EqualTo("K/s"));
            Assert.That(TemperatureChangeRate.Symbol, Is.EqualTo("K/s"));
        });
    }

    [Test]
    public void BaseFormula_IsKelvinPerSecond()
    {
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(1);

        Assert.That(temperatureChangeRate.BaseFormula, Is.EqualTo("s⁻¹·K"));
    }

    [Test]
    public void TemperatureChangeRate_IsTemperatureDifferenceOverTime()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var time = Time.FromSeconds(5);

        TemperatureChangeRate temperatureChangeRate = temperatureDifference / time;

        Assert.That(temperatureChangeRate.KelvinsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureChangeRate_IsPowerOverHeatCapacity()
    {
        var power = Power.FromWatts(10);
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(5);

        TemperatureChangeRate temperatureChangeRate = power / heatCapacity;

        Assert.That(temperatureChangeRate.KelvinsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void KelvinsPerMinute_ConvertToKelvinsPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureChangeRate.FromKelvinsPerMinute(120).KelvinsPerSecond, Is.EqualTo(2.0));
            Assert.That(TemperatureChangeRate.FromKelvinsPerSecond(1).KelvinsPerMinute, Is.EqualTo(1.0 / (2.0 / 120)).Within(1e-12));
            Assert.That(TemperatureChangeRate.Parse("120 K/min", CultureInfo.InvariantCulture).KelvinsPerSecond, Is.EqualTo(2.0));
        });
    }
}
