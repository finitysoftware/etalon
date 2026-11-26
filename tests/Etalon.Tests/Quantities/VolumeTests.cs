using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VolumeTests
{
    [Test]
    public void SIUnit_IsTheCubicMeter()
    {
        var volume = Volume.FromCubicMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(volume.Value, Is.EqualTo(5.0));
            Assert.That(volume.UnitSymbol, Is.EqualTo("m³"));
            Assert.That(Volume.Symbol, Is.EqualTo("m³"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterCubed()
    {
        var volume = Volume.FromCubicMeters(1);

        Assert.That(volume.BaseFormula, Is.EqualTo("m³"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(Volume).GetMethod("FromKilocubicMeters");
        var unprefixed = typeof(Volume).GetMethod("FromCubicMeters");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void Liter_IsAThousandthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromLiters(1).CubicMeters, Is.EqualTo(0.001));
            Assert.That(Volume.FromCubicMeters(1).Liters, Is.EqualTo(1000.0));
            Assert.That(Volume.Parse("1 L", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void Liter_IsExactlyAThousandthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromLiters(9).CubicMeters, Is.EqualTo(0.009));
            Assert.That(Volume.FromCubicMeters(0.009).Liters, Is.EqualTo(9.0));
        });
    }

    [Test]
    public void Milliliter_IsAMillionthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromMilliliters(1).CubicMeters, Is.EqualTo(1e-6));
            Assert.That(Volume.FromCubicMeters(1).Milliliters, Is.EqualTo(1e6));
            Assert.That(Volume.Parse("1 mL", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1e-6));
        });
    }

    [Test]
    public void USGallon_ConvertsToCubicMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromUSGallons(1).CubicMeters, Is.EqualTo(0.003785411784));
            Assert.That(Volume.FromCubicMeters(1).USGallons, Is.EqualTo(264.1720523581484).Within(1e-10));
            Assert.That(Volume.Parse("1 gal", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(0.003785411784));
        });
    }

    [Test]
    public void ImperialGallon_ConvertsToCubicMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromImperialGallons(1).CubicMeters, Is.EqualTo(0.00454609));
            Assert.That(Volume.FromCubicMeters(1).ImperialGallons, Is.EqualTo(219.96924829908778).Within(1e-10));
            Assert.That(Volume.Parse("1 imp gal", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(0.00454609));
        });
    }

    [Test]
    public void CubicFoot_ConvertsToCubicMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromCubicFeet(1).CubicMeters, Is.EqualTo(0.028316846592));
            Assert.That(Volume.FromCubicMeters(1).CubicFeet, Is.EqualTo(35.31466672148859).Within(1e-11));
            Assert.That(Volume.Parse("1 ft³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(0.028316846592));
        });
    }

    [Test]
    public void CubicInch_ConvertsToCubicMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromCubicInches(1).CubicMeters, Is.EqualTo(1.6387064e-5));
            Assert.That(Volume.FromCubicMeters(1).CubicInches, Is.EqualTo(61023.74409473228).Within(1e-8));
            Assert.That(Volume.Parse("1 in³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1.6387064e-5));
        });
    }

    [Test]
    public void CubicCentimeter_IsAMillionthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromCubicCentimeters(1).CubicMeters, Is.EqualTo(1e-6));
            Assert.That(Volume.FromCubicMeters(1).CubicCentimeters, Is.EqualTo(1e6));
            Assert.That(Volume.Parse("1 cm³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1e-6));
        });
    }

    [Test]
    public void CubicMillimeter_IsABillionthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromCubicMillimeters(1).CubicMeters, Is.EqualTo(1e-9));
            Assert.That(Volume.FromCubicMeters(1).CubicMillimeters, Is.EqualTo(1e9).Within(1e-3));
            Assert.That(Volume.Parse("1 mm³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1e-9));
        });
    }

    [Test]
    public void Volume_IsLengthTimesArea()
    {
        var length = Length.FromMeters(2);
        var area = Area.FromSquareMeters(5);

        Volume volume = length * area;
        Volume reversed = area * length;

        Assert.Multiple(() =>
        {
            Assert.That(volume.CubicMeters, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Volume_IsMolarVolumeTimesAmountOfSubstance()
    {
        var molarVolume = MolarVolume.FromCubicMetersPerMole(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Volume volume = molarVolume * amountOfSubstance;
        Volume reversed = amountOfSubstance * molarVolume;

        Assert.Multiple(() =>
        {
            Assert.That(volume.CubicMeters, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Volume_IsVolumeFlowRateTimesTime()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(2);
        var time = Time.FromSeconds(5);

        Volume volume = volumeFlowRate * time;
        Volume reversed = time * volumeFlowRate;

        Assert.Multiple(() =>
        {
            Assert.That(volume.CubicMeters, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Volume_IsAmountOfSubstanceOverMolarConcentration()
    {
        var amountOfSubstance = AmountOfSubstance.FromMoles(10);
        var molarConcentration = MolarConcentration.FromMolesPerCubicMeter(5);

        Volume volume = amountOfSubstance / molarConcentration;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsChargeOverChargeDensity()
    {
        var charge = Charge.FromCoulombs(10);
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(5);

        Volume volume = charge / chargeDensity;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsEnergyOverEnergyDensity()
    {
        var energy = Energy.FromJoules(10);
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        Volume volume = energy / energyDensity;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsEnergyOverPressure()
    {
        var energy = Energy.FromJoules(10);
        var pressure = Pressure.FromPascals(5);

        Volume volume = energy / pressure;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsMassOverDensity()
    {
        var mass = Mass.FromKilograms(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        Volume volume = mass / density;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsVolumeFlowRateOverAngularVelocity()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Volume volume = volumeFlowRate / angularVelocity;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsVolumeFlowRateOverFrequency()
    {
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(10);
        var frequency = Frequency.FromHertz(5);

        Volume volume = volumeFlowRate / frequency;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsLengthCubed()
    {
        var length = Length.FromMeters(5);

        Volume volume = length.Pow3();

        Assert.That(volume.CubicMeters, Is.EqualTo(125.0));
    }

    [Test]
    public void AsSectionModulus_KeepsTheValue()
    {
        var volume = Volume.FromCubicMeters(5);

        SectionModulus sectionModulus = volume.AsSectionModulus();

        Assert.That(sectionModulus.CubicMeters, Is.EqualTo(5.0));
    }

    [Test]
    public void Volume_IsSpecificVolumeTimesMass()
    {
        var specificVolume = SpecificVolume.FromCubicMetersPerKilogram(2);
        var mass = Mass.FromKilograms(5);

        Volume volume = specificVolume * mass;
        Volume reversed = mass * specificVolume;

        Assert.Multiple(() =>
        {
            Assert.That(volume.CubicMeters, Is.EqualTo(10.0));
            Assert.That(reversed.CubicMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Volume_IsForceOverSpecificWeight()
    {
        var force = Force.FromNewtons(10);
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(5);

        Volume volume = force / specificWeight;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void Volume_IsHeatCapacityOverVolumetricHeatCapacity()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(5);

        Volume volume = heatCapacity / volumetricHeatCapacity;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void OilBarrel_IsFortyTwoUSGallons()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromOilBarrels(1).CubicMeters, Is.EqualTo(0.158987294928));
            Assert.That(Volume.FromCubicMeters(0.158987294928).OilBarrels, Is.EqualTo(1.0));
            Assert.That(Volume.Parse("1 bbl", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(0.158987294928));
        });
    }

    [Test]
    public void USFluidOunce_IsAHundredTwentyEighthOfAUSGallon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Volume.FromUSFluidOunces(1).CubicMeters, Is.EqualTo(2.95735295625e-5));
            Assert.That(Volume.FromCubicMeters(0.003785411784).USFluidOunces, Is.EqualTo(128.0).Within(1e-10));
            Assert.That(Volume.Parse("1 fl oz", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(2.95735295625e-5));
        });
    }

    [Test]
    public void Volume_IsPowerOverPowerDensity()
    {
        var power = Power.FromWatts(10);
        var powerDensity = PowerDensity.FromWattsPerCubicMeter(5);

        Volume volume = power / powerDensity;

        Assert.That(volume.CubicMeters, Is.EqualTo(2.0));
    }
}
