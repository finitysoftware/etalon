using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AbsorbedDoseTests
{
    [Test]
    public void SIUnit_IsTheGray()
    {
        var absorbedDose = AbsorbedDose.FromGrays(5);

        Assert.Multiple(() =>
        {
            Assert.That(absorbedDose.Value, Is.EqualTo(5.0));
            Assert.That(absorbedDose.UnitSymbol, Is.EqualTo("Gy"));
            Assert.That(AbsorbedDose.Symbol, Is.EqualTo("Gy"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondSquared()
    {
        var absorbedDose = AbsorbedDose.FromGrays(1);

        Assert.That(absorbedDose.BaseFormula, Is.EqualTo("m²·s⁻²"));
    }

    [Test]
    public void Rad_IsAHundredthOfAGray()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AbsorbedDose.FromRads(1).Grays, Is.EqualTo(0.01));
            Assert.That(AbsorbedDose.FromGrays(1).Rads, Is.EqualTo(100.0));
            Assert.That(AbsorbedDose.Parse("1 rad", CultureInfo.InvariantCulture).Grays, Is.EqualTo(0.01));
        });
    }

    [Test]
    public void AbsorbedDose_IsAbsorbedDoseRateTimesTime()
    {
        var absorbedDoseRate = AbsorbedDoseRate.FromGraysPerSecond(2);
        var time = Time.FromSeconds(5);

        AbsorbedDose absorbedDose = absorbedDoseRate * time;
        AbsorbedDose reversed = time * absorbedDoseRate;

        Assert.Multiple(() =>
        {
            Assert.That(absorbedDose.Grays, Is.EqualTo(10.0));
            Assert.That(reversed.Grays, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AbsorbedDose_ScaledByARatio_IsStillAnAbsorbedDose()
    {
        var absorbedDose = AbsorbedDose.FromGrays(4);
        var half = Ratio.FromDecimalFractions(0.5);

        AbsorbedDose scaled = absorbedDose * half;

        Assert.That(scaled.Grays, Is.EqualTo(2.0));
    }

    [Test]
    public void AsDoseEquivalent_KeepsTheValue()
    {
        var absorbedDose = AbsorbedDose.FromGrays(5);

        DoseEquivalent doseEquivalent = absorbedDose.AsDoseEquivalent();

        Assert.That(doseEquivalent.Sieverts, Is.EqualTo(5.0));
    }

    [Test]
    public void AsSpecificEnergy_KeepsTheValue()
    {
        var absorbedDose = AbsorbedDose.FromGrays(5);

        SpecificEnergy specificEnergy = absorbedDose.AsSpecificEnergy();

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(5.0));
    }
}
