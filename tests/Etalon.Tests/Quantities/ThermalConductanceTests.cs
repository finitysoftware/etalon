using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ThermalConductanceTests
{
    [Test]
    public void SIUnit_IsTheWattPerKelvin()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(thermalConductance.Value, Is.EqualTo(5.0));
            Assert.That(thermalConductance.UnitSymbol, Is.EqualTo("W/K"));
            Assert.That(ThermalConductance.Symbol, Is.EqualTo("W/K"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubedPerKelvin()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(1);

        Assert.That(thermalConductance.BaseFormula, Is.EqualTo("kg·m²·s⁻³·K⁻¹"));
    }

    [Test]
    public void ThermalConductance_IsHeatTransferCoefficientTimesArea()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(2);
        var area = Area.FromSquareMeters(5);

        ThermalConductance thermalConductance = heatTransferCoefficient * area;
        ThermalConductance reversed = area * heatTransferCoefficient;

        Assert.Multiple(() =>
        {
            Assert.That(thermalConductance.WattsPerKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ThermalConductance_IsANumberOverThermalResistance()
    {
        var thermalResistance = ThermalResistance.FromKelvinsPerWatt(4);

        ThermalConductance thermalConductance = 1 / thermalResistance;

        Assert.That(thermalConductance.WattsPerKelvin, Is.EqualTo(0.25));
    }

    [Test]
    public void ThermalConductance_IsPowerOverTemperatureDifference()
    {
        var power = Power.FromWatts(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        ThermalConductance thermalConductance = power / temperatureDifference;

        Assert.That(thermalConductance.WattsPerKelvin, Is.EqualTo(2.0));
    }
}
