using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class EntropyTests
{
    [Test]
    public void SIUnit_IsTheJoulePerKelvin()
    {
        var entropy = Entropy.FromJoulesPerKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(entropy.Value, Is.EqualTo(5.0));
            Assert.That(entropy.UnitSymbol, Is.EqualTo("J/K"));
            Assert.That(Entropy.Symbol, Is.EqualTo("J/K"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerKelvin()
    {
        var entropy = Entropy.FromJoulesPerKelvin(1);

        Assert.That(entropy.BaseFormula, Is.EqualTo("kg·m²·s⁻²·K⁻¹"));
    }

    [Test]
    public void Entropy_IsMolarEntropyTimesAmountOfSubstance()
    {
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Entropy entropy = molarEntropy * amountOfSubstance;
        Entropy reversed = amountOfSubstance * molarEntropy;

        Assert.Multiple(() =>
        {
            Assert.That(entropy.JoulesPerKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Entropy_IsEnergyOverTemperature()
    {
        var energy = Energy.FromJoules(10);
        var temperature = Temperature.FromKelvins(5);

        Entropy entropy = energy / temperature;

        Assert.That(entropy.JoulesPerKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void Entropy_IsHeatOverTemperature()
    {
        var heat = Heat.FromJoules(10);
        var temperature = Temperature.FromKelvins(5);

        Entropy entropy = heat / temperature;

        Assert.That(entropy.JoulesPerKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void AsHeatCapacity_KeepsTheValue()
    {
        var entropy = Entropy.FromJoulesPerKelvin(5);

        HeatCapacity heatCapacity = entropy.AsHeatCapacity();

        Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(5.0));
    }

    [Test]
    public void Entropy_IsNotEnergyOverATemperatureDifference()
    {
        var missing = typeof(Energy).GetMethod("op_Division", new[] { typeof(Energy), typeof(TemperatureDifference) });
        var neighbour = typeof(Energy).GetMethod("op_Division", new[] { typeof(Energy), typeof(Temperature) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
