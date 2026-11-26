using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PressureTests
{
    [Test]
    public void SIUnit_IsThePascal()
    {
        var pressure = Pressure.FromPascals(5);

        Assert.Multiple(() =>
        {
            Assert.That(pressure.Value, Is.EqualTo(5.0));
            Assert.That(pressure.UnitSymbol, Is.EqualTo("Pa"));
            Assert.That(Pressure.Symbol, Is.EqualTo("Pa"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var pressure = Pressure.FromPascals(1);

        Assert.That(pressure.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void Bar_IsAHundredThousandPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromBars(1).Pascals, Is.EqualTo(1e5));
            Assert.That(Pressure.FromPascals(1).Bars, Is.EqualTo(1e-5));
            Assert.That(Pressure.Parse("1 bar", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(1e5));
        });
    }

    [Test]
    public void Millibar_IsAHundredPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromMillibars(1).Pascals, Is.EqualTo(100.0));
            Assert.That(Pressure.FromPascals(1).Millibars, Is.EqualTo(0.01));
            Assert.That(Pressure.Parse("1 mbar", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(100.0));
        });
    }

    [Test]
    public void Atmosphere_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromAtmospheres(1).Pascals, Is.EqualTo(101325.0));
            Assert.That(Pressure.FromPascals(1).Atmospheres, Is.EqualTo(9.869232667160129e-6).Within(1e-18));
            Assert.That(Pressure.Parse("1 atm", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(101325.0));
        });
    }

    [Test]
    public void Psi_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromPsi(1).Pascals, Is.EqualTo(6894.757293168362));
            Assert.That(Pressure.FromPascals(1).Psi, Is.EqualTo(0.0001450377377302092).Within(1e-16));
            Assert.That(Pressure.Parse("1 psi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894.757293168362).Within(1e-9));
        });
    }

    [Test]
    public void Torr_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromTorr(1).Pascals, Is.EqualTo(133.32236842105263).Within(1e-12));
            Assert.That(Pressure.FromPascals(1).Torr, Is.EqualTo(0.007500616827041697).Within(1e-16));
            Assert.That(Pressure.Parse("1 Torr", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(133.32236842105263).Within(1e-12));
        });
    }

    [Test]
    public void Torr_IsExactlyASevenHundredSixtiethOfAnAtmosphere()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromTorr(27).Pascals, Is.EqualTo(27.0 * 101325.0 / 760.0));
            Assert.That(Pressure.FromTorr(760).Atmospheres, Is.EqualTo(1.0));
        });
    }

    [Test]
    public void MillimeterOfMercury_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromMillimetersOfMercury(1).Pascals, Is.EqualTo(133.322387415));
            Assert.That(Pressure.FromPascals(1).MillimetersOfMercury, Is.EqualTo(0.007500615758456564).Within(1e-15));
            Assert.That(Pressure.Parse("1 mmHg", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(133.322387415));
        });
    }

    [Test]
    public void Pressure_IsAreaDensityTimesAcceleration()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(2);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Pressure pressure = areaDensity * acceleration;
        Pressure reversed = acceleration * areaDensity;

        Assert.Multiple(() =>
        {
            Assert.That(pressure.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Pressure_IsDensityTimesSpecificEnergy()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Pressure pressure = density * specificEnergy;
        Pressure reversed = specificEnergy * density;

        Assert.Multiple(() =>
        {
            Assert.That(pressure.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Pressure_IsForceOverArea()
    {
        var force = Force.FromNewtons(10);
        var area = Area.FromSquareMeters(5);

        Pressure pressure = force / area;

        Assert.That(pressure.Pascals, Is.EqualTo(2.0));
    }

    [Test]
    public void Pressure_IsPowerOverVolumeFlowRate()
    {
        var power = Power.FromWatts(10);
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        Pressure pressure = power / volumeFlowRate;

        Assert.That(pressure.Pascals, Is.EqualTo(2.0));
    }

    [Test]
    public void Dynamic_IsHalfTheDensityTimesTheVelocitySquared()
    {
        var density = Density.FromKilogramsPerCubicMeter(5);
        var velocity = Velocity.FromMetersPerSecond(2);

        Pressure pressure = Pressure.Dynamic(density, velocity);

        Assert.That(pressure.Pascals, Is.EqualTo(10.0));
    }

    [Test]
    public void OfIdealGas_IsTheAmountTimesTheGasConstantTimesTheTemperatureOverTheVolume()
    {
        var amount = AmountOfSubstance.FromMoles(2);
        var temperature = Temperature.FromKelvins(300);
        var volume = Volume.FromCubicMeters(0.5);

        Pressure pressure = Pressure.OfIdealGas(amount, temperature, volume);

        Assert.That(pressure.Pascals, Is.EqualTo(2 * 8.31446261815324 * 300 / 0.5).Within(1e-9));
    }

    [Test]
    public void OfIdealGas_GivesOneAtmosphereForAMoleInItsMolarVolumeAtZeroCelsius()
    {
        var amount = AmountOfSubstance.FromMoles(1);
        var temperature = Temperature.FromDegreesCelsius(0);
        var volume = Volume.FromLiters(22.413969545);

        Pressure pressure = Pressure.OfIdealGas(amount, temperature, volume);

        Assert.That(pressure.Pascals, Is.EqualTo(101325.0).Within(0.001));
    }

    [Test]
    public void OfIdealGas_IsWhatTheOperatorsGiveThroughTheEntropy()
    {
        var amount = AmountOfSubstance.FromMoles(2);
        var temperature = Temperature.FromKelvins(300);
        var volume = Volume.FromCubicMeters(0.5);

        Pressure pressure = (amount * PhysicalConstants.MolarGasConstant * temperature / volume).AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(Pressure.OfIdealGas(amount, temperature, volume).Pascals).Within(1e-9));
    }

    [Test]
    public void Osmotic_IsTheConcentrationTimesTheGasConstantTimesTheTemperature()
    {
        var concentration = MolarConcentration.FromMolesPerLiter(0.1);
        var temperature = Temperature.FromKelvins(300);

        Pressure pressure = Pressure.Osmotic(concentration, temperature);

        Assert.That(pressure.Pascals, Is.EqualTo(100 * 8.31446261815324 * 300).Within(1e-6));
    }

    [Test]
    public void AsEnergyDensity_KeepsTheValue()
    {
        var pressure = Pressure.FromPascals(5);

        EnergyDensity energyDensity = pressure.AsEnergyDensity();

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsStress_KeepsTheValue()
    {
        var pressure = Pressure.FromPascals(5);

        Stress stress = pressure.AsStress();

        Assert.That(stress.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsYoungModulus_KeepsTheValue()
    {
        var pressure = Pressure.FromPascals(5);

        YoungModulus youngModulus = pressure.AsYoungModulus();

        Assert.That(youngModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsBulkModulus_KeepsTheValue()
    {
        var pressure = Pressure.FromPascals(5);

        BulkModulus bulkModulus = pressure.AsBulkModulus();

        Assert.That(bulkModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsShearModulus_KeepsTheValue()
    {
        var pressure = Pressure.FromPascals(5);

        ShearModulus shearModulus = pressure.AsShearModulus();

        Assert.That(shearModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void InchOfMercury_IsTwentyFivePointFourMillimetersOfMercury()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromInchesOfMercury(1).Pascals, Is.EqualTo(3386.388640341));
            Assert.That(Pressure.FromPascals(1).InchesOfMercury, Is.EqualTo(0.0002952998330101009).Within(1e-18));
            Assert.That(Pressure.Parse("1 inHg", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(3386.388640341));
        });
    }

    [Test]
    public void InchOfWater_IsAnInchOfWaterUnderStandardGravity()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromInchesOfWater(1).Pascals, Is.EqualTo(249.08891));
            Assert.That(Pressure.FromPascals(1).InchesOfWater, Is.EqualTo(0.004014630759755623).Within(1e-17));
            Assert.That(Pressure.Parse("1 inH₂O", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(249.08891));
        });
    }

    [Test]
    public void Ksi_IsAThousandPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromKsi(1).Pascals, Is.EqualTo(6894757.293168361));
            Assert.That(Pressure.FromPascals(6894757.293168361).Ksi, Is.EqualTo(1.0));
            Assert.That(Pressure.Parse("1 ksi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894757.293168361));
        });
    }

    [Test]
    public void KilogramForcePerSquareCentimeter_IsAKilogramForceOnASquareCentimeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Pressure.FromKilogramsForcePerSquareCentimeter(1).Pascals, Is.EqualTo(98066.5));
            Assert.That(Pressure.FromPascals(196133).KilogramsForcePerSquareCentimeter, Is.EqualTo(2.0));
            Assert.That(Pressure.Parse("1 kgf/cm²", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(98066.5));
        });
    }

    [Test]
    public void Pressure_IsSpecificWeightTimesLength()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(2);
        var length = Length.FromMeters(5);

        Pressure pressure = specificWeight * length;
        Pressure reversed = length * specificWeight;

        Assert.Multiple(() =>
        {
            Assert.That(pressure.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }
}
