using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SpecificHeatCapacityTests
{
    [Test]
    public void SIUnit_IsTheJoulePerKilogramKelvin()
    {
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(specificHeatCapacity.Value, Is.EqualTo(5.0));
            Assert.That(specificHeatCapacity.UnitSymbol, Is.EqualTo("J/(kg·K)"));
            Assert.That(SpecificHeatCapacity.Symbol, Is.EqualTo("J/(kg·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondSquaredPerKelvin()
    {
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(1);

        Assert.That(specificHeatCapacity.BaseFormula, Is.EqualTo("m²·s⁻²·K⁻¹"));
    }

    [Test]
    public void SpecificHeatCapacity_IsHeatCapacityOverMass()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var mass = Mass.FromKilograms(5);

        SpecificHeatCapacity specificHeatCapacity = heatCapacity / mass;

        Assert.That(specificHeatCapacity.JoulesPerKilogramKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificHeatCapacity_IsMolarHeatCapacityOverMolarMass()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(10);
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        SpecificHeatCapacity specificHeatCapacity = molarHeatCapacity / molarMass;

        Assert.That(specificHeatCapacity.JoulesPerKilogramKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificHeatCapacity_IsSpecificEnergyOverTemperatureDifference()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        SpecificHeatCapacity specificHeatCapacity = specificEnergy / temperatureDifference;

        Assert.That(specificHeatCapacity.JoulesPerKilogramKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificHeatCapacity_IsVolumetricHeatCapacityOverDensity()
    {
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        SpecificHeatCapacity specificHeatCapacity = volumetricHeatCapacity / density;

        Assert.That(specificHeatCapacity.JoulesPerKilogramKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void BritishThermalUnitPerPoundDegreeFahrenheit_IsTheSpecificHeatOfTheInternationalTable()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SpecificHeatCapacity.FromBritishThermalUnitsPerPoundDegreeFahrenheit(1).JoulesPerKilogramKelvin, Is.EqualTo(4186.8));
            Assert.That(SpecificHeatCapacity.FromJoulesPerKilogramKelvin(8373.6).BritishThermalUnitsPerPoundDegreeFahrenheit, Is.EqualTo(2.0));
            Assert.That(SpecificHeatCapacity.Parse("1 BTU/(lb·°F)", CultureInfo.InvariantCulture).JoulesPerKilogramKelvin, Is.EqualTo(4186.8));
        });
    }
}
