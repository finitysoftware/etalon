using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class RadianceTests
{
    [Test]
    public void SIUnit_IsTheWattPerSquareMeterSteradian()
    {
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(5);

        Assert.Multiple(() =>
        {
            Assert.That(radiance.Value, Is.EqualTo(5.0));
            Assert.That(radiance.UnitSymbol, Is.EqualTo("W/(m²·sr)"));
            Assert.That(Radiance.Symbol, Is.EqualTo("W/(m²·sr)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondCubed()
    {
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(1);

        Assert.That(radiance.BaseFormula, Is.EqualTo("kg·s⁻³"));
    }

    [Test]
    public void Radiance_IsLuminanceOverLuminousEfficacy()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(10);
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(5);

        Radiance radiance = luminance / luminousEfficacy;

        Assert.That(radiance.WattsPerSquareMeterSteradian, Is.EqualTo(2.0));
    }

    [Test]
    public void Radiance_IsPowerPerAreaOverSolidAngle()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var solidAngle = SolidAngle.FromSteradians(5);

        Radiance radiance = powerPerArea / solidAngle;

        Assert.That(radiance.WattsPerSquareMeterSteradian, Is.EqualTo(2.0));
    }

    [Test]
    public void Radiance_IsRadiantIntensityOverArea()
    {
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(10);
        var area = Area.FromSquareMeters(5);

        Radiance radiance = radiantIntensity / area;

        Assert.That(radiance.WattsPerSquareMeterSteradian, Is.EqualTo(2.0));
    }

    [TestCase(typeof(Radiance), "AsPowerPerArea")]
    [TestCase(typeof(PowerPerArea), "AsRadiance")]
    public void Radiance_IsNotRelabellable(Type quantity, string methodName)
    {
        Assert.That(quantity.GetMethod(methodName, Type.EmptyTypes), Is.Null);
    }
}
