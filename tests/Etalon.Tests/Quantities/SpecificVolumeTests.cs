using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SpecificVolumeTests
{
    [Test]
    public void SIUnit_IsTheCubicMeterPerKilogram()
    {
        var specificVolume = SpecificVolume.FromCubicMetersPerKilogram(5);

        Assert.Multiple(() =>
        {
            Assert.That(specificVolume.Value, Is.EqualTo(5.0));
            Assert.That(specificVolume.UnitSymbol, Is.EqualTo("m³/kg"));
            Assert.That(SpecificVolume.Symbol, Is.EqualTo("m³/kg"));
        });
    }

    [Test]
    public void BaseFormula_IsCubicMeterPerKilogram()
    {
        var specificVolume = SpecificVolume.FromCubicMetersPerKilogram(1);

        Assert.That(specificVolume.BaseFormula, Is.EqualTo("kg⁻¹·m³"));
    }

    [Test]
    public void SpecificVolume_IsVolumeOverMass()
    {
        var volume = Volume.FromCubicMeters(10);
        var mass = Mass.FromKilograms(5);

        SpecificVolume specificVolume = volume / mass;

        Assert.That(specificVolume.CubicMetersPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificVolume_IsOneOverDensity()
    {
        var density = Density.FromKilogramsPerCubicMeter(4);

        SpecificVolume specificVolume = 1 / density;

        Assert.That(specificVolume.CubicMetersPerKilogram, Is.EqualTo(0.25));
    }
}
