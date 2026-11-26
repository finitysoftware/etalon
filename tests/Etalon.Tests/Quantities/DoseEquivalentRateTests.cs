using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DoseEquivalentRateTests
{
    [Test]
    public void SIUnit_IsTheSievertPerSecond()
    {
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(doseEquivalentRate.Value, Is.EqualTo(5.0));
            Assert.That(doseEquivalentRate.UnitSymbol, Is.EqualTo("Sv/s"));
            Assert.That(DoseEquivalentRate.Symbol, Is.EqualTo("Sv/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondCubed()
    {
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(1);

        Assert.That(doseEquivalentRate.BaseFormula, Is.EqualTo("m²·s⁻³"));
    }

    [Test]
    public void SievertPerHour_IsASievertInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(DoseEquivalentRate.FromSievertsPerHour(7).SievertsPerSecond, Is.EqualTo(7.0 / 3600.0));
            Assert.That(DoseEquivalentRate.FromSievertsPerSecond(10).SievertsPerHour, Is.EqualTo(36000.0));
            Assert.That(DoseEquivalentRate.Parse("7 Sv/h", CultureInfo.InvariantCulture).SievertsPerSecond, Is.EqualTo(7.0 / 3600.0));
        });
    }

    [Test]
    public void MicrosievertPerHour_IsAMillionthOfASievertInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(DoseEquivalentRate.FromMicrosievertsPerHour(7).SievertsPerSecond, Is.EqualTo(7.0 / 3.6e9));
            Assert.That(DoseEquivalentRate.FromSievertsPerSecond(1).MicrosievertsPerHour, Is.EqualTo(3.6e9));
            Assert.That(DoseEquivalentRate.Parse("7 μSv/h", CultureInfo.InvariantCulture).SievertsPerSecond, Is.EqualTo(7.0 / 3.6e9));
        });
    }

    [Test]
    public void AsAbsorbedDoseRate_KeepsTheValue()
    {
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(5);

        AbsorbedDoseRate absorbedDoseRate = doseEquivalentRate.AsAbsorbedDoseRate();

        Assert.That(absorbedDoseRate.GraysPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void DoseEquivalentRate_IsDoseEquivalentOverTime()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(10);
        var time = Time.FromSeconds(5);

        DoseEquivalentRate doseEquivalentRate = doseEquivalent / time;

        Assert.That(doseEquivalentRate.SievertsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AsSpecificPower_KeepsTheValue()
    {
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(5);

        SpecificPower specificPower = doseEquivalentRate.AsSpecificPower();

        Assert.That(specificPower.WattsPerKilogram, Is.EqualTo(5.0));
    }
}
