using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SpecificEnergyTests
{
    [Test]
    public void SIUnit_IsTheJoulePerKilogram()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Assert.Multiple(() =>
        {
            Assert.That(specificEnergy.Value, Is.EqualTo(5.0));
            Assert.That(specificEnergy.UnitSymbol, Is.EqualTo("J/kg"));
            Assert.That(SpecificEnergy.Symbol, Is.EqualTo("J/kg"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondSquared()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(1);

        Assert.That(specificEnergy.BaseFormula, Is.EqualTo("m²·s⁻²"));
    }

    [Test]
    public void SpecificEnergy_IsAccelerationTimesLength()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(2);
        var length = Length.FromMeters(5);

        SpecificEnergy specificEnergy = acceleration * length;
        SpecificEnergy reversed = length * acceleration;

        Assert.Multiple(() =>
        {
            Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKilogram, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void SpecificEnergy_IsSpecificHeatCapacityTimesTemperatureDifference()
    {
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        SpecificEnergy specificEnergy = specificHeatCapacity * temperatureDifference;
        SpecificEnergy reversed = temperatureDifference * specificHeatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKilogram, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void SpecificEnergy_IsSpecificPowerTimesTime()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(2);
        var time = Time.FromSeconds(5);

        SpecificEnergy specificEnergy = specificPower * time;
        SpecificEnergy reversed = time * specificPower;

        Assert.Multiple(() =>
        {
            Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKilogram, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void SpecificEnergy_IsVelocityTimesVelocity()
    {
        var first = Velocity.FromMetersPerSecond(2);
        var second = Velocity.FromMetersPerSecond(5);

        SpecificEnergy specificEnergy = first * second;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(10.0));
    }

    [Test]
    public void SpecificEnergy_IsEnergyOverMass()
    {
        var energy = Energy.FromJoules(10);
        var mass = Mass.FromKilograms(5);

        SpecificEnergy specificEnergy = energy / mass;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificEnergy_IsHeatOverMass()
    {
        var heat = Heat.FromJoules(10);
        var mass = Mass.FromKilograms(5);

        SpecificEnergy specificEnergy = heat / mass;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificEnergy_IsMolarEnergyOverMolarMass()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var molarMass = MolarMass.FromKilogramsPerMole(5);

        SpecificEnergy specificEnergy = molarEnergy / molarMass;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificEnergy_IsPowerOverMassFlowRate()
    {
        var power = Power.FromWatts(10);
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(5);

        SpecificEnergy specificEnergy = power / massFlowRate;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificEnergy_IsPressureOverDensity()
    {
        var pressure = Pressure.FromPascals(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        SpecificEnergy specificEnergy = pressure / density;

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificEnergy_IsVelocitySquared()
    {
        var velocity = Velocity.FromMetersPerSecond(5);

        SpecificEnergy specificEnergy = velocity.Pow2();

        Assert.That(specificEnergy.JoulesPerKilogram, Is.EqualTo(25.0));
    }

    [Test]
    public void AsAbsorbedDose_KeepsTheValue()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        AbsorbedDose absorbedDose = specificEnergy.AsAbsorbedDose();

        Assert.That(absorbedDose.Grays, Is.EqualTo(5.0));
    }

    [Test]
    public void AsDoseEquivalent_KeepsTheValue()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        DoseEquivalent doseEquivalent = specificEnergy.AsDoseEquivalent();

        Assert.That(doseEquivalent.Sieverts, Is.EqualTo(5.0));
    }

    [Test]
    public void WattHourPerKilogram_IsThirtySixHundredJoulesPerKilogram()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SpecificEnergy.FromWattHoursPerKilogram(1).JoulesPerKilogram, Is.EqualTo(3600.0));
            Assert.That(SpecificEnergy.FromJoulesPerKilogram(7200).WattHoursPerKilogram, Is.EqualTo(2.0));
            Assert.That(SpecificEnergy.Parse("1 W·h/kg", CultureInfo.InvariantCulture).JoulesPerKilogram, Is.EqualTo(3600.0));
        });
    }
}
