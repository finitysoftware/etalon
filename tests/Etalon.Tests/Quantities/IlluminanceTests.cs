using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class IlluminanceTests
{
    [Test]
    public void SIUnit_IsTheLux()
    {
        var illuminance = Illuminance.FromLux(5);

        Assert.Multiple(() =>
        {
            Assert.That(illuminance.Value, Is.EqualTo(5.0));
            Assert.That(illuminance.UnitSymbol, Is.EqualTo("lx"));
            Assert.That(Illuminance.Symbol, Is.EqualTo("lx"));
        });
    }

    [Test]
    public void BaseFormula_IsCandelaPerMeterSquared()
    {
        var illuminance = Illuminance.FromLux(1);

        Assert.That(illuminance.BaseFormula, Is.EqualTo("m⁻²·cd"));
    }

    [Test]
    public void Illuminance_IsLuminanceTimesSolidAngle()
    {
        var luminance = Luminance.FromCandelasPerSquareMeter(2);
        var solidAngle = SolidAngle.FromSteradians(5);

        Illuminance illuminance = luminance * solidAngle;
        Illuminance reversed = solidAngle * luminance;

        Assert.Multiple(() =>
        {
            Assert.That(illuminance.Lux, Is.EqualTo(10.0));
            Assert.That(reversed.Lux, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Illuminance_IsLuminousEfficacyTimesPowerPerArea()
    {
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(2);
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(5);

        Illuminance illuminance = luminousEfficacy * powerPerArea;
        Illuminance reversed = powerPerArea * luminousEfficacy;

        Assert.Multiple(() =>
        {
            Assert.That(illuminance.Lux, Is.EqualTo(10.0));
            Assert.That(reversed.Lux, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Illuminance_IsLuminousFluxOverArea()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var area = Area.FromSquareMeters(5);

        Illuminance illuminance = luminousFlux / area;

        Assert.That(illuminance.Lux, Is.EqualTo(2.0));
    }

    [Test]
    public void FromPointSource_IsLuminousIntensityOverTheDistanceSquared()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(10);
        var distance = Length.FromMeters(2);

        Illuminance illuminance = Illuminance.FromPointSource(luminousIntensity, distance);

        Assert.That(illuminance.Lux, Is.EqualTo(2.5));
    }

    [Test]
    public void FootCandle_IsALumenOnASquareFoot()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Illuminance.FromFootCandles(5).Lux, Is.EqualTo(53.819552083548615));
            Assert.That(Illuminance.FromLux(1).FootCandles, Is.EqualTo(0.09290304).Within(1e-16));
            Assert.That(Illuminance.Parse("5 fc", CultureInfo.InvariantCulture).Lux, Is.EqualTo(53.819552083548615));
        });
    }
}
