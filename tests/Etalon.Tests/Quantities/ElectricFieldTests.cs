using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ElectricFieldTests
{
    [Test]
    public void SIUnit_IsTheVoltPerMeter()
    {
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(electricField.Value, Is.EqualTo(5.0));
            Assert.That(electricField.UnitSymbol, Is.EqualTo("V/m"));
            Assert.That(ElectricField.Symbol, Is.EqualTo("V/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterPerSecondCubedPerAmpere()
    {
        var electricField = ElectricField.FromVoltsPerMeter(1);

        Assert.That(electricField.BaseFormula, Is.EqualTo("kg·m·s⁻³·A⁻¹"));
    }

    [Test]
    public void ElectricField_IsMagneticFieldTimesVelocity()
    {
        var magneticField = MagneticField.FromTeslas(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        ElectricField electricField = magneticField * velocity;
        ElectricField reversed = velocity * magneticField;

        Assert.Multiple(() =>
        {
            Assert.That(electricField.VoltsPerMeter, Is.EqualTo(10.0));
            Assert.That(reversed.VoltsPerMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricField_IsResistivityTimesCurrentDensity()
    {
        var resistivity = Resistivity.FromOhmMeters(2);
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(5);

        ElectricField electricField = resistivity * currentDensity;
        ElectricField reversed = currentDensity * resistivity;

        Assert.Multiple(() =>
        {
            Assert.That(electricField.VoltsPerMeter, Is.EqualTo(10.0));
            Assert.That(reversed.VoltsPerMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricField_IsCurrentDensityOverConductivity()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(10);
        var conductivity = Conductivity.FromSiemensPerMeter(5);

        ElectricField electricField = currentDensity / conductivity;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsElectricDisplacementOverPermittivity()
    {
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(10);
        var permittivity = Permittivity.FromFaradsPerMeter(5);

        ElectricField electricField = electricDisplacement / permittivity;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsElectricFluxOverArea()
    {
        var electricFlux = ElectricFlux.FromVoltMeters(10);
        var area = Area.FromSquareMeters(5);

        ElectricField electricField = electricFlux / area;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsEnergyOverElectricDipoleMoment()
    {
        var energy = Energy.FromJoules(10);
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(5);

        ElectricField electricField = energy / electricDipoleMoment;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsForceOverCharge()
    {
        var force = Force.FromNewtons(10);
        var charge = Charge.FromCoulombs(5);

        ElectricField electricField = force / charge;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsPowerPerAreaOverMagneticFieldStrength()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        ElectricField electricField = powerPerArea / magneticFieldStrength;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricField_IsVoltageOverLength()
    {
        var voltage = Voltage.FromVolts(10);
        var length = Length.FromMeters(5);

        ElectricField electricField = voltage / length;

        Assert.That(electricField.VoltsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void KilovoltPerMillimeter_IsAMillionVoltsPerMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ElectricField.FromKilovoltsPerMillimeter(3).VoltsPerMeter, Is.EqualTo(3e6));
            Assert.That(ElectricField.FromVoltsPerMeter(1e6).KilovoltsPerMillimeter, Is.EqualTo(1.0));
            Assert.That(ElectricField.Parse("3 kV/mm", CultureInfo.InvariantCulture).VoltsPerMeter, Is.EqualTo(3e6));
        });
    }
}
