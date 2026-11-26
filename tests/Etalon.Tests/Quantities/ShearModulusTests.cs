using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ShearModulusTests
{
    [Test]
    public void SIUnit_IsThePascal()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        Assert.Multiple(() =>
        {
            Assert.That(shearModulus.Value, Is.EqualTo(5.0));
            Assert.That(shearModulus.UnitSymbol, Is.EqualTo("Pa"));
            Assert.That(ShearModulus.Symbol, Is.EqualTo("Pa"));
        });
    }

    [Test]
    public void Psi_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ShearModulus.FromPsi(1).Pascals, Is.EqualTo(6894.757293168362));
            Assert.That(ShearModulus.FromPascals(1).Psi, Is.EqualTo(0.0001450377377302092).Within(1e-16));
            Assert.That(ShearModulus.Parse("1 psi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894.757293168362).Within(1e-9));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var shearModulus = ShearModulus.FromPascals(1);

        Assert.That(shearModulus.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void AsBulkModulus_KeepsTheValue()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        BulkModulus bulkModulus = shearModulus.AsBulkModulus();

        Assert.That(bulkModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsEnergyDensity_KeepsTheValue()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        EnergyDensity energyDensity = shearModulus.AsEnergyDensity();

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsPressure_KeepsTheValue()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        Pressure pressure = shearModulus.AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsStress_KeepsTheValue()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        Stress stress = shearModulus.AsStress();

        Assert.That(stress.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsYoungModulus_KeepsTheValue()
    {
        var shearModulus = ShearModulus.FromPascals(5);

        YoungModulus youngModulus = shearModulus.AsYoungModulus();

        Assert.That(youngModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void Ksi_IsAThousandPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ShearModulus.FromKsi(1).Pascals, Is.EqualTo(6894757.293168361));
            Assert.That(ShearModulus.FromPascals(6894757.293168361).Ksi, Is.EqualTo(1.0));
            Assert.That(ShearModulus.Parse("1 ksi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894757.293168361));
        });
    }
}
