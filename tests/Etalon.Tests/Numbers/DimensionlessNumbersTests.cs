using Etalon.Quantities;

namespace Etalon.Tests.Numbers;

[TestFixture]
public class DimensionlessNumbersTests
{
    [Test]
    public void Reynolds_IsTheDensityTimesTheVelocityTimesTheLengthOverTheViscosity()
    {
        var density = Density.FromKilogramsPerCubicMeter(1000);
        var velocity = Velocity.FromMetersPerSecond(2);
        var length = Length.FromMeters(0.05);
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(0.001);

        double reynolds = DimensionlessNumbers.Reynolds(density, velocity, length, dynamicViscosity);

        Assert.That(reynolds, Is.EqualTo(100000.0).Within(1e-6));
    }

    [Test]
    public void Prandtl_IsTheSpecificHeatCapacityTimesTheViscosityOverTheConductivity()
    {
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(4180);
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(0.001);
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(0.6);

        double prandtl = DimensionlessNumbers.Prandtl(specificHeatCapacity, dynamicViscosity, thermalConductivity);

        Assert.That(prandtl, Is.EqualTo(4180 * 0.001 / 0.6).Within(1e-12));
    }

    [Test]
    public void Nusselt_IsTheHeatTransferCoefficientTimesTheLengthOverTheConductivityOfTheFluid()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(100);
        var length = Length.FromMeters(0.5);
        var fluidConductivity = ThermalConductivity.FromWattsPerMeterKelvin(0.025);

        double nusselt = DimensionlessNumbers.Nusselt(heatTransferCoefficient, length, fluidConductivity);

        Assert.That(nusselt, Is.EqualTo(2000.0).Within(1e-9));
    }

    [Test]
    public void Biot_IsTheHeatTransferCoefficientTimesTheLengthOverTheConductivityOfTheSolid()
    {
        var heatTransferCoefficient = HeatTransferCoefficient.FromWattsPerSquareMeterKelvin(100);
        var length = Length.FromMeters(0.02);
        var solidConductivity = ThermalConductivity.FromWattsPerMeterKelvin(50);

        double biot = DimensionlessNumbers.Biot(heatTransferCoefficient, length, solidConductivity);

        Assert.That(biot, Is.EqualTo(0.04).Within(1e-12));
    }

    [Test]
    public void Weber_IsTheDensityTimesTheVelocitySquaredTimesTheLengthOverTheSurfaceTension()
    {
        var density = Density.FromKilogramsPerCubicMeter(1000);
        var velocity = Velocity.FromMetersPerSecond(2);
        var length = Length.FromMeters(0.001);
        var surfaceTension = ForcePerLength.FromNewtonsPerMeter(0.072);

        double weber = DimensionlessNumbers.Weber(density, velocity, length, surfaceTension);

        Assert.That(weber, Is.EqualTo(1000 * 2 * 2 * 0.001 / 0.072).Within(1e-9));
    }
}
