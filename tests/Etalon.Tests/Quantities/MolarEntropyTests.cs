using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarEntropyTests
{
    [Test]
    public void SIUnit_IsTheJoulePerMoleKelvin()
    {
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarEntropy.Value, Is.EqualTo(5.0));
            Assert.That(molarEntropy.UnitSymbol, Is.EqualTo("J/(mol·K)"));
            Assert.That(MolarEntropy.Symbol, Is.EqualTo("J/(mol·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerKelvinPerMole()
    {
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(1);

        Assert.That(molarEntropy.BaseFormula, Is.EqualTo("kg·m²·s⁻²·K⁻¹·mol⁻¹"));
    }

    [Test]
    public void AsMolarHeatCapacity_KeepsTheValue()
    {
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(5);

        MolarHeatCapacity molarHeatCapacity = molarEntropy.AsMolarHeatCapacity();

        Assert.That(molarHeatCapacity.JoulesPerMoleKelvin, Is.EqualTo(5.0));
    }

    [Test]
    public void MolarEntropy_IsEntropyOverAmountOfSubstance()
    {
        var entropy = Entropy.FromJoulesPerKelvin(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarEntropy molarEntropy = entropy / amountOfSubstance;

        Assert.That(molarEntropy.JoulesPerMoleKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void MolarEntropy_IsMolarEnergyOverTemperature()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var temperature = Temperature.FromKelvins(5);

        MolarEntropy molarEntropy = molarEnergy / temperature;

        Assert.That(molarEntropy.JoulesPerMoleKelvin, Is.EqualTo(2.0));
    }
}
