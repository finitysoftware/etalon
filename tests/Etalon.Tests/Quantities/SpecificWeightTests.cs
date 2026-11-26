using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SpecificWeightTests
{
    [Test]
    public void SIUnit_IsTheNewtonPerCubicMeter()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(specificWeight.Value, Is.EqualTo(5.0));
            Assert.That(specificWeight.UnitSymbol, Is.EqualTo("N/m³"));
            Assert.That(SpecificWeight.Symbol, Is.EqualTo("N/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterSquaredPerSecondSquared()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(1);

        Assert.That(specificWeight.BaseFormula, Is.EqualTo("kg·m⁻²·s⁻²"));
    }

    [Test]
    public void SpecificWeight_IsDensityTimesAcceleration()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        SpecificWeight specificWeight = density * acceleration;
        SpecificWeight reversed = acceleration * density;

        Assert.Multiple(() =>
        {
            Assert.That(specificWeight.NewtonsPerCubicMeter, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonsPerCubicMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void SpecificWeight_IsForceOverVolume()
    {
        var force = Force.FromNewtons(10);
        var volume = Volume.FromCubicMeters(5);

        SpecificWeight specificWeight = force / volume;

        Assert.That(specificWeight.NewtonsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificWeight_IsPressureOverLength()
    {
        var pressure = Pressure.FromPascals(10);
        var length = Length.FromMeters(5);

        SpecificWeight specificWeight = pressure / length;

        Assert.That(specificWeight.NewtonsPerCubicMeter, Is.EqualTo(2.0));
    }
}
