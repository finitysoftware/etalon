using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class HeatTests
{
    [Test]
    public void SIUnit_IsTheJoule()
    {
        var heat = Heat.FromJoules(5);

        Assert.Multiple(() =>
        {
            Assert.That(heat.Value, Is.EqualTo(5.0));
            Assert.That(heat.UnitSymbol, Is.EqualTo("J"));
            Assert.That(Heat.Symbol, Is.EqualTo("J"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquared()
    {
        var heat = Heat.FromJoules(1);

        Assert.That(heat.BaseFormula, Is.EqualTo("kg·m²·s⁻²"));
    }

    [Test]
    public void Calorie_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromCalories(1).Joules, Is.EqualTo(4.184));
            Assert.That(Heat.FromJoules(1).Calories, Is.EqualTo(0.2390057361376673).Within(1e-13));
            Assert.That(Heat.Parse("1 cal", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4.184));
        });
    }

    [Test]
    public void Kilocalorie_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromKilocalories(1).Joules, Is.EqualTo(4184.0));
            Assert.That(Heat.FromJoules(1).Kilocalories, Is.EqualTo(0.0002390057361376673).Within(1e-16));
            Assert.That(Heat.Parse("1 kcal", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4184.0));
        });
    }

    [Test]
    public void WattHour_IsThreeThousandSixHundredJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromWattHours(1).Joules, Is.EqualTo(3600.0));
            Assert.That(Heat.FromJoules(1).WattHours, Is.EqualTo(0.0002777777777777778).Within(1e-16));
            Assert.That(Heat.Parse("1 W·h", CultureInfo.InvariantCulture).Joules, Is.EqualTo(3600.0));
        });
    }

    [Test]
    public void KilowattHour_IsThreePointSixMillionJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromKilowattHours(1).Joules, Is.EqualTo(3600000.0));
            Assert.That(Heat.FromJoules(1).KilowattHours, Is.EqualTo(2.7777777777777776e-7).Within(1e-19));
            Assert.That(Heat.Parse("1 kW·h", CultureInfo.InvariantCulture).Joules, Is.EqualTo(3600000.0));
        });
    }

    [Test]
    public void BritishThermalUnit_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromBritishThermalUnits(1).Joules, Is.EqualTo(1055.05585262));
            Assert.That(Heat.FromJoules(1).BritishThermalUnits, Is.EqualTo(0.0009478171203133172).Within(1e-16));
            Assert.That(Heat.Parse("1 BTU", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1055.05585262));
        });
    }

    [Test]
    public void Erg_IsATenMillionthOfAJoule()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromErgs(13).Joules, Is.EqualTo(1.3e-6));
            Assert.That(Heat.FromJoules(1).Ergs, Is.EqualTo(1e7));
            Assert.That(Heat.Parse("1 erg", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1e-7));
        });
    }

    [Test]
    public void Electronvolt_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromElectronvolts(1).Joules, Is.EqualTo(1.602176634e-19));
            Assert.That(Heat.FromJoules(1).Electronvolts, Is.EqualTo(6.241509074460762e18).Within(1e6));
            Assert.That(Heat.Parse("1 eV", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1.602176634e-19));
        });
    }

    [Test]
    public void Heat_IsHeatCapacityTimesTemperatureDifference()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Heat heat = heatCapacity * temperatureDifference;
        Heat reversed = temperatureDifference * heatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(heat.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void AsEnergy_KeepsTheValue()
    {
        var heat = Heat.FromJoules(5);

        Energy energy = heat.AsEnergy();

        Assert.That(energy.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorque_KeepsTheValue()
    {
        var heat = Heat.FromJoules(5);

        Torque torque = heat.AsTorque();

        Assert.That(torque.NewtonMeters, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorsionalStiffness_KeepsTheValue()
    {
        var heat = Heat.FromJoules(5);

        TorsionalStiffness torsionalStiffness = heat.AsTorsionalStiffness();

        Assert.That(torsionalStiffness.NewtonMetersPerRadian, Is.EqualTo(5.0));
    }

    [Test]
    public void AsWork_KeepsTheValue()
    {
        var heat = Heat.FromJoules(5);

        Work work = heat.AsWork();

        Assert.That(work.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void FootPoundForce_IsAPoundForceAlongAFoot()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromFootPoundsForce(1).Joules, Is.EqualTo(1.3558179483314004));
            Assert.That(Heat.FromJoules(1).FootPoundsForce, Is.EqualTo(0.7375621492772654).Within(1e-15));
            Assert.That(Heat.Parse("1 ft·lbf", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1.3558179483314004));
        });
    }

    [Test]
    public void InternationalTableCalorie_IsNotTheThermochemicalOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Heat.FromInternationalTableCalories(1).Joules, Is.EqualTo(4.1868));
            Assert.That(Heat.FromJoules(8.3736).InternationalTableCalories, Is.EqualTo(2.0));
            Assert.That(Heat.Parse("1 cal(IT)", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4.1868));
        });
    }
}
