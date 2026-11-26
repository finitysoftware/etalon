using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VolumetricHeatCapacityTests
{
    [Test]
    public void SIUnit_IsTheJoulePerCubicMeterKelvin()
    {
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(volumetricHeatCapacity.Value, Is.EqualTo(5.0));
            Assert.That(volumetricHeatCapacity.UnitSymbol, Is.EqualTo("J/(m³·K)"));
            Assert.That(VolumetricHeatCapacity.Symbol, Is.EqualTo("J/(m³·K)"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquaredPerKelvin()
    {
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(1);

        Assert.That(volumetricHeatCapacity.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²·K⁻¹"));
    }

    [Test]
    public void VolumetricHeatCapacity_IsDensityTimesSpecificHeatCapacity()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        VolumetricHeatCapacity volumetricHeatCapacity = density * specificHeatCapacity;
        VolumetricHeatCapacity reversed = specificHeatCapacity * density;

        Assert.Multiple(() =>
        {
            Assert.That(volumetricHeatCapacity.JoulesPerCubicMeterKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerCubicMeterKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void VolumetricHeatCapacity_IsHeatCapacityOverVolume()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var volume = Volume.FromCubicMeters(5);

        VolumetricHeatCapacity volumetricHeatCapacity = heatCapacity / volume;

        Assert.That(volumetricHeatCapacity.JoulesPerCubicMeterKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void VolumetricHeatCapacity_IsThermalConductivityOverThermalDiffusivity()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(10);
        var thermalDiffusivity = ThermalDiffusivity.FromSquareMetersPerSecond(5);

        VolumetricHeatCapacity volumetricHeatCapacity = thermalConductivity / thermalDiffusivity;

        Assert.That(volumetricHeatCapacity.JoulesPerCubicMeterKelvin, Is.EqualTo(2.0));
    }
}
