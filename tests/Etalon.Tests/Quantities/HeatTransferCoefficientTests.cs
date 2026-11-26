using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class HeatTransferCoefficientTests
{
    [Test]
    public void SIUnit_IsTheWattPerSquareMeterKelvin()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(heatTransferCoefficient.Value, Is.EqualTo(5.0));
            Assert.That(heatTransferCoefficient.UnitSymbol, Is.EqualTo("W/(m²·K)"));
            Assert.That(HeatTransferCoefficient.Symbol, Is.EqualTo("W/(m²·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondCubedPerKelvin()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(1);

        Assert.That(heatTransferCoefficient.BaseFormula, Is.EqualTo("kg·s⁻³·K⁻¹"));
    }

    [Test]
    public void HeatTransferCoefficient_IsPowerPerAreaOverTemperatureDifference()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        HeatTransferCoefficient heatTransferCoefficient = powerPerArea / temperatureDifference;

        Assert.That(heatTransferCoefficient.WattsPerSquareMeterKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void HeatTransferCoefficient_IsThermalConductanceOverArea()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(10);
        var area = Area.FromSquareMeters(5);

        HeatTransferCoefficient heatTransferCoefficient = thermalConductance / area;

        Assert.That(heatTransferCoefficient.WattsPerSquareMeterKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void OfLayer_IsTheConductivityOverTheThickness()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(0.5);
        var thickness = Length.FromMeters(0.2);

        HeatTransferCoefficient coefficient = HeatTransferCoefficient.OfLayer(thermalConductivity, thickness);

        Assert.That(coefficient.WattsPerSquareMeterKelvin, Is.EqualTo(2.5));
    }

    [Test]
    public void BritishThermalUnitPerHourSquareFootDegreeFahrenheit_ConvertsToWattsPerSquareMeterKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(HeatTransferCoefficient.FromBritishThermalUnitsPerHourSquareFootDegreeFahrenheit(1).WattsPerSquareMeterKelvin, Is.EqualTo(5.678263341113488));
            Assert.That(HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(5.678263341113488).BritishThermalUnitsPerHourSquareFootDegreeFahrenheit, Is.EqualTo(1.0));
            Assert.That(HeatTransferCoefficient.Parse("1 BTU/(h·ft²·°F)", CultureInfo.InvariantCulture).WattsPerSquareMeterKelvin, Is.EqualTo(5.678263341113488));
        });
    }
}
