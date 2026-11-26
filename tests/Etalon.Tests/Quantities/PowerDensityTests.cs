using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PowerDensityTests
{
    [Test]
    public void SIUnit_IsTheWattPerCubicMeter()
    {
        var powerDensity = PowerDensity.FromWattsPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(powerDensity.Value, Is.EqualTo(5.0));
            Assert.That(powerDensity.UnitSymbol, Is.EqualTo("W/m³"));
            Assert.That(PowerDensity.Symbol, Is.EqualTo("W/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondCubed()
    {
        var powerDensity = PowerDensity.FromWattsPerCubicMeter(1);

        Assert.That(powerDensity.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻³"));
    }

    [Test]
    public void PowerDensity_IsPowerOverVolume()
    {
        var power = Power.FromWatts(10);
        var volume = Volume.FromCubicMeters(5);

        PowerDensity powerDensity = power / volume;

        Assert.That(powerDensity.WattsPerCubicMeter, Is.EqualTo(2.0));
    }
}
