using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LuminanceTests
{
    [Test]
    public void SIUnit_IsTheCandelaPerSquareMeter()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(luminance.Value, Is.EqualTo(5.0));
            Assert.That(luminance.UnitSymbol, Is.EqualTo("cd/m²"));
            Assert.That(Luminance.Symbol, Is.EqualTo("cd/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsCandelaPerMeterSquared()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(1);

        Assert.That(luminance.BaseFormula, Is.EqualTo("m⁻²·cd"));
    }

    [Test]
    public void Luminance_IsLuminousEfficacyTimesRadiance()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(2);
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(5);

        Luminance luminance = luminousEfficacy * radiance;
        Luminance reversed = radiance * luminousEfficacy;

        Assert.Multiple(() =>
        {
            Assert.That(luminance.CandelasPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.CandelasPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Luminance_IsIlluminanceOverSolidAngle()
    {
        var illuminance = Illuminance.FromLux(10);
        var solidAngle = SolidAngle.FromSteradians(5);

        Luminance luminance = illuminance / solidAngle;

        Assert.That(luminance.CandelasPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Luminance_IsLuminousIntensityOverArea()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(10);
        var area = Area.FromSquareMeters(5);

        Luminance luminance = luminousIntensity / area;

        Assert.That(luminance.CandelasPerSquareMeter, Is.EqualTo(2.0));
    }

    [TestCase(typeof(Luminance), "AsIlluminance")]
    [TestCase(typeof(Illuminance), "AsLuminance")]
    public void Luminance_IsNotRelabellable(Type quantity, string methodName)
    {
        Assert.That(quantity.GetMethod(methodName, Type.EmptyTypes), Is.Null);
    }
}
