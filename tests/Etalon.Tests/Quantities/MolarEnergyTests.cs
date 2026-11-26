using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarEnergyTests
{
    [Test]
    public void SIUnit_IsTheJoulePerMole()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarEnergy.Value, Is.EqualTo(5.0));
            Assert.That(molarEnergy.UnitSymbol, Is.EqualTo("J/mol"));
            Assert.That(MolarEnergy.Symbol, Is.EqualTo("J/mol"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerMole()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(1);

        Assert.That(molarEnergy.BaseFormula, Is.EqualTo("kg·m²·s⁻²·mol⁻¹"));
    }

    [Test]
    public void MolarEnergy_IsMolarEntropyTimesTemperature()
    {
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(2);
        var temperature = Temperature.FromKelvins(5);

        MolarEnergy molarEnergy = molarEntropy * temperature;
        MolarEnergy reversed = temperature * molarEntropy;

        Assert.Multiple(() =>
        {
            Assert.That(molarEnergy.JoulesPerMole, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerMole, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MolarEnergy_IsMolarHeatCapacityTimesTemperatureDifference()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        MolarEnergy molarEnergy = molarHeatCapacity * temperatureDifference;
        MolarEnergy reversed = temperatureDifference * molarHeatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(molarEnergy.JoulesPerMole, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerMole, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MolarEnergy_IsSpecificEnergyTimesMolarMass()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(2);
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        MolarEnergy molarEnergy = specificEnergy * molarMass;
        MolarEnergy reversed = molarMass * specificEnergy;

        Assert.Multiple(() =>
        {
            Assert.That(molarEnergy.JoulesPerMole, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerMole, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MolarEnergy_IsEnergyOverAmountOfSubstance()
    {
        var energy = Energy.FromJoules(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarEnergy molarEnergy = energy / amountOfSubstance;

        Assert.That(molarEnergy.JoulesPerMole, Is.EqualTo(2.0));
    }
}
