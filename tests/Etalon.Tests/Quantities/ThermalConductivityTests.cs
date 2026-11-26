using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ThermalConductivityTests
{
    [Test]
    public void SIUnit_IsTheWattPerMeterKelvin()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(thermalConductivity.Value, Is.EqualTo(5.0));
            Assert.That(thermalConductivity.UnitSymbol, Is.EqualTo("W/(m·K)"));
            Assert.That(ThermalConductivity.Symbol, Is.EqualTo("W/(m·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterPerSecondCubedPerKelvin()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(1);

        Assert.That(thermalConductivity.BaseFormula, Is.EqualTo("kg·m·s⁻³·K⁻¹"));
    }

    [Test]
    public void ThermalConductivity_IsPowerPerAreaOverTemperatureGradient()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(5);

        ThermalConductivity thermalConductivity = powerPerArea / temperatureGradient;

        Assert.That(thermalConductivity.WattsPerMeterKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void BritishThermalUnitPerHourFootDegreeFahrenheit_ConvertsToWattsPerMeterKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ThermalConductivity.FromBritishThermalUnitsPerHourFootDegreeFahrenheit(1).WattsPerMeterKelvin, Is.EqualTo(1.7307346663713912));
            Assert.That(ThermalConductivity.FromWattsPerMeterKelvin(1.7307346663713912).BritishThermalUnitsPerHourFootDegreeFahrenheit, Is.EqualTo(1.0));
            Assert.That(ThermalConductivity.Parse("1 BTU/(h·ft·°F)", CultureInfo.InvariantCulture).WattsPerMeterKelvin, Is.EqualTo(1.7307346663713912));
        });
    }

    [Test]
    public void ThermalConductivity_IsThermalDiffusivityTimesVolumetricHeatCapacity()
    {
        var thermalDiffusivity = ThermalDiffusivity.FromSquareMetersPerSecond(2);
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(5);

        ThermalConductivity thermalConductivity = thermalDiffusivity * volumetricHeatCapacity;
        ThermalConductivity reversed = volumetricHeatCapacity * thermalDiffusivity;

        Assert.Multiple(() =>
        {
            Assert.That(thermalConductivity.WattsPerMeterKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerMeterKelvin, Is.EqualTo(10.0));
        });
    }
}
