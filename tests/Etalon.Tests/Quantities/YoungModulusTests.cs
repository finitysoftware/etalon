using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class YoungModulusTests
{
    [Test]
    public void SIUnit_IsThePascal()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        Assert.Multiple(() =>
        {
            Assert.That(youngModulus.Value, Is.EqualTo(5.0));
            Assert.That(youngModulus.UnitSymbol, Is.EqualTo("Pa"));
            Assert.That(YoungModulus.Symbol, Is.EqualTo("Pa"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var youngModulus = YoungModulus.FromPascals(1);

        Assert.That(youngModulus.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void Psi_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(YoungModulus.FromPsi(1).Pascals, Is.EqualTo(6894.757293168362));
            Assert.That(YoungModulus.FromPascals(1).Psi, Is.EqualTo(0.0001450377377302092).Within(1e-16));
            Assert.That(YoungModulus.Parse("1 psi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894.757293168362).Within(1e-9));
        });
    }

    [Test]
    public void YoungModulus_IsStressOverRatio()
    {
        var stress = Stress.FromPascals(10);
        var ratio = Ratio.FromDecimalFractions(5);

        YoungModulus youngModulus = stress / ratio;

        Assert.That(youngModulus.Pascals, Is.EqualTo(2.0));
    }

    [Test]
    public void AsEnergyDensity_KeepsTheValue()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        EnergyDensity energyDensity = youngModulus.AsEnergyDensity();

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsPressure_KeepsTheValue()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        Pressure pressure = youngModulus.AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsStress_KeepsTheValue()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        Stress stress = youngModulus.AsStress();

        Assert.That(stress.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void YoungModulus_DoesNotStandInForPressure()
    {
        var missing = typeof(YoungModulus).GetMethod("op_Multiply", new[] { typeof(YoungModulus), typeof(Area) });
        var neighbour = typeof(Pressure).GetMethod("op_Multiply", new[] { typeof(Pressure), typeof(Area) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void AsBulkModulus_KeepsTheValue()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        BulkModulus bulkModulus = youngModulus.AsBulkModulus();

        Assert.That(bulkModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsShearModulus_KeepsTheValue()
    {
        var youngModulus = YoungModulus.FromPascals(5);

        ShearModulus shearModulus = youngModulus.AsShearModulus();

        Assert.That(shearModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void Ksi_IsAThousandPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(YoungModulus.FromKsi(1).Pascals, Is.EqualTo(6894757.293168361));
            Assert.That(YoungModulus.FromPascals(6894757.293168361).Ksi, Is.EqualTo(1.0));
            Assert.That(YoungModulus.Parse("1 ksi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894757.293168361));
        });
    }
}
