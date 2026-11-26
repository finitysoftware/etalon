using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class EnergyDensityTests
{
    [Test]
    public void SIUnit_IsTheJoulePerCubicMeter()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(energyDensity.Value, Is.EqualTo(5.0));
            Assert.That(energyDensity.UnitSymbol, Is.EqualTo("J/m³"));
            Assert.That(EnergyDensity.Symbol, Is.EqualTo("J/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(1);

        Assert.That(energyDensity.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void EnergyDensity_IsEnergyOverVolume()
    {
        var energy = Energy.FromJoules(10);
        var volume = Volume.FromCubicMeters(5);

        EnergyDensity energyDensity = energy / volume;

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void OfElectricField_IsHalfThePermittivityTimesTheElectricFieldSquared()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(5);
        var electricField = ElectricField.FromVoltsPerMeter(2);

        EnergyDensity energyDensity = EnergyDensity.OfElectricField(permittivity, electricField);

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(10.0));
    }

    [Test]
    public void OfMagneticField_IsHalfTheMagneticFieldTimesTheMagneticFieldStrength()
    {
        var magneticField = MagneticField.FromTeslas(2);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        EnergyDensity energyDensity = EnergyDensity.OfMagneticField(magneticField, magneticFieldStrength);

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsPressure_KeepsTheValue()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        Pressure pressure = energyDensity.AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsStress_KeepsTheValue()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        Stress stress = energyDensity.AsStress();

        Assert.That(stress.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsYoungModulus_KeepsTheValue()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        YoungModulus youngModulus = energyDensity.AsYoungModulus();

        Assert.That(youngModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsBulkModulus_KeepsTheValue()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        BulkModulus bulkModulus = energyDensity.AsBulkModulus();

        Assert.That(bulkModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsShearModulus_KeepsTheValue()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(5);

        ShearModulus shearModulus = energyDensity.AsShearModulus();

        Assert.That(shearModulus.Pascals, Is.EqualTo(5.0));
    }
}
