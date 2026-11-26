using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class AreaTests
{
    [Test]
    public void SIUnit_IsTheSquareMeter()
    {
        var area = Area.FromSquareMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(area.Value, Is.EqualTo(5.0));
            Assert.That(area.UnitSymbol, Is.EqualTo("m²"));
            Assert.That(Area.Symbol, Is.EqualTo("m²"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquared()
    {
        var area = Area.FromSquareMeters(1);

        Assert.That(area.BaseFormula, Is.EqualTo("m²"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(Area).GetMethod("FromKilosquareMeters");
        var unprefixed = typeof(Area).GetMethod("FromSquareMeters");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void SquareFoot_ConvertsToSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareFeet(1).SquareMeters, Is.EqualTo(0.09290304));
            Assert.That(Area.FromSquareMeters(1).SquareFeet, Is.EqualTo(10.763910416709722).Within(1e-11));
            Assert.That(Area.Parse("1 ft²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(0.09290304));
        });
    }

    [Test]
    public void SquareInch_ConvertsToSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareInches(1).SquareMeters, Is.EqualTo(0.00064516));
            Assert.That(Area.FromSquareMeters(1).SquareInches, Is.EqualTo(1550.0031000062).Within(1e-9));
            Assert.That(Area.Parse("1 in²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(0.00064516));
        });
    }

    [Test]
    public void SquareYard_ConvertsToSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareYards(1).SquareMeters, Is.EqualTo(0.83612736));
            Assert.That(Area.FromSquareMeters(1).SquareYards, Is.EqualTo(1.1959900463010802).Within(1e-12));
            Assert.That(Area.Parse("1 yd²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(0.83612736));
        });
    }

    [Test]
    public void SquareMile_ConvertsToSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareMiles(1).SquareMeters, Is.EqualTo(2589988.110336));
            Assert.That(Area.FromSquareMeters(1).SquareMiles, Is.EqualTo(3.8610215854244587e-7).Within(1e-19));
            Assert.That(Area.Parse("1 mi²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(2589988.110336));
        });
    }

    [Test]
    public void Acre_ConvertsToSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromAcres(1).SquareMeters, Is.EqualTo(4046.8564224));
            Assert.That(Area.FromSquareMeters(1).Acres, Is.EqualTo(0.0002471053814671653).Within(1e-16));
            Assert.That(Area.Parse("1 ac", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(4046.8564224));
        });
    }

    [Test]
    public void Hectare_IsTenThousandSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromHectares(1).SquareMeters, Is.EqualTo(1e4));
            Assert.That(Area.FromSquareMeters(1).Hectares, Is.EqualTo(1e-4));
            Assert.That(Area.Parse("1 ha", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(1e4));
        });
    }

    [Test]
    public void SquareKilometer_IsAMillionSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareKilometers(1).SquareMeters, Is.EqualTo(1e6));
            Assert.That(Area.FromSquareMeters(1).SquareKilometers, Is.EqualTo(1e-6));
            Assert.That(Area.Parse("1 km²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(1e6));
        });
    }

    [Test]
    public void SquareCentimeter_IsATenThousandthOfASquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareCentimeters(1).SquareMeters, Is.EqualTo(1e-4));
            Assert.That(Area.FromSquareMeters(1).SquareCentimeters, Is.EqualTo(1e4));
            Assert.That(Area.Parse("1 cm²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(1e-4));
        });
    }

    [Test]
    public void SquareMillimeter_IsAMillionthOfASquareMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromSquareMillimeters(1).SquareMeters, Is.EqualTo(1e-6));
            Assert.That(Area.FromSquareMeters(1).SquareMillimeters, Is.EqualTo(1e6));
            Assert.That(Area.Parse("1 mm²", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(1e-6));
        });
    }

    [Test]
    public void Area_IsLengthTimesLength()
    {
        var first = Length.FromMeters(2);
        var second = Length.FromMeters(5);

        Area area = first * second;

        Assert.That(area.SquareMeters, Is.EqualTo(10.0));
    }

    [Test]
    public void Area_IsChargeOverElectricDisplacement()
    {
        var charge = Charge.FromCoulombs(10);
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(5);

        Area area = charge / electricDisplacement;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsElectricCurrentOverCurrentDensity()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(5);

        Area area = electricCurrent / currentDensity;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsElectricFluxOverElectricField()
    {
        var electricFlux = ElectricFlux.FromVoltMeters(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Area area = electricFlux / electricField;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsEnergyOverForcePerLength()
    {
        var energy = Energy.FromJoules(10);
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(5);

        Area area = energy / forcePerLength;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsForceOverPressure()
    {
        var force = Force.FromNewtons(10);
        var pressure = Pressure.FromPascals(5);

        Area area = force / pressure;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsForceOverStress()
    {
        var force = Force.FromNewtons(10);
        var stress = Stress.FromPascals(5);

        Area area = force / stress;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsLinearMassDensityOverDensity()
    {
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        Area area = linearMassDensity / density;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsLuminousFluxOverIlluminance()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var illuminance = Illuminance.FromLux(5);

        Area area = luminousFlux / illuminance;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsLuminousIntensityOverLuminance()
    {
        var luminousIntensity = LuminousIntensity.FromCandelas(10);
        var luminance = Luminance.FromCandelasPerSquareMeter(5);

        Area area = luminousIntensity / luminance;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsMagneticDipoleMomentOverElectricCurrent()
    {
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Area area = magneticDipoleMoment / electricCurrent;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsMagneticFluxOverMagneticField()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var magneticField = MagneticField.FromTeslas(5);

        Area area = magneticFlux / magneticField;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsMassOverAreaDensity()
    {
        var mass = Mass.FromKilograms(10);
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(5);

        Area area = mass / areaDensity;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsPowerOverPowerPerArea()
    {
        var power = Power.FromWatts(10);
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(5);

        Area area = power / powerPerArea;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsRadiantIntensityOverRadiance()
    {
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(10);
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(5);

        Area area = radiantIntensity / radiance;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsThermalConductanceOverHeatTransferCoefficient()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(10);
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(5);

        Area area = thermalConductance / heatTransferCoefficient;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsVolumeFlowRateOverVelocity()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Area area = volumeFlowRate / velocity;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsVolumeOverLength()
    {
        var volume = Volume.FromCubicMeters(10);
        var length = Length.FromMeters(5);

        Area area = volume / length;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Area_IsLengthSquared()
    {
        var length = Length.FromMeters(5);

        Area area = length.Pow2();

        Assert.That(area.SquareMeters, Is.EqualTo(25.0));
    }

    [Test]
    public void Barn_IsItsDefiningNumberOfSquareMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Area.FromBarns(1).SquareMeters, Is.EqualTo(1e-28));
            Assert.That(Area.FromSquareMeters(1e-28).Barns, Is.EqualTo(1.0));
            Assert.That(Area.Parse("1 b", CultureInfo.InvariantCulture).SquareMeters, Is.EqualTo(1e-28));
        });
    }

    [Test]
    public void Area_IsEnergyOverRadiantExposure()
    {
        var energy = Energy.FromJoules(10);
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(5);

        Area area = energy / radiantExposure;

        Assert.That(area.SquareMeters, Is.EqualTo(2.0));
    }
}
