using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DensityTests
{
    [Test]
    public void SIUnit_IsTheKilogramPerCubicMeter()
    {
        var density = Density.FromKilogramsPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(density.Value, Is.EqualTo(5.0));
            Assert.That(density.UnitSymbol, Is.EqualTo("kg/m³"));
            Assert.That(Density.Symbol, Is.EqualTo("kg/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterCubed()
    {
        var density = Density.FromKilogramsPerCubicMeter(1);

        Assert.That(density.BaseFormula, Is.EqualTo("kg·m⁻³"));
    }

    [Test]
    public void GramPerCubicMeter_IsAThousandthOfAKilogramPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Density.FromGramsPerCubicMeter(1).KilogramsPerCubicMeter, Is.EqualTo(0.001));
            Assert.That(Density.FromKilogramsPerCubicMeter(1).GramsPerCubicMeter, Is.EqualTo(1000.0));
            Assert.That(Density.Parse("1 g/m³", CultureInfo.InvariantCulture).KilogramsPerCubicMeter, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void KilogramPerCubicMeter_TakesNoFurtherPrefix()
    {
        var prefixed = typeof(Density).GetMethod("FromKilokilogramsPerCubicMeter");
        var unprefixed = typeof(Density).GetMethod("FromKilogramsPerCubicMeter");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void GramPerCubicCentimeter_IsAThousandKilogramsPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Density.FromGramsPerCubicCentimeter(1).KilogramsPerCubicMeter, Is.EqualTo(1000.0));
            Assert.That(Density.FromKilogramsPerCubicMeter(1).GramsPerCubicCentimeter, Is.EqualTo(0.001));
            Assert.That(Density.Parse("1 g/cm³", CultureInfo.InvariantCulture).KilogramsPerCubicMeter, Is.EqualTo(1000.0));
        });
    }

    [Test]
    public void PoundPerCubicFoot_ConvertsToKilogramsPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Density.FromPoundsPerCubicFoot(1).KilogramsPerCubicMeter, Is.EqualTo(16.018463373960138));
            Assert.That(Density.FromKilogramsPerCubicMeter(1).PoundsPerCubicFoot, Is.EqualTo(0.06242796057614461).Within(1e-14));
            Assert.That(Density.Parse("1 lb/ft³", CultureInfo.InvariantCulture).KilogramsPerCubicMeter, Is.EqualTo(16.018463373960138));
        });
    }

    [Test]
    public void Density_IsAreaDensityOverLength()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(10);
        var length = Length.FromMeters(5);

        Density density = areaDensity / length;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsDynamicViscosityOverKinematicViscosity()
    {
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(10);
        var kinematicViscosity = KinematicViscosity.FromSquareMetersPerSecond(5);

        Density density = dynamicViscosity / kinematicViscosity;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsLinearMassDensityOverArea()
    {
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(10);
        var area = Area.FromSquareMeters(5);

        Density density = linearMassDensity / area;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsMassFlowRateOverVolumeFlowRate()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(10);
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        Density density = massFlowRate / volumeFlowRate;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsMassOverVolume()
    {
        var mass = Mass.FromKilograms(10);
        var volume = Volume.FromCubicMeters(5);

        Density density = mass / volume;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsMolarMassOverMolarVolume()
    {
        var molarMass = MolarMass.FromKilogramsPerMole(10);
        var molarVolume = MolarVolume.FromCubicMetersPerMole(5);

        Density density = molarMass / molarVolume;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsPressureOverSpecificEnergy()
    {
        var pressure = Pressure.FromPascals(10);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Density density = pressure / specificEnergy;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsOneOverSpecificVolume()
    {
        var specificVolume = SpecificVolume.FromCubicMetersPerKilogram(4);

        Density density = 1 / specificVolume;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(0.25));
    }

    [Test]
    public void Density_IsSpecificWeightOverAcceleration()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Density density = specificWeight / acceleration;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Density_IsVolumetricHeatCapacityOverSpecificHeatCapacity()
    {
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(10);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        Density density = volumetricHeatCapacity / specificHeatCapacity;

        Assert.That(density.KilogramsPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void GramPerLiter_IsAKilogramPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Density.FromGramsPerLiter(3).KilogramsPerCubicMeter, Is.EqualTo(3.0));
            Assert.That(Density.FromKilogramsPerCubicMeter(3).GramsPerLiter, Is.EqualTo(3.0));
            Assert.That(Density.Parse("3 g/L", CultureInfo.InvariantCulture).KilogramsPerCubicMeter, Is.EqualTo(3.0));
        });
    }

    [Test]
    public void MilligramPerLiter_IsAThousandthOfAKilogramPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Density.FromMilligramsPerLiter(3).KilogramsPerCubicMeter, Is.EqualTo(0.003));
            Assert.That(Density.FromKilogramsPerCubicMeter(1).MilligramsPerLiter, Is.EqualTo(1000.0));
            Assert.That(Density.Parse("3 mg/L", CultureInfo.InvariantCulture).KilogramsPerCubicMeter, Is.EqualTo(0.003));
        });
    }
}
