using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarMassTests
{
    [Test]
    public void SIUnit_IsTheKilogramPerMole()
    {
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarMass.Value, Is.EqualTo(5.0));
            Assert.That(molarMass.UnitSymbol, Is.EqualTo("kg/mol"));
            Assert.That(MolarMass.Symbol, Is.EqualTo("kg/mol"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMole()
    {
        var molarMass = MolarMass.FromKilogramsPerMole(1);

        Assert.That(molarMass.BaseFormula, Is.EqualTo("kg·mol⁻¹"));
    }

    [Test]
    public void MolarMass_IsMolarVolumeTimesDensity()
    {
        var molarVolume = MolarVolume.FromCubicMetersPerMole(2);
        var density = Density.FromKilogramsPerCubicMeter(5);

        MolarMass molarMass = molarVolume * density;
        MolarMass reversed = density * molarVolume;

        Assert.Multiple(() =>
        {
            Assert.That(molarMass.KilogramsPerMole, Is.EqualTo(10.0));
            Assert.That(reversed.KilogramsPerMole, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void GramPerMole_IsAThousandthOfAKilogramPerMole()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MolarMass.FromGramsPerMole(1).KilogramsPerMole, Is.EqualTo(0.001));
            Assert.That(MolarMass.FromKilogramsPerMole(1).GramsPerMole, Is.EqualTo(1000.0));
            Assert.That(MolarMass.Parse("1 g/mol", CultureInfo.InvariantCulture).KilogramsPerMole, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void MolarMass_IsMassOverAmountOfSubstance()
    {
        var mass = Mass.FromKilograms(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarMass molarMass = mass / amountOfSubstance;

        Assert.That(molarMass.KilogramsPerMole, Is.EqualTo(2.0));
    }

    [Test]
    public void MolarMass_IsMolarEnergyOverSpecificEnergy()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        MolarMass molarMass = molarEnergy / specificEnergy;

        Assert.That(molarMass.KilogramsPerMole, Is.EqualTo(2.0));
    }

    [Test]
    public void MolarMass_IsMolarHeatCapacityOverSpecificHeatCapacity()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(10);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        MolarMass molarMass = molarHeatCapacity / specificHeatCapacity;

        Assert.That(molarMass.KilogramsPerMole, Is.EqualTo(2.0));
    }
}
