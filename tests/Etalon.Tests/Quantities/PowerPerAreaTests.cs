using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PowerPerAreaTests
{
    [Test]
    public void SIUnit_IsTheWattPerSquareMeter()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(powerPerArea.Value, Is.EqualTo(5.0));
            Assert.That(powerPerArea.UnitSymbol, Is.EqualTo("W/m²"));
            Assert.That(PowerPerArea.Symbol, Is.EqualTo("W/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondCubed()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(1);

        Assert.That(powerPerArea.BaseFormula, Is.EqualTo("kg·s⁻³"));
    }

    [Test]
    public void PowerPerArea_IsElectricFieldTimesMagneticFieldStrength()
    {
        var electricField = ElectricField.FromVoltsPerMeter(2);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        PowerPerArea powerPerArea = electricField * magneticFieldStrength;
        PowerPerArea reversed = magneticFieldStrength * electricField;

        Assert.Multiple(() =>
        {
            Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void PowerPerArea_IsHeatTransferCoefficientTimesTemperatureDifference()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        PowerPerArea powerPerArea = heatTransferCoefficient * temperatureDifference;
        PowerPerArea reversed = temperatureDifference * heatTransferCoefficient;

        Assert.Multiple(() =>
        {
            Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void PowerPerArea_IsRadianceTimesSolidAngle()
    {
        var radiance = Radiance.FromWattsPerSquareMeterSteradian(2);
        var solidAngle = SolidAngle.FromSteradians(5);

        PowerPerArea powerPerArea = radiance * solidAngle;
        PowerPerArea reversed = solidAngle * radiance;

        Assert.Multiple(() =>
        {
            Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void PowerPerArea_IsIlluminanceOverLuminousEfficacy()
    {
        var illuminance = Illuminance.FromLux(10);
        var luminousEfficacy = LuminousEfficacy.FromLumensPerWatt(5);

        PowerPerArea powerPerArea = illuminance / luminousEfficacy;

        Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void PowerPerArea_IsPowerOverArea()
    {
        var power = Power.FromWatts(10);
        var area = Area.FromSquareMeters(5);

        PowerPerArea powerPerArea = power / area;

        Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void PowerPerArea_GetsNoOperatorFromUnitsAlone()
    {
        var missing = typeof(Acceleration).GetMethod("op_Multiply", new[] { typeof(Acceleration), typeof(DynamicViscosity) });
        var neighbour = typeof(Power).GetMethod("op_Division", new[] { typeof(Power), typeof(Area) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void PowerPerArea_IsThermalConductivityTimesTemperatureGradient()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(2);
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(5);

        PowerPerArea powerPerArea = thermalConductivity * temperatureGradient;
        PowerPerArea reversed = temperatureGradient * thermalConductivity;

        Assert.Multiple(() =>
        {
            Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.WattsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void PowerPerArea_IsRadiantExposureOverTime()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(10);
        var time = Time.FromSeconds(5);

        PowerPerArea powerPerArea = radiantExposure / time;

        Assert.That(powerPerArea.WattsPerSquareMeter, Is.EqualTo(2.0));
    }
}
