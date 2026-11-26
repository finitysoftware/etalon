using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>
/// A lumen is a candela times a steradian, and a watt a watt per steradian times a steradian. The steradian has no
/// units, so each pair shares its units and is still two quantities.
/// </summary>
[TestFixture]
public class LightAndSolidAngleTests
{
    [Test]
    public void LumenAndCandela_EtalonJoinsThemThroughTheSolidAngle_UnitsNetHasBothAndNothingBetween()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(LuminousIntensity), typeof(SolidAngle)), Is.EqualTo(typeof(LuminousFlux)));
            Assert.That(Operators.Quotient(typeof(LuminousFlux), typeof(SolidAngle)), Is.EqualTo(typeof(LuminousIntensity)));

            Assert.That(Operators.Product(typeof(Un.LuminousIntensity), typeof(Un.SolidAngle)), Is.Null);
            Assert.That(Operators.Quotient(typeof(Un.LuminousFlux), typeof(Un.SolidAngle)), Is.Null);
            Assert.That(Operators.Quotient(typeof(Un.LuminousFlux), typeof(Un.LuminousIntensity)), Is.Null);
        });
    }

    [Test]
    public void LumenAndCandela_AreNotAddedOrRelabelledInEither()
    {
        var addAtRuntime = () => new PhysicalQuantity(10, PhysicalQuantityType.LuminousFlux) + new PhysicalQuantity(1, PhysicalQuantityType.LuminousIntensity);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(LuminousFlux), typeof(LuminousIntensity)), Is.Null);
            Assert.That(typeof(LuminousFlux).GetMethod("AsLuminousIntensity", Type.EmptyTypes), Is.Null);
            Assert.That(addAtRuntime, Throws.InvalidOperationException.With.Message.Contains("different kinds of quantity"));
            Assert.That(Operators.Sum(typeof(Un.LuminousFlux), typeof(Un.LuminousIntensity)), Is.Null);
        });
    }

    [Test]
    public void WattAndWattPerSteradian_EtalonKeepsThemApart_UnitsNetHasNoRadiantIntensity()
    {
        var addAtRuntime = () => new PhysicalQuantity(10, PhysicalQuantityType.Power) + new PhysicalQuantity(1, PhysicalQuantityType.RadiantIntensity);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Power), typeof(RadiantIntensity)), Is.Null);
            Assert.That(typeof(RadiantIntensity).GetMethod("AsPower", Type.EmptyTypes), Is.Null);
            Assert.That(Operators.Product(typeof(RadiantIntensity), typeof(SolidAngle)), Is.EqualTo(typeof(Power)));
            Assert.That(addAtRuntime, Throws.InvalidOperationException.With.Message.Contains("different kinds of quantity"));

            Assert.That(Un.Quantity.Infos.Select(info => info.Name), Has.None.Contains("RadiantIntensity").And.None.Contains("Radiance"));
        });
    }

    [Test]
    public void LuminousIntensityOverArea_IsALuminanceInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Quotient(typeof(LuminousIntensity), typeof(Area)), Is.EqualTo(typeof(Luminance)));
            Assert.That(Operators.Quotient(typeof(Un.LuminousIntensity), typeof(Un.Area)), Is.EqualTo(typeof(Un.Luminance)));
        });
    }

    [Test]
    public void IlluminanceTimesArea_IsALuminousFluxInEtalon_AndNoOperatorInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Illuminance), typeof(Area)), Is.EqualTo(typeof(LuminousFlux)));
            Assert.That(Operators.Product(typeof(Un.Illuminance), typeof(Un.Area)), Is.Null);
        });
    }
}
