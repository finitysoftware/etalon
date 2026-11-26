using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AreaDensityTests
{
    [Test]
    public void SIUnit_IsTheKilogramPerSquareMeter()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(areaDensity.Value, Is.EqualTo(5.0));
            Assert.That(areaDensity.UnitSymbol, Is.EqualTo("kg/m²"));
            Assert.That(AreaDensity.Symbol, Is.EqualTo("kg/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterSquared()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(1);

        Assert.That(areaDensity.BaseFormula, Is.EqualTo("kg·m⁻²"));
    }

    [Test]
    public void GramPerSquareMeter_IsAThousandthOfAKilogramPerSquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(AreaDensity.FromGramsPerSquareMeter(1).KilogramsPerSquareMeter, Is.EqualTo(0.001));
            Assert.That(AreaDensity.FromKilogramsPerSquareMeter(1).GramsPerSquareMeter, Is.EqualTo(1000.0));
            Assert.That(AreaDensity.Parse("1 g/m²", CultureInfo.InvariantCulture).KilogramsPerSquareMeter, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void AreaDensity_IsDensityTimesLength()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var length = Length.FromMeters(5);

        AreaDensity areaDensity = density * length;
        AreaDensity reversed = length * density;

        Assert.Multiple(() =>
        {
            Assert.That(areaDensity.KilogramsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.KilogramsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AreaDensity_IsMassOverArea()
    {
        var mass = Mass.FromKilograms(10);
        var area = Area.FromSquareMeters(5);

        AreaDensity areaDensity = mass / area;

        Assert.That(areaDensity.KilogramsPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AreaDensity_IsPressureOverAcceleration()
    {
        var pressure = Pressure.FromPascals(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        AreaDensity areaDensity = pressure / acceleration;

        Assert.That(areaDensity.KilogramsPerSquareMeter, Is.EqualTo(2.0));
    }
}
