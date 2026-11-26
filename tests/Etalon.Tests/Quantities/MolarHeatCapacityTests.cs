using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarHeatCapacityTests
{
    [Test]
    public void SIUnit_IsTheJoulePerMoleKelvin()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarHeatCapacity.Value, Is.EqualTo(5.0));
            Assert.That(molarHeatCapacity.UnitSymbol, Is.EqualTo("J/(mol·K)"));
            Assert.That(MolarHeatCapacity.Symbol, Is.EqualTo("J/(mol·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerKelvinPerMole()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(1);

        Assert.That(molarHeatCapacity.BaseFormula, Is.EqualTo("kg·m²·s⁻²·K⁻¹·mol⁻¹"));
    }

    [Test]
    public void AsMolarEntropy_KeepsTheValue()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(5);

        MolarEntropy molarEntropy = molarHeatCapacity.AsMolarEntropy();

        Assert.That(molarEntropy.JoulesPerMoleKelvin, Is.EqualTo(5.0));
    }

    [Test]
    public void MolarHeatCapacity_IsSpecificHeatCapacityTimesMolarMass()
    {
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(2);
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        MolarHeatCapacity molarHeatCapacity = specificHeatCapacity * molarMass;
        MolarHeatCapacity reversed = molarMass * specificHeatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(molarHeatCapacity.JoulesPerMoleKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerMoleKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MolarHeatCapacity_IsHeatCapacityOverAmountOfSubstance()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarHeatCapacity molarHeatCapacity = heatCapacity / amountOfSubstance;

        Assert.That(molarHeatCapacity.JoulesPerMoleKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void MolarHeatCapacity_IsMolarEnergyOverTemperatureDifference()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        MolarHeatCapacity molarHeatCapacity = molarEnergy / temperatureDifference;

        Assert.That(molarHeatCapacity.JoulesPerMoleKelvin, Is.EqualTo(2.0));
    }
}
