using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DoseEquivalentTests
{
    [Test]
    public void SIUnit_IsTheSievert()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(5);

        Assert.Multiple(() =>
        {
            Assert.That(doseEquivalent.Value, Is.EqualTo(5.0));
            Assert.That(doseEquivalent.UnitSymbol, Is.EqualTo("Sv"));
            Assert.That(DoseEquivalent.Symbol, Is.EqualTo("Sv"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondSquared()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(1);

        Assert.That(doseEquivalent.BaseFormula, Is.EqualTo("m²·s⁻²"));
    }

    [Test]
    public void Rem_IsAHundredthOfASievert()
    {
        Assert.Multiple(() =>
        {
            Assert.That(DoseEquivalent.FromRems(1).Sieverts, Is.EqualTo(0.01));
            Assert.That(DoseEquivalent.FromSieverts(1).Rems, Is.EqualTo(100.0));
            Assert.That(DoseEquivalent.Parse("1 rem", CultureInfo.InvariantCulture).Sieverts, Is.EqualTo(0.01));
        });
    }

    [Test]
    public void DoseEquivalent_IsDoseEquivalentRateTimesTime()
    {
        var doseEquivalentRate = DoseEquivalentRate.FromSievertsPerSecond(2);
        var time = Time.FromSeconds(5);

        DoseEquivalent doseEquivalent = doseEquivalentRate * time;
        DoseEquivalent reversed = time * doseEquivalentRate;

        Assert.Multiple(() =>
        {
            Assert.That(doseEquivalent.Sieverts, Is.EqualTo(10.0));
            Assert.That(reversed.Sieverts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfRadiation_IsTheAbsorbedDoseTimesTheWeightingFactor()
    {
        var absorbedDose = AbsorbedDose.FromGrays(2);

        DoseEquivalent doseEquivalent = DoseEquivalent.OfRadiation(absorbedDose, 20);

        Assert.That(doseEquivalent.Sieverts, Is.EqualTo(40.0));
    }

    [Test]
    public void AsAbsorbedDose_KeepsTheValue()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(5);

        AbsorbedDose absorbedDose = doseEquivalent.AsAbsorbedDose();

        Assert.That(absorbedDose.Grays, Is.EqualTo(5.0));
    }

    [Test]
    public void AsSpecificEnergy_KeepsTheValue()
    {
        var doseEquivalent = DoseEquivalent.FromSieverts(5);

        SpecificEnergy specificEnergy = doseEquivalent.AsSpecificEnergy();

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(5.0));
    }
}
