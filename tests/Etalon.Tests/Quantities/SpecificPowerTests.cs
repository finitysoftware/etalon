using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SpecificPowerTests
{
    [Test]
    public void SIUnit_IsTheWattPerKilogram()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(5);

        Assert.Multiple(() =>
        {
            Assert.That(specificPower.Value, Is.EqualTo(5.0));
            Assert.That(specificPower.UnitSymbol, Is.EqualTo("W/kg"));
            Assert.That(SpecificPower.Symbol, Is.EqualTo("W/kg"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecondCubed()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(1);

        Assert.That(specificPower.BaseFormula, Is.EqualTo("m²·s⁻³"));
    }

    [Test]
    public void AsAbsorbedDoseRate_KeepsTheValue()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(5);

        AbsorbedDoseRate absorbedDoseRate = specificPower.AsAbsorbedDoseRate();

        Assert.That(absorbedDoseRate.GraysPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void AsDoseEquivalentRate_KeepsTheValue()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(5);

        DoseEquivalentRate doseEquivalentRate = specificPower.AsDoseEquivalentRate();

        Assert.That(doseEquivalentRate.SievertsPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void SpecificPower_IsAccelerationTimesVelocity()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        SpecificPower specificPower = acceleration * velocity;
        SpecificPower reversed = velocity * acceleration;

        Assert.Multiple(() =>
        {
            Assert.That(specificPower.WattsPerKilogram, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerKilogram, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void SpecificPower_IsPowerOverMass()
    {
        var power = Power.FromWatts(10);
        var mass = Mass.FromKilograms(5);

        SpecificPower specificPower = power / mass;

        Assert.That(specificPower.WattsPerKilogram, Is.EqualTo(2.0));
    }

    [Test]
    public void SpecificPower_IsSpecificEnergyOverTime()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var time = Time.FromSeconds(5);

        SpecificPower specificPower = specificEnergy / time;

        Assert.That(specificPower.WattsPerKilogram, Is.EqualTo(2.0));
    }
}
