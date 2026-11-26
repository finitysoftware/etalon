using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class BulkModulusTests
{
    [Test]
    public void SIUnit_IsThePascal()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        Assert.Multiple(() =>
        {
            Assert.That(bulkModulus.Value, Is.EqualTo(5.0));
            Assert.That(bulkModulus.UnitSymbol, Is.EqualTo("Pa"));
            Assert.That(BulkModulus.Symbol, Is.EqualTo("Pa"));
        });
    }

    [Test]
    public void Psi_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(BulkModulus.FromPsi(1).Pascals, Is.EqualTo(6894.757293168362));
            Assert.That(BulkModulus.FromPascals(1).Psi, Is.EqualTo(0.0001450377377302092).Within(1e-16));
            Assert.That(BulkModulus.Parse("1 psi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894.757293168362).Within(1e-9));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var bulkModulus = BulkModulus.FromPascals(1);

        Assert.That(bulkModulus.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void AsEnergyDensity_KeepsTheValue()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        EnergyDensity energyDensity = bulkModulus.AsEnergyDensity();

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsPressure_KeepsTheValue()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        Pressure pressure = bulkModulus.AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsShearModulus_KeepsTheValue()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        ShearModulus shearModulus = bulkModulus.AsShearModulus();

        Assert.That(shearModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsStress_KeepsTheValue()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        Stress stress = bulkModulus.AsStress();

        Assert.That(stress.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsYoungModulus_KeepsTheValue()
    {
        var bulkModulus = BulkModulus.FromPascals(5);

        YoungModulus youngModulus = bulkModulus.AsYoungModulus();

        Assert.That(youngModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void Ksi_IsAThousandPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(BulkModulus.FromKsi(1).Pascals, Is.EqualTo(6894757.293168361));
            Assert.That(BulkModulus.FromPascals(6894757.293168361).Ksi, Is.EqualTo(1.0));
            Assert.That(BulkModulus.Parse("1 ksi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894757.293168361));
        });
    }
}
