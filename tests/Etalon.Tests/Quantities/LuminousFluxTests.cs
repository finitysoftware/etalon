using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LuminousFluxTests
{
    [Test]
    public void SIUnit_IsTheLumen()
    {
        var luminousFlux = LuminousFlux.FromLumens(5);

        Assert.Multiple(() =>
        {
            Assert.That(luminousFlux.Value, Is.EqualTo(5.0));
            Assert.That(luminousFlux.UnitSymbol, Is.EqualTo("lm"));
            Assert.That(LuminousFlux.Symbol, Is.EqualTo("lm"));
        });
    }

    [Test]
    public void BaseFormula_IsCandela()
    {
        var luminousFlux = LuminousFlux.FromLumens(1);

        Assert.That(luminousFlux.BaseFormula, Is.EqualTo("cd"));
    }

    [Test]
    public void LuminousFlux_IsIlluminanceTimesArea()
    {
        var illuminance = Illuminance.FromLux(2);
        var area = Area.FromSquareMeters(5);

        LuminousFlux luminousFlux = illuminance * area;
        LuminousFlux reversed = area * illuminance;

        Assert.Multiple(() =>
        {
            Assert.That(luminousFlux.Lumens, Is.EqualTo(10.0));
            Assert.That(reversed.Lumens, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void LuminousFlux_IsLuminousEfficacyTimesPower()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(2);
        var power = Power.FromWatts(5);

        LuminousFlux luminousFlux = luminousEfficacy * power;
        LuminousFlux reversed = power * luminousEfficacy;

        Assert.Multiple(() =>
        {
            Assert.That(luminousFlux.Lumens, Is.EqualTo(10.0));
            Assert.That(reversed.Lumens, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void LuminousFlux_IsLuminousIntensityTimesSolidAngle()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(2);
        var solidAngle = SolidAngle.FromSteradians(5);

        LuminousFlux luminousFlux = luminousIntensity * solidAngle;
        LuminousFlux reversed = solidAngle * luminousIntensity;

        Assert.Multiple(() =>
        {
            Assert.That(luminousFlux.Lumens, Is.EqualTo(10.0));
            Assert.That(reversed.Lumens, Is.EqualTo(10.0));
        });
    }

    [TestCase(typeof(LuminousFlux), "AsLuminousIntensity", typeof(Entropy), "AsHeatCapacity")]
    [TestCase(typeof(LuminousIntensity), "AsLuminousFlux", typeof(HeatCapacity), "AsEntropy")]
    public void LuminousFlux_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
