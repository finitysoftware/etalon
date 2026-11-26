using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TemperatureDifferenceTests
{
    [Test]
    public void SIUnit_IsTheKelvin()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Assert.Multiple(() =>
        {
            Assert.That(temperatureDifference.Value, Is.EqualTo(5.0));
            Assert.That(temperatureDifference.UnitSymbol, Is.EqualTo("K"));
            Assert.That(TemperatureDifference.Symbol, Is.EqualTo("K"));
        });
    }

    [Test]
    public void BaseFormula_IsKelvin()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(1);

        Assert.That(temperatureDifference.BaseFormula, Is.EqualTo("K"));
    }

    [Test]
    public void DegreeCelsius_IsAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesCelsius(1).Kelvins, Is.EqualTo(1.0));
            Assert.That(TemperatureDifference.FromKelvins(1).DegreesCelsius, Is.EqualTo(1.0));
            Assert.That(TemperatureDifference.Parse("1 Δ°C", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(1.0));
        });
    }

    [Test]
    public void DegreeFahrenheit_IsFiveNinthsOfAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesFahrenheit(1).Kelvins, Is.EqualTo(0.5555555555555556));
            Assert.That(TemperatureDifference.FromKelvins(1).DegreesFahrenheit, Is.EqualTo(1.8).Within(1e-12));
            Assert.That(TemperatureDifference.Parse("1 Δ°F", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(0.5555555555555556));
        });
    }

    [Test]
    public void DegreeFahrenheit_IsExactlyFiveNinthsOfAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesFahrenheit(7).Kelvins, Is.EqualTo(35.0 / 9.0));
            Assert.That(TemperatureDifference.FromKelvins(5).DegreesFahrenheit, Is.EqualTo(9.0));
        });
    }

    [Test]
    public void DegreeRankine_IsFiveNinthsOfAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesRankine(1).Kelvins, Is.EqualTo(0.5555555555555556));
            Assert.That(TemperatureDifference.FromKelvins(1).DegreesRankine, Is.EqualTo(1.8).Within(1e-12));
            Assert.That(TemperatureDifference.Parse("1 Δ°R", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(0.5555555555555556));
        });
    }

    [Test]
    public void TemperatureDifference_IsTemperatureDifferenceTimesRatio()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(2);
        var ratio = Ratio.FromDecimalFractions(5);

        TemperatureDifference product = temperatureDifference * ratio;
        TemperatureDifference reversed = ratio * temperatureDifference;

        Assert.Multiple(() =>
        {
            Assert.That(product.Kelvins, Is.EqualTo(10.0));
            Assert.That(reversed.Kelvins, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void TemperatureDifference_IsThermalResistanceTimesPower()
    {
        var thermalResistance = ThermalResistance.FromKelvinsPerWatt(2);
        var power = Power.FromWatts(5);

        TemperatureDifference temperatureDifference = thermalResistance * power;
        TemperatureDifference reversed = power * thermalResistance;

        Assert.Multiple(() =>
        {
            Assert.That(temperatureDifference.Kelvins, Is.EqualTo(10.0));
            Assert.That(reversed.Kelvins, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void TemperatureDifference_IsHeatOverHeatCapacity()
    {
        var heat = Heat.FromJoules(10);
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(5);

        TemperatureDifference temperatureDifference = heat / heatCapacity;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsMolarEnergyOverMolarHeatCapacity()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(5);

        TemperatureDifference temperatureDifference = molarEnergy / molarHeatCapacity;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsPowerOverThermalConductance()
    {
        var power = Power.FromWatts(10);
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(5);

        TemperatureDifference temperatureDifference = power / thermalConductance;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsPowerPerAreaOverHeatTransferCoefficient()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(5);

        TemperatureDifference temperatureDifference = powerPerArea / heatTransferCoefficient;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsRatioOverThermalExpansionCoefficient()
    {
        var ratio = Ratio.FromDecimalFractions(10);
        var thermalExpansionCoefficient = ThermalExpansionCoefficient.FromReciprocalKelvins(5);

        TemperatureDifference temperatureDifference = ratio / thermalExpansionCoefficient;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsSpecificEnergyOverSpecificHeatCapacity()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        TemperatureDifference temperatureDifference = specificEnergy / specificHeatCapacity;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void TemperatureDifference_IsTemperatureMinusTemperature()
    {
        var temperature = Temperature.FromKelvins(10);
        var subtrahend = Temperature.FromKelvins(5);

        TemperatureDifference temperatureDifference = temperature - subtrahend;

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTemperature_KeepsTheValue()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Temperature temperature = temperatureDifference.AsTemperature();

        Assert.That(temperature.Kelvins, Is.EqualTo(5.0));
    }

    [Test]
    public void TemperatureDifference_IsTemperatureGradientTimesLength()
    {
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(2);
        var length = Length.FromMeters(5);

        TemperatureDifference temperatureDifference = temperatureGradient * length;
        TemperatureDifference reversed = length * temperatureGradient;

        Assert.Multiple(() =>
        {
            Assert.That(temperatureDifference.Kelvins, Is.EqualTo(10.0));
            Assert.That(reversed.Kelvins, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void TemperatureDifference_IsTemperatureChangeRateTimesTime()
    {
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(2);
        var time = Time.FromSeconds(5);

        TemperatureDifference temperatureDifference = temperatureChangeRate * time;
        TemperatureDifference reversed = time * temperatureChangeRate;

        Assert.Multiple(() =>
        {
            Assert.That(temperatureDifference.Kelvins, Is.EqualTo(10.0));
            Assert.That(reversed.Kelvins, Is.EqualTo(10.0));
        });
    }
}
