using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class StressTests
{
    [Test]
    public void SIUnit_IsThePascal()
    {
        var stress = Stress.FromPascals(5);

        Assert.Multiple(() =>
        {
            Assert.That(stress.Value, Is.EqualTo(5.0));
            Assert.That(stress.UnitSymbol, Is.EqualTo("Pa"));
            Assert.That(Stress.Symbol, Is.EqualTo("Pa"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecondSquared()
    {
        var stress = Stress.FromPascals(1);

        Assert.That(stress.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻²"));
    }

    [Test]
    public void Stress_IsTorqueOverSectionModulus()
    {
        var torque = Torque.FromNewtonMeters(10);
        var sectionModulus = SectionModulus.FromCubicMeters(5);

        Stress stress = torque / sectionModulus;

        Assert.That(stress.Pascals, Is.EqualTo(2.0));
    }

    [Test]
    public void Psi_ConvertsToPascals()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Stress.FromPsi(1).Pascals, Is.EqualTo(6894.757293168362));
            Assert.That(Stress.FromPascals(1).Psi, Is.EqualTo(0.0001450377377302092).Within(1e-16));
            Assert.That(Stress.Parse("1 psi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894.757293168362).Within(1e-9));
        });
    }

    [Test]
    public void Stress_IsBulkModulusTimesRatio()
    {
        var bulkModulus = BulkModulus.FromPascals(2);
        var ratio = Ratio.FromDecimalFractions(5);

        Stress stress = bulkModulus * ratio;
        Stress reversed = ratio * bulkModulus;

        Assert.Multiple(() =>
        {
            Assert.That(stress.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Stress_IsShearModulusTimesRatio()
    {
        var shearModulus = ShearModulus.FromPascals(2);
        var ratio = Ratio.FromDecimalFractions(5);

        Stress stress = shearModulus * ratio;
        Stress reversed = ratio * shearModulus;

        Assert.Multiple(() =>
        {
            Assert.That(stress.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Stress_IsYoungModulusTimesRatio()
    {
        var youngModulus = YoungModulus.FromPascals(2);
        var ratio = Ratio.FromDecimalFractions(5);

        Stress stress = youngModulus * ratio;
        Stress reversed = ratio * youngModulus;

        Assert.Multiple(() =>
        {
            Assert.That(stress.Pascals, Is.EqualTo(10.0));
            Assert.That(reversed.Pascals, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfShearedFluid_IsDynamicViscosityTimesVelocityOverGap()
    {
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(10);
        var velocity = Velocity.FromMetersPerSecond(2);
        var gap = Length.FromMeters(5);

        Stress stress = Stress.OfShearedFluid(dynamicViscosity, velocity, gap);

        Assert.That(stress.Pascals, Is.EqualTo(4.0));
    }

    [Test]
    public void AsEnergyDensity_KeepsTheValue()
    {
        var stress = Stress.FromPascals(5);

        EnergyDensity energyDensity = stress.AsEnergyDensity();

        Assert.That(energyDensity.JoulesPerCubicMeter, Is.EqualTo(5.0));
    }

    [Test]
    public void AsPressure_KeepsTheValue()
    {
        var stress = Stress.FromPascals(5);

        Pressure pressure = stress.AsPressure();

        Assert.That(pressure.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsYoungModulus_KeepsTheValue()
    {
        var stress = Stress.FromPascals(5);

        YoungModulus youngModulus = stress.AsYoungModulus();

        Assert.That(youngModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsBulkModulus_KeepsTheValue()
    {
        var stress = Stress.FromPascals(5);

        BulkModulus bulkModulus = stress.AsBulkModulus();

        Assert.That(bulkModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void AsShearModulus_KeepsTheValue()
    {
        var stress = Stress.FromPascals(5);

        ShearModulus shearModulus = stress.AsShearModulus();

        Assert.That(shearModulus.Pascals, Is.EqualTo(5.0));
    }

    [Test]
    public void Ksi_IsAThousandPsi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Stress.FromKsi(1).Pascals, Is.EqualTo(6894757.293168361));
            Assert.That(Stress.FromPascals(6894757.293168361).Ksi, Is.EqualTo(1.0));
            Assert.That(Stress.Parse("1 ksi", CultureInfo.InvariantCulture).Pascals, Is.EqualTo(6894757.293168361));
        });
    }
}
