using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ChargeDensityTests
{
    [Test]
    public void SIUnit_IsTheCoulombPerCubicMeter()
    {
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(chargeDensity.Value, Is.EqualTo(5.0));
            Assert.That(chargeDensity.UnitSymbol, Is.EqualTo("C/m³"));
            Assert.That(ChargeDensity.Symbol, Is.EqualTo("C/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondAmperePerMeterCubed()
    {
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(1);

        Assert.That(chargeDensity.BaseFormula, Is.EqualTo("m⁻³·s·A"));
    }

    [Test]
    public void ChargeDensity_IsChargeOverVolume()
    {
        var charge = Charge.FromCoulombs(10);
        var volume = Volume.FromCubicMeters(5);

        ChargeDensity chargeDensity = charge / volume;

        Assert.That(chargeDensity.CoulombsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ChargeDensity_IsCurrentDensityOverVelocity()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        ChargeDensity chargeDensity = currentDensity / velocity;

        Assert.That(chargeDensity.CoulombsPerCubicMeter, Is.EqualTo(2.0));
    }
}
