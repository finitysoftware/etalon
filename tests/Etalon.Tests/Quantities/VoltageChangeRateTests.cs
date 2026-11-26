using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VoltageChangeRateTests
{
    [Test]
    public void SIUnit_IsTheVoltPerSecond()
    {
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(voltageChangeRate.Value, Is.EqualTo(5.0));
            Assert.That(voltageChangeRate.UnitSymbol, Is.EqualTo("V/s"));
            Assert.That(VoltageChangeRate.Symbol, Is.EqualTo("V/s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondToTheFourthPerAmpere()
    {
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(1);

        Assert.That(voltageChangeRate.BaseFormula, Is.EqualTo("kg·m²·s⁻⁴·A⁻¹"));
    }

    [Test]
    public void VoltageChangeRate_IsVoltageOverTime()
    {
        var voltage = Voltage.FromVolts(10);
        var time = Time.FromSeconds(5);

        VoltageChangeRate voltageChangeRate = voltage / time;

        Assert.That(voltageChangeRate.VoltsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void VoltageChangeRate_IsCurrentOverCapacitance()
    {
        var current = ElectricCurrent.FromAmperes(10);
        var capacitance = Capacitance.FromFarads(5);

        VoltageChangeRate voltageChangeRate = current / capacitance;

        Assert.That(voltageChangeRate.VoltsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void VoltsPerMicrosecond_ConvertToVoltsPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(VoltageChangeRate.FromVoltsPerMicrosecond(3).VoltsPerSecond, Is.EqualTo(3e6));
            Assert.That(VoltageChangeRate.FromVoltsPerSecond(1).VoltsPerMicrosecond, Is.EqualTo(1.0 / (3e6 / 3)).Within(1e-12));
            Assert.That(VoltageChangeRate.Parse("3 V/μs", CultureInfo.InvariantCulture).VoltsPerSecond, Is.EqualTo(3e6));
        });
    }
}
