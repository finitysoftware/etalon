using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AbsorbedDoseRateTests
{
    [Test]
    public void SIUnit_IsTheGrayPerSecond()
    {
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(absorbedDoseRate.Value, Is.EqualTo(5.0));
            Assert.That(absorbedDoseRate.UnitSymbol, Is.EqualTo("Gy/s"));
            Assert.That(AbsorbedDoseRate.Symbol, Is.EqualTo("Gy/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondCubed()
    {
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(1);

        Assert.That(absorbedDoseRate.BaseFormula, Is.EqualTo("m²·s⁻³"));
    }

    [Test]
    public void GrayPerHour_IsAGrayInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AbsorbedDoseRate.FromGraysPerHour(7).GraysPerSecond, Is.EqualTo(7.0 / 3600.0));
            Assert.That(AbsorbedDoseRate.FromGraysPerSecond(10).GraysPerHour, Is.EqualTo(36000.0));
            Assert.That(AbsorbedDoseRate.Parse("7 Gy/h", CultureInfo.InvariantCulture).GraysPerSecond, Is.EqualTo(7.0 / 3600.0));
        });
    }

    [Test]
    public void AsDoseEquivalentRate_KeepsTheValue()
    {
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(5);

        DoseEquivalentRate doseEquivalentRate = absorbedDoseRate.AsDoseEquivalentRate();

        Assert.That(doseEquivalentRate.SievertsPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void AbsorbedDoseRate_IsAbsorbedDoseOverTime()
    {
        var absorbedDose = AbsorbedDose.FromGrays(10);
        var time = Time.FromSeconds(5);

        AbsorbedDoseRate absorbedDoseRate = absorbedDose / time;

        Assert.That(absorbedDoseRate.GraysPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AsSpecificPower_KeepsTheValue()
    {
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(5);

        SpecificPower specificPower = absorbedDoseRate.AsSpecificPower();

        Assert.That(specificPower.WattsPerKilogram, Is.EqualTo(5.0));
    }
}
