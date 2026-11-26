using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarChargeTests
{
    [Test]
    public void SIUnit_IsTheCoulombPerMole()
    {
        var molarCharge = MolarCharge.FromCoulombsPerMole(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarCharge.Value, Is.EqualTo(5.0));
            Assert.That(molarCharge.UnitSymbol, Is.EqualTo("C/mol"));
            Assert.That(MolarCharge.Symbol, Is.EqualTo("C/mol"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondAmperePerMole()
    {
        var molarCharge = MolarCharge.FromCoulombsPerMole(1);

        Assert.That(molarCharge.BaseFormula, Is.EqualTo("s·A·mol⁻¹"));
    }

    [Test]
    public void MolarCharge_IsChargeOverAmountOfSubstance()
    {
        var charge = Charge.FromCoulombs(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarCharge molarCharge = charge / amountOfSubstance;

        Assert.That(molarCharge.CoulombsPerMole, Is.EqualTo(2.0));
    }
}
