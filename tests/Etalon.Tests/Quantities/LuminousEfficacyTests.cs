using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LuminousEfficacyTests
{
    [Test]
    public void SIUnit_IsTheLumenPerWatt()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(5);

        Assert.Multiple(() =>
        {
            Assert.That(luminousEfficacy.Value, Is.EqualTo(5.0));
            Assert.That(luminousEfficacy.UnitSymbol, Is.EqualTo("lm/W"));
            Assert.That(LuminousEfficacy.Symbol, Is.EqualTo("lm/W"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondCubedCandelaPerKilogramPerMeterSquared()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(1);

        Assert.That(luminousEfficacy.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s³·cd"));
    }

    [Test]
    public void LuminousEfficacy_IsIlluminanceOverPowerPerArea()
    {
        var illuminance = Illuminance.FromLux(10);
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(5);

        LuminousEfficacy luminousEfficacy = illuminance / powerPerArea;

        Assert.That(luminousEfficacy.LumensPerWatt, Is.EqualTo(2.0));
    }

    [Test]
    public void LuminousEfficacy_IsLuminanceOverRadiance()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(10);
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(5);

        LuminousEfficacy luminousEfficacy = luminance / radiance;

        Assert.That(luminousEfficacy.LumensPerWatt, Is.EqualTo(2.0));
    }

    [Test]
    public void LuminousEfficacy_IsLuminousFluxOverPower()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var power = Power.FromWatts(5);

        LuminousEfficacy luminousEfficacy = luminousFlux / power;

        Assert.That(luminousEfficacy.LumensPerWatt, Is.EqualTo(2.0));
    }

    [Test]
    public void LuminousEfficacy_IsLuminousIntensityOverRadiantIntensity()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(10);
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(5);

        LuminousEfficacy luminousEfficacy = luminousIntensity / radiantIntensity;

        Assert.That(luminousEfficacy.LumensPerWatt, Is.EqualTo(2.0));
    }
}
