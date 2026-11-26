using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class CurrentDensityTests
{
    [Test]
    public void SIUnit_IsTheAmperePerSquareMeter()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(currentDensity.Value, Is.EqualTo(5.0));
            Assert.That(currentDensity.UnitSymbol, Is.EqualTo("A/m²"));
            Assert.That(CurrentDensity.Symbol, Is.EqualTo("A/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsAmperePerMeterSquared()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(1);

        Assert.That(currentDensity.BaseFormula, Is.EqualTo("m⁻²·A"));
    }

    [Test]
    public void CurrentDensity_IsChargeDensityTimesVelocity()
    {
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        CurrentDensity currentDensity = chargeDensity * velocity;
        CurrentDensity reversed = velocity * chargeDensity;

        Assert.Multiple(() =>
        {
            Assert.That(currentDensity.AmperesPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.AmperesPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void CurrentDensity_IsConductivityTimesElectricField()
    {
        var conductivity = Conductivity.FromSiemensPerMeter(2);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        CurrentDensity currentDensity = conductivity * electricField;
        CurrentDensity reversed = electricField * conductivity;

        Assert.Multiple(() =>
        {
            Assert.That(currentDensity.AmperesPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.AmperesPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void CurrentDensity_IsElectricCurrentOverArea()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var area = Area.FromSquareMeters(5);

        CurrentDensity currentDensity = electricCurrent / area;

        Assert.That(currentDensity.AmperesPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void CurrentDensity_IsElectricFieldOverResistivity()
    {
        var electricField = ElectricField.FromVoltsPerMeter(10);
        var resistivity = Resistivity.FromOhmMeters(5);

        CurrentDensity currentDensity = electricField / resistivity;

        Assert.That(currentDensity.AmperesPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AmperePerSquareMillimeter_IsAMillionAmperesPerSquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(CurrentDensity.FromAmperesPerSquareMillimeter(3).AmperesPerSquareMeter, Is.EqualTo(3e6));
            Assert.That(CurrentDensity.FromAmperesPerSquareMeter(1e6).AmperesPerSquareMillimeter, Is.EqualTo(1.0));
            Assert.That(CurrentDensity.Parse("3 A/mm²", CultureInfo.InvariantCulture).AmperesPerSquareMeter, Is.EqualTo(3e6));
        });
    }
}
