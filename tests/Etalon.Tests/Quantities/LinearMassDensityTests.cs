using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LinearMassDensityTests
{
    [Test]
    public void SIUnit_IsTheKilogramPerMeter()
    {
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(linearMassDensity.Value, Is.EqualTo(5.0));
            Assert.That(linearMassDensity.UnitSymbol, Is.EqualTo("kg/m"));
            Assert.That(LinearMassDensity.Symbol, Is.EqualTo("kg/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeter()
    {
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(1);

        Assert.That(linearMassDensity.BaseFormula, Is.EqualTo("kg·m⁻¹"));
    }

    [Test]
    public void GramPerMeter_IsAThousandthOfAKilogramPerMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(LinearMassDensity.FromGramsPerMeter(1).KilogramsPerMeter, Is.EqualTo(0.001));
            Assert.That(LinearMassDensity.FromKilogramsPerMeter(1).GramsPerMeter, Is.EqualTo(1000.0));
            Assert.That(LinearMassDensity.Parse("1 g/m", CultureInfo.InvariantCulture).KilogramsPerMeter, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void LinearMassDensity_IsDensityTimesArea()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var area = Area.FromSquareMeters(5);

        LinearMassDensity linearMassDensity = density * area;
        LinearMassDensity reversed = area * density;

        Assert.Multiple(() =>
        {
            Assert.That(linearMassDensity.KilogramsPerMeter, Is.EqualTo(10.0));
            Assert.That(reversed.KilogramsPerMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void LinearMassDensity_IsMassOverLength()
    {
        var mass = Mass.FromKilograms(10);
        var length = Length.FromMeters(5);

        LinearMassDensity linearMassDensity = mass / length;

        Assert.That(linearMassDensity.KilogramsPerMeter, Is.EqualTo(2.0));
    }
}
