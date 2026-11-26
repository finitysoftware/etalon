using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class RadiantIntensityTests
{
    [Test]
    public void SIUnit_IsTheWattPerSteradian()
    {
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(5);

        Assert.Multiple(() =>
        {
            Assert.That(radiantIntensity.Value, Is.EqualTo(5.0));
            Assert.That(radiantIntensity.UnitSymbol, Is.EqualTo("W/sr"));
            Assert.That(RadiantIntensity.Symbol, Is.EqualTo("W/sr"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubed()
    {
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(1);

        Assert.That(radiantIntensity.BaseFormula, Is.EqualTo("kg·m²·s⁻³"));
    }

    [Test]
    public void RadiantIntensity_IsRadianceTimesArea()
    {
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(2);
        var area = Area.FromSquareMeters(5);

        RadiantIntensity radiantIntensity = radiance * area;
        RadiantIntensity reversed = area * radiance;

        Assert.Multiple(() =>
        {
            Assert.That(radiantIntensity.WattsPerSteradian, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerSteradian, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void RadiantIntensity_IsLuminousIntensityOverLuminousEfficacy()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(10);
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(5);

        RadiantIntensity radiantIntensity = luminousIntensity / luminousEfficacy;

        Assert.That(radiantIntensity.WattsPerSteradian, Is.EqualTo(2.0));
    }

    [Test]
    public void RadiantIntensity_IsPowerOverSolidAngle()
    {
        var power = Power.FromWatts(10);
        var solidAngle = SolidAngle.FromSteradians(5);

        RadiantIntensity radiantIntensity = power / solidAngle;

        Assert.That(radiantIntensity.WattsPerSteradian, Is.EqualTo(2.0));
    }

    [TestCase(typeof(RadiantIntensity), "AsPower")]
    [TestCase(typeof(Power), "AsRadiantIntensity")]
    public void RadiantIntensity_IsNotRelabellable(Type quantity, string methodName)
    {
        Assert.That(quantity.GetMethod(methodName, Type.EmptyTypes), Is.Null);
    }
}
