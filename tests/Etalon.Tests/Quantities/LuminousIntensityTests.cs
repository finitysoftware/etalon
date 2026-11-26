using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LuminousIntensityTests
{
    [Test]
    public void SIUnit_IsTheCandela()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(5);

        Assert.Multiple(() =>
        {
            Assert.That(luminousIntensity.Value, Is.EqualTo(5.0));
            Assert.That(luminousIntensity.UnitSymbol, Is.EqualTo("cd"));
            Assert.That(LuminousIntensity.Symbol, Is.EqualTo("cd"));
        });
    }

    [Test]
    public void BaseFormula_IsCandela()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(1);

        Assert.That(luminousIntensity.BaseFormula, Is.EqualTo("cd"));
    }

    [Test]
    public void LuminousIntensity_IsLuminanceTimesArea()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        LuminousIntensity luminousIntensity = luminance * area;
        LuminousIntensity reversed = area * luminance;

        Assert.Multiple(() =>
        {
            Assert.That(luminousIntensity.Candelas, Is.EqualTo(10.0));
            Assert.That(reversed.Candelas, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void LuminousIntensity_IsLuminousEfficacyTimesRadiantIntensity()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(2);
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(5);

        LuminousIntensity luminousIntensity = luminousEfficacy * radiantIntensity;
        LuminousIntensity reversed = radiantIntensity * luminousEfficacy;

        Assert.Multiple(() =>
        {
            Assert.That(luminousIntensity.Candelas, Is.EqualTo(10.0));
            Assert.That(reversed.Candelas, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void LuminousIntensity_IsLuminousFluxOverSolidAngle()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var solidAngle = SolidAngle.FromSteradians(5);

        LuminousIntensity luminousIntensity = luminousFlux / solidAngle;

        Assert.That(luminousIntensity.Candelas, Is.EqualTo(2.0));
    }

    [Test]
    public void OfPointSource_IsIlluminanceTimesTheDistanceSquared()
    {
        var illuminance = Illuminance.FromLux(5);
        var distance = Length.FromMeters(2);

        LuminousIntensity luminousIntensity = LuminousIntensity.OfPointSource(illuminance, distance);

        Assert.That(luminousIntensity.Candelas, Is.EqualTo(20.0));
    }
}
