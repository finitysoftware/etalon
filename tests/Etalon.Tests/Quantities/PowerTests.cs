using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PowerTests
{
    [Test]
    public void SIUnit_IsTheWatt()
    {
        var power = Power.FromWatts(5);

        Assert.Multiple(() =>
        {
            Assert.That(power.Value, Is.EqualTo(5.0));
            Assert.That(power.UnitSymbol, Is.EqualTo("W"));
            Assert.That(Power.Symbol, Is.EqualTo("W"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubed()
    {
        var power = Power.FromWatts(1);

        Assert.That(power.BaseFormula, Is.EqualTo("kg·m²·s⁻³"));
    }

    [Test]
    public void Horsepower_ConvertsToWatts()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Power.FromHorsepower(1).Watts, Is.EqualTo(745.69987158227022));
            Assert.That(Power.FromWatts(1).Horsepower, Is.EqualTo(0.0013410220895950279).Within(1e-15));
            Assert.That(Power.Parse("1 hp", CultureInfo.InvariantCulture).Watts, Is.EqualTo(745.69987158227022));
        });
    }

    [Test]
    public void ElectricalHorsepower_IsSevenHundredFortySixWatts()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Power.FromElectricalHorsepower(1).Watts, Is.EqualTo(746.0));
            Assert.That(Power.FromWatts(373).ElectricalHorsepower, Is.EqualTo(0.5));
            Assert.That(Power.Parse("1 hp(E)", CultureInfo.InvariantCulture).Watts, Is.EqualTo(746.0));
        });
    }

    [Test]
    public void MetricHorsepower_ConvertsToWatts()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Power.FromMetricHorsepower(1).Watts, Is.EqualTo(735.49875));
            Assert.That(Power.FromWatts(1).MetricHorsepower, Is.EqualTo(0.0013596216173039043).Within(1e-15));
            Assert.That(Power.Parse("1 PS", CultureInfo.InvariantCulture).Watts, Is.EqualTo(735.49875));
        });
    }

    [Test]
    public void BritishThermalUnitPerHour_ConvertsToWatts()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Power.FromBritishThermalUnitsPerHour(1).Watts, Is.EqualTo(0.2930710701722222).Within(1e-15));
            Assert.That(Power.FromWatts(1).BritishThermalUnitsPerHour, Is.EqualTo(3.4121416331279417).Within(1e-13));
            Assert.That(Power.Parse("1 BTU/h", CultureInfo.InvariantCulture).Watts, Is.EqualTo(0.2930710701722222).Within(1e-15));
        });
    }

    [Test]
    public void Power_IsEnergyTimesFrequency()
    {
        var energy = Energy.FromJoules(2);
        var frequency = Frequency.FromHertz(5);

        Power power = energy * frequency;
        Power reversed = frequency * energy;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsForceTimesVelocity()
    {
        var force = Force.FromNewtons(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        Power power = force * velocity;
        Power reversed = velocity * force;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsMassFlowRateTimesSpecificEnergy()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(2);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Power power = massFlowRate * specificEnergy;
        Power reversed = specificEnergy * massFlowRate;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsPowerPerAreaTimesArea()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        Power power = powerPerArea * area;
        Power reversed = area * powerPerArea;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsPressureTimesVolumeFlowRate()
    {
        var pressure = Pressure.FromPascals(2);
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        Power power = pressure * volumeFlowRate;
        Power reversed = volumeFlowRate * pressure;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsRadiantIntensityTimesSolidAngle()
    {
        var radiantIntensity = RadiantIntensity.FromWattsPerSteradian(2);
        var solidAngle = SolidAngle.FromSteradians(5);

        Power power = radiantIntensity * solidAngle;
        Power reversed = solidAngle * radiantIntensity;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsSpecificPowerTimesMass()
    {
        var specificPower = SpecificPower.FromWattsPerKilogram(2);
        var mass = Mass.FromKilograms(5);

        Power power = specificPower * mass;
        Power reversed = mass * specificPower;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsThermalConductanceTimesTemperatureDifference()
    {
        var thermalConductance = ThermalConductance.FromWattsPerKelvin(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Power power = thermalConductance * temperatureDifference;
        Power reversed = temperatureDifference * thermalConductance;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsTorqueTimesAngularVelocity()
    {
        var torque = Torque.FromNewtonMeters(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Power power = torque * angularVelocity;
        Power reversed = angularVelocity * torque;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsVoltageTimesElectricCurrent()
    {
        var voltage = Voltage.FromVolts(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Power power = voltage * electricCurrent;
        Power reversed = electricCurrent * voltage;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsEnergyOverTime()
    {
        var energy = Energy.FromJoules(10);
        var time = Time.FromSeconds(5);

        Power power = energy / time;

        Assert.That(power.Watts, Is.EqualTo(2.0));
    }

    [Test]
    public void Power_IsHeatOverTime()
    {
        var heat = Heat.FromJoules(10);
        var time = Time.FromSeconds(5);

        Power power = heat / time;

        Assert.That(power.Watts, Is.EqualTo(2.0));
    }

    [Test]
    public void Power_IsLuminousFluxOverLuminousEfficacy()
    {
        var luminousFlux = LuminousFlux.FromLumens(10);
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(5);

        Power power = luminousFlux / luminousEfficacy;

        Assert.That(power.Watts, Is.EqualTo(2.0));
    }

    [Test]
    public void Power_IsTemperatureDifferenceOverThermalResistance()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var thermalResistance = ThermalResistance.FromKelvinsPerWatt(5);

        Power power = temperatureDifference / thermalResistance;

        Assert.That(power.Watts, Is.EqualTo(2.0));
    }

    [Test]
    public void Power_IsWorkOverTime()
    {
        var work = Work.FromJoules(10);
        var time = Time.FromSeconds(5);

        Power power = work / time;

        Assert.That(power.Watts, Is.EqualTo(2.0));
    }

    [Test]
    public void Conducted_IsThermalConductivityTimesAreaTimesTemperatureDifferenceOverThickness()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(10);
        var area = Area.FromSquareMeters(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);
        var thickness = Length.FromMeters(10);

        Power power = Power.Conducted(thermalConductivity, area, temperatureDifference, thickness);

        Assert.That(power.Watts, Is.EqualTo(10.0));
    }

    [Test]
    public void Radiated_IsTheStefanBoltzmannLaw()
    {
        var area = Area.FromSquareMeters(2);
        var temperature = Temperature.FromKelvins(1000);

        Power power = Power.Radiated(0.5, area, temperature);

        Assert.That(power.Watts, Is.EqualTo(0.5 * 5.670374419e-8 * 2 * 1e12).Within(1e-4));
    }

    [Test]
    public void Power_IsHeatCapacityTimesTemperatureChangeRate()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(2);
        var temperatureChangeRate = TemperatureChangeRate.FromKelvinsPerSecond(5);

        Power power = heatCapacity * temperatureChangeRate;
        Power reversed = temperatureChangeRate * heatCapacity;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Power_IsPowerDensityTimesVolume()
    {
        var powerDensity = PowerDensity.FromWattsPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        Power power = powerDensity * volume;
        Power reversed = volume * powerDensity;

        Assert.Multiple(() =>
        {
            Assert.That(power.Watts, Is.EqualTo(10.0));
            Assert.That(reversed.Watts, Is.EqualTo(10.0));
        });
    }
}
