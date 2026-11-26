using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SolidAngleTests
{
    [Test]
    public void SIUnit_IsTheSteradian()
    {
        var solidAngle = SolidAngle.FromSteradians(5);

        Assert.Multiple(() =>
        {
            Assert.That(solidAngle.Value, Is.EqualTo(5.0));
            Assert.That(solidAngle.UnitSymbol, Is.EqualTo("sr"));
            Assert.That(SolidAngle.Symbol, Is.EqualTo("sr"));
        });
    }

    [Test]
    public void BaseFormula_IsOne()
    {
        var solidAngle = SolidAngle.FromSteradians(1);

        Assert.That(solidAngle.BaseFormula, Is.EqualTo("1"));
    }

    [Test]
    public void SolidAngle_IsIlluminanceOverLuminance()
    {
        var illuminance = Illuminance.FromLux(10);
        var luminance = Luminance.FromCandelasPerSquareMeter(5);

        SolidAngle solidAngle = illuminance / luminance;

        Assert.That(solidAngle.Steradians, Is.EqualTo(2.0));
    }

    [Test]
    public void SolidAngle_IsLuminousFluxOverLuminousIntensity()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var luminousIntensity = LuminousIntensity.FromCandelas(5);

        SolidAngle solidAngle = luminousFlux / luminousIntensity;

        Assert.That(solidAngle.Steradians, Is.EqualTo(2.0));
    }

    [Test]
    public void SolidAngle_IsPowerOverRadiantIntensity()
    {
        var power = Power.FromWatts(10);
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(5);

        SolidAngle solidAngle = power / radiantIntensity;

        Assert.That(solidAngle.Steradians, Is.EqualTo(2.0));
    }

    [Test]
    public void SolidAngle_IsPowerPerAreaOverRadiance()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(5);

        SolidAngle solidAngle = powerPerArea / radiance;

        Assert.That(solidAngle.Steradians, Is.EqualTo(2.0));
    }

    [Test]
    public void FromArea_IsTheAreaOverTheRadiusSquared()
    {
        var area = Area.FromSquareMeters(50);
        var radius = Length.FromMeters(5);

        SolidAngle solidAngle = SolidAngle.FromArea(area, radius);

        Assert.That(solidAngle.Steradians, Is.EqualTo(2.0));
    }

    [TestCase(typeof(SolidAngle), "AsRatio", typeof(Pressure), "AsStress")]
    [TestCase(typeof(Ratio), "AsSolidAngle", typeof(Stress), "AsPressure")]
    public void SolidAngle_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
