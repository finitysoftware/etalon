using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class RadiantExposureTests
{
    [Test]
    public void SIUnit_IsTheJoulePerSquareMeter()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(radiantExposure.Value, Is.EqualTo(5.0));
            Assert.That(radiantExposure.UnitSymbol, Is.EqualTo("J/m²"));
            Assert.That(RadiantExposure.Symbol, Is.EqualTo("J/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondSquared()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(1);

        Assert.That(radiantExposure.BaseFormula, Is.EqualTo("kg·s⁻²"));
    }

    [Test]
    public void RadiantExposure_IsPowerPerAreaTimesTime()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(2);
        var time = Time.FromSeconds(5);

        RadiantExposure radiantExposure = powerPerArea * time;
        RadiantExposure reversed = time * powerPerArea;

        Assert.Multiple(() =>
        {
            Assert.That(radiantExposure.JoulesPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void RadiantExposure_IsRelabelledFromAnEnergyOverAnArea_WhichIsASurfaceEnergy()
    {
        var energy = Energy.FromJoules(10);
        var area = Area.FromSquareMeters(5);

        ForcePerLength surfaceEnergy = energy / area;
        RadiantExposure radiantExposure = surfaceEnergy.AsRadiantExposure();

        Assert.That(radiantExposure.JoulesPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AsForcePerLength_KeepsTheValue()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(5);

        ForcePerLength forcePerLength = radiantExposure.AsForcePerLength();

        Assert.That(forcePerLength.NewtonsPerMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void KilowattHoursPerSquareMeter_ConvertToJoulesPerSquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(RadiantExposure.FromKilowattHoursPerSquareMeter(2).JoulesPerSquareMeter, Is.EqualTo(7.2e6));
            Assert.That(RadiantExposure.FromJoulesPerSquareMeter(1).KilowattHoursPerSquareMeter, Is.EqualTo(1.0 / (7.2e6 / 2)).Within(1e-12));
            Assert.That(RadiantExposure.Parse("2 kW·h/m²", CultureInfo.InvariantCulture).JoulesPerSquareMeter, Is.EqualTo(7.2e6));
        });
    }
}
