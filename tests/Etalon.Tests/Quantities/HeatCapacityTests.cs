using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class HeatCapacityTests
{
    [Test]
    public void SIUnit_IsTheJoulePerKelvin()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(5);

        Assert.Multiple(() =>
        {
            Assert.That(heatCapacity.Value, Is.EqualTo(5.0));
            Assert.That(heatCapacity.UnitSymbol, Is.EqualTo("J/K"));
            Assert.That(HeatCapacity.Symbol, Is.EqualTo("J/K"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerKelvin()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(1);

        Assert.That(heatCapacity.BaseFormula, Is.EqualTo("kg·m²·s⁻²·K⁻¹"));
    }

    [Test]
    public void HeatCapacity_IsMassTimesSpecificHeatCapacity()
    {
        var mass = Mass.FromKilograms(2);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        HeatCapacity heatCapacity = mass * specificHeatCapacity;
        HeatCapacity reversed = specificHeatCapacity * mass;

        Assert.Multiple(() =>
        {
            Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void HeatCapacity_IsMolarHeatCapacityTimesAmountOfSubstance()
    {
        var molarHeatCapacity = MolarHeatCapacity.FromJoulesPerMoleKelvin(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        HeatCapacity heatCapacity = molarHeatCapacity * amountOfSubstance;
        HeatCapacity reversed = amountOfSubstance * molarHeatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKelvin, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void HeatCapacity_IsHeatOverTemperatureDifference()
    {
        var heat = Heat.FromJoules(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        HeatCapacity heatCapacity = heat / temperatureDifference;

        Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void AsEntropy_KeepsTheValue()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(5);

        Entropy entropy = heatCapacity.AsEntropy();

        Assert.That(entropy.JoulesPerKelvin, Is.EqualTo(5.0));
    }

    [Test]
    public void HeatCapacity_IsPowerOverTemperatureChangeRate()
    {
        var power = Power.FromWatts(10);
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(5);

        HeatCapacity heatCapacity = power / temperatureChangeRate;

        Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(2.0));
    }

    [Test]
    public void HeatCapacity_IsVolumetricHeatCapacityTimesVolume()
    {
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(2);
        var volume = Volume.FromCubicMeters(5);

        HeatCapacity heatCapacity = volumetricHeatCapacity * volume;
        HeatCapacity reversed = volume * volumetricHeatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(heatCapacity.JoulesPerKelvin, Is.EqualTo(10.0));
            Assert.That(reversed.JoulesPerKelvin, Is.EqualTo(10.0));
        });
    }
}
