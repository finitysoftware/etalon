using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ElectricFluxTests
{
    [Test]
    public void SIUnit_IsTheVoltMeter()
    {
        var electricFlux = ElectricFlux.FromVoltMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(electricFlux.Value, Is.EqualTo(5.0));
            Assert.That(electricFlux.UnitSymbol, Is.EqualTo("V·m"));
            Assert.That(ElectricFlux.Symbol, Is.EqualTo("V·m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterCubedPerSecondCubedPerAmpere()
    {
        var electricFlux = ElectricFlux.FromVoltMeters(1);

        Assert.That(electricFlux.BaseFormula, Is.EqualTo("kg·m³·s⁻³·A⁻¹"));
    }

    [Test]
    public void ElectricFlux_IsElectricFieldTimesArea()
    {
        var electricField = ElectricField.FromVoltsPerMeter(2);
        var area = Area.FromSquareMeters(5);

        ElectricFlux electricFlux = electricField * area;
        ElectricFlux reversed = area * electricField;

        Assert.Multiple(() =>
        {
            Assert.That(electricFlux.VoltMeters, Is.EqualTo(10.0));
            Assert.That(reversed.VoltMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricFlux_IsChargeOverPermittivity()
    {
        var charge = Charge.FromCoulombs(10);
        var permittivity = Permittivity.FromFaradsPerMeter(5);

        ElectricFlux electricFlux = charge / permittivity;

        Assert.That(electricFlux.VoltMeters, Is.EqualTo(2.0));
    }
}
