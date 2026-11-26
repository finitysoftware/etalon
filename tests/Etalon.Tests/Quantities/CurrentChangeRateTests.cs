using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class CurrentChangeRateTests
{
    [Test]
    public void SIUnit_IsTheAmperePerSecond()
    {
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(currentChangeRate.Value, Is.EqualTo(5.0));
            Assert.That(currentChangeRate.UnitSymbol, Is.EqualTo("A/s"));
            Assert.That(CurrentChangeRate.Symbol, Is.EqualTo("A/s"));
        });
    }

    [Test]
    public void BaseFormula_IsAmperePerSecond()
    {
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(1);

        Assert.That(currentChangeRate.BaseFormula, Is.EqualTo("s⁻¹·A"));
    }

    [Test]
    public void CurrentChangeRate_IsCurrentOverTime()
    {
        var current = ElectricCurrent.FromAmperes(10);
        var time = Time.FromSeconds(5);

        CurrentChangeRate currentChangeRate = current / time;

        Assert.That(currentChangeRate.AmperesPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void CurrentChangeRate_IsVoltageOverInductance()
    {
        var voltage = Voltage.FromVolts(10);
        var inductance = Inductance.FromHenries(5);

        CurrentChangeRate currentChangeRate = voltage / inductance;

        Assert.That(currentChangeRate.AmperesPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AmperesPerMicrosecond_ConvertToAmperesPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CurrentChangeRate.FromAmperesPerMicrosecond(3).AmperesPerSecond, Is.EqualTo(3e6));
            Assert.That(CurrentChangeRate.FromAmperesPerSecond(1).AmperesPerMicrosecond, Is.EqualTo(1.0 / (3e6 / 3)).Within(1e-12));
            Assert.That(CurrentChangeRate.Parse("3 A/μs", CultureInfo.InvariantCulture).AmperesPerSecond, Is.EqualTo(3e6));
        });
    }
}
