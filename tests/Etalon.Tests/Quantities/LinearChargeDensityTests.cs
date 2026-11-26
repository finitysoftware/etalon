using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LinearChargeDensityTests
{
    [Test]
    public void SIUnit_IsTheCoulombPerMeter()
    {
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(linearChargeDensity.Value, Is.EqualTo(5.0));
            Assert.That(linearChargeDensity.UnitSymbol, Is.EqualTo("C/m"));
            Assert.That(LinearChargeDensity.Symbol, Is.EqualTo("C/m"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondAmperePerMeter()
    {
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(1);

        Assert.That(linearChargeDensity.BaseFormula, Is.EqualTo("m⁻¹·s·A"));
    }

    [Test]
    public void LinearChargeDensity_IsChargeOverLength()
    {
        var charge = Charge.FromCoulombs(10);
        var length = Length.FromMeters(5);

        LinearChargeDensity linearChargeDensity = charge / length;

        Assert.That(linearChargeDensity.CoulombsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void LinearChargeDensity_IsElectricCurrentOverVelocity()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        LinearChargeDensity linearChargeDensity = electricCurrent / velocity;

        Assert.That(linearChargeDensity.CoulombsPerMeter, Is.EqualTo(2.0));
    }
}
