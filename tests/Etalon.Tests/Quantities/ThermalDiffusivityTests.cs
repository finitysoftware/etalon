using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ThermalDiffusivityTests
{
    [Test]
    public void SIUnit_IsTheSquareMeterPerSecond()
    {
        var thermalDiffusivity = ThermalDiffusivity.FromSquareMetersPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(thermalDiffusivity.Value, Is.EqualTo(5.0));
            Assert.That(thermalDiffusivity.UnitSymbol, Is.EqualTo("m²/s"));
            Assert.That(ThermalDiffusivity.Symbol, Is.EqualTo("m²/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecond()
    {
        var thermalDiffusivity = ThermalDiffusivity.FromSquareMetersPerSecond(1);

        Assert.That(thermalDiffusivity.BaseFormula, Is.EqualTo("m²·s⁻¹"));
    }

    [Test]
    public void ThermalDiffusivity_IsThermalConductivityOverVolumetricHeatCapacity()
    {
        var thermalConductivity = ThermalConductivity.FromWattsPerMeterKelvin(10);
        var volumetricHeatCapacity = VolumetricHeatCapacity.FromJoulesPerCubicMeterKelvin(5);

        ThermalDiffusivity thermalDiffusivity = thermalConductivity / volumetricHeatCapacity;

        Assert.That(thermalDiffusivity.SquareMetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AsKinematicViscosity_KeepsTheValue()
    {
        var thermalDiffusivity = ThermalDiffusivity.FromSquareMetersPerSecond(5);

        KinematicViscosity kinematicViscosity = thermalDiffusivity.AsKinematicViscosity();

        Assert.That(kinematicViscosity.SquareMetersPerSecond, Is.EqualTo(5.0));
    }

    [Test]
    public void SquareMillimetersPerSecond_ConvertToSquareMetersPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ThermalDiffusivity.FromSquareMillimetersPerSecond(3).SquareMetersPerSecond, Is.EqualTo(3e-6));
            Assert.That(ThermalDiffusivity.FromSquareMetersPerSecond(1).SquareMillimetersPerSecond, Is.EqualTo(1.0 / (3e-6 / 3)).Within(1e-10).Percent);
            Assert.That(ThermalDiffusivity.Parse("3 mm²/s", CultureInfo.InvariantCulture).SquareMetersPerSecond, Is.EqualTo(3e-6));
        });
    }
}
