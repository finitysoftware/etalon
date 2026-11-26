using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarVolumeTests
{
    [Test]
    public void SIUnit_IsTheCubicMeterPerMole()
    {
        var molarVolume = MolarVolume.FromCubicMetersPerMole(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarVolume.Value, Is.EqualTo(5.0));
            Assert.That(molarVolume.UnitSymbol, Is.EqualTo("m³/mol"));
            Assert.That(MolarVolume.Symbol, Is.EqualTo("m³/mol"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterCubedPerMole()
    {
        var molarVolume = MolarVolume.FromCubicMetersPerMole(1);

        Assert.That(molarVolume.BaseFormula, Is.EqualTo("m³·mol⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(MolarVolume).GetMethod("FromKilocubicMetersPerMole");
        var unprefixed = typeof(MolarVolume).GetMethod("FromCubicMetersPerMole");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void LiterPerMole_IsAThousandthOfACubicMeterPerMole()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MolarVolume.FromLitersPerMole(1).CubicMetersPerMole, Is.EqualTo(0.001));
            Assert.That(MolarVolume.FromCubicMetersPerMole(1).LitersPerMole, Is.EqualTo(1000.0));
            Assert.That(MolarVolume.Parse("1 L/mol", CultureInfo.InvariantCulture).CubicMetersPerMole, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void MolarVolume_IsMolarMassOverDensity()
    {
        var molarMass = MolarMass.FromKilogramsPerMole(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        MolarVolume molarVolume = molarMass / density;

        Assert.That(molarVolume.CubicMetersPerMole, Is.EqualTo(2.0));
    }

    [Test]
    public void MolarVolume_IsVolumeOverAmountOfSubstance()
    {
        var volume = Volume.FromCubicMeters(10);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        MolarVolume molarVolume = volume / amountOfSubstance;

        Assert.That(molarVolume.CubicMetersPerMole, Is.EqualTo(2.0));
    }
}
