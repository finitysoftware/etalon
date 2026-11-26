using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AmountOfSubstanceTests
{
    [Test]
    public void SIUnit_IsTheMole()
    {
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Assert.Multiple(() =>
        {
            Assert.That(amountOfSubstance.Value, Is.EqualTo(5.0));
            Assert.That(amountOfSubstance.UnitSymbol, Is.EqualTo("mol"));
            Assert.That(AmountOfSubstance.Symbol, Is.EqualTo("mol"));
        });
    }

    [Test]
    public void BaseFormula_IsMole()
    {
        var amountOfSubstance = AmountOfSubstance.FromMoles(1);

        Assert.That(amountOfSubstance.BaseFormula, Is.EqualTo("mol"));
    }

    [Test]
    public void AmountOfSubstance_IsMolarConcentrationTimesVolume()
    {
        var molarConcentration = MolarConcentration.FromMolesPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        AmountOfSubstance amountOfSubstance = molarConcentration * volume;
        AmountOfSubstance reversed = volume * molarConcentration;

        Assert.Multiple(() =>
        {
            Assert.That(amountOfSubstance.Moles, Is.EqualTo(10.0));
            Assert.That(reversed.Moles, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AmountOfSubstance_IsChargeOverMolarCharge()
    {
        var charge = Charge.FromCoulombs(10);
        var molarCharge = MolarCharge.FromCoulombsPerMole(5);

        AmountOfSubstance amountOfSubstance = charge / molarCharge;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void AmountOfSubstance_IsEnergyOverMolarEnergy()
    {
        var energy = Energy.FromJoules(10);
        var molarEnergy = MolarEnergy.FromJoulesPerMole(5);

        AmountOfSubstance amountOfSubstance = energy / molarEnergy;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void AmountOfSubstance_IsEntropyOverMolarEntropy()
    {
        var entropy = Entropy.FromJoulesPerKelvin(10);
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(5);

        AmountOfSubstance amountOfSubstance = entropy / molarEntropy;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void AmountOfSubstance_IsHeatCapacityOverMolarHeatCapacity()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(5);

        AmountOfSubstance amountOfSubstance = heatCapacity / molarHeatCapacity;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void AmountOfSubstance_IsMassOverMolarMass()
    {
        var mass = Mass.FromKilograms(10);
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        AmountOfSubstance amountOfSubstance = mass / molarMass;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void AmountOfSubstance_IsVolumeOverMolarVolume()
    {
        var volume = Volume.FromCubicMeters(10);
        var molarVolume = MolarVolume.FromCubicMetersPerMole(5);

        AmountOfSubstance amountOfSubstance = volume / molarVolume;

        Assert.That(amountOfSubstance.Moles, Is.EqualTo(2.0));
    }

    [Test]
    public void OfParticles_IsTheCountOverTheAvogadroConstant()
    {
        var count = 2 * 6.02214076e23;

        AmountOfSubstance amount = AmountOfSubstance.OfParticles(count);

        Assert.That(amount.Moles, Is.EqualTo(2.0));
    }
}
