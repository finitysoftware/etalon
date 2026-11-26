using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TemperatureGradientTests
{
    [Test]
    public void SIUnit_IsTheKelvinPerMeter()
    {
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(temperatureGradient.Value, Is.EqualTo(5.0));
            Assert.That(temperatureGradient.UnitSymbol, Is.EqualTo("K/m"));
            Assert.That(TemperatureGradient.Symbol, Is.EqualTo("K/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKelvinPerMeter()
    {
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(1);

        Assert.That(temperatureGradient.BaseFormula, Is.EqualTo("m⁻¹·K"));
    }

    [Test]
    public void TemperatureGradient_IsTemperatureDifferenceOverLength()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var length = Length.FromMeters(5);

        TemperatureGradient temperatureGradient = temperatureDifference / length;

        Assert.That(temperatureGradient.KelvinsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureGradient_IsPowerPerAreaOverThermalConductivity()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(5);

        TemperatureGradient temperatureGradient = powerPerArea / thermalConductivity;

        Assert.That(temperatureGradient.KelvinsPerMeter, Is.EqualTo(2.0));
    }
}
