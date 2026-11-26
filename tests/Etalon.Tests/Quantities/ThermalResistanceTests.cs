using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ThermalResistanceTests
{
    [Test]
    public void SIUnit_IsTheKelvinPerWatt()
    {
        var thermalResistance = ThermalResistance.FromKelvinsPerWatt(5);

        Assert.Multiple(() =>
        {
            Assert.That(thermalResistance.Value, Is.EqualTo(5.0));
            Assert.That(thermalResistance.UnitSymbol, Is.EqualTo("K/W"));
            Assert.That(ThermalResistance.Symbol, Is.EqualTo("K/W"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondCubedKelvinPerKilogramPerMeterSquared()
    {
        var thermalResistance = ThermalResistance.FromKelvinsPerWatt(1);

        Assert.That(thermalResistance.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s³·K"));
    }

    [Test]
    public void ThermalResistance_IsANumberOverThermalConductance()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(4);

        ThermalResistance thermalResistance = 1 / thermalConductance;

        Assert.That(thermalResistance.KelvinsPerWatt, Is.EqualTo(0.25));
    }

    [Test]
    public void ThermalResistance_IsTemperatureDifferenceOverPower()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var power = Power.FromWatts(5);

        ThermalResistance thermalResistance = temperatureDifference / power;

        Assert.That(thermalResistance.KelvinsPerWatt, Is.EqualTo(2.0));
    }

    [Test]
    public void OfWall_IsTheThicknessOverTheConductivityAndTheArea()
    {
        var thickness = Length.FromMeters(0.2);
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(0.5);
        var area = Area.FromSquareMeters(4);

        ThermalResistance resistance = ThermalResistance.OfWall(thickness, thermalConductivity, area);

        Assert.That(resistance.KelvinsPerWatt, Is.EqualTo(0.1).Within(1e-12));
    }
}
