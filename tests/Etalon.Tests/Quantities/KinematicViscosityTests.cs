using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class KinematicViscosityTests
{
    [Test]
    public void SIUnit_IsTheSquareMeterPerSecond()
    {
        var kinematicViscosity = KinematicViscosity.FromSquareMetersPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(kinematicViscosity.Value, Is.EqualTo(5.0));
            Assert.That(kinematicViscosity.UnitSymbol, Is.EqualTo("m²/s"));
            Assert.That(KinematicViscosity.Symbol, Is.EqualTo("m²/s"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredPerSecond()
    {
        var kinematicViscosity = KinematicViscosity.FromSquareMetersPerSecond(1);

        Assert.That(kinematicViscosity.BaseFormula, Is.EqualTo("m²·s⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(KinematicViscosity).GetMethod("FromKilosquareMetersPerSecond");
        var unprefixed = typeof(KinematicViscosity).GetMethod("FromSquareMetersPerSecond");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void Stokes_IsATenThousandthOfASquareMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(KinematicViscosity.FromStokes(1).SquareMetersPerSecond, Is.EqualTo(0.0001));
            Assert.That(KinematicViscosity.FromSquareMetersPerSecond(1).Stokes, Is.EqualTo(10000.0));
            Assert.That(KinematicViscosity.Parse("1 St", CultureInfo.InvariantCulture).SquareMetersPerSecond, Is.EqualTo(0.0001));
        });
    }

    [Test]
    public void Centistokes_IsAMillionthOfASquareMeterPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(KinematicViscosity.FromCentistokes(1).SquareMetersPerSecond, Is.EqualTo(0.000001));
            Assert.That(KinematicViscosity.FromSquareMetersPerSecond(1).Centistokes, Is.EqualTo(1000000.0));
            Assert.That(KinematicViscosity.Parse("1 cSt", CultureInfo.InvariantCulture).SquareMetersPerSecond, Is.EqualTo(0.000001));
        });
    }

    [Test]
    public void KinematicViscosity_IsDynamicViscosityOverDensity()
    {
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        KinematicViscosity kinematicViscosity = dynamicViscosity / density;

        Assert.That(kinematicViscosity.SquareMetersPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void AsThermalDiffusivity_KeepsTheValue()
    {
        var kinematicViscosity = KinematicViscosity.FromSquareMetersPerSecond(5);

        ThermalDiffusivity thermalDiffusivity = kinematicViscosity.AsThermalDiffusivity();

        Assert.That(thermalDiffusivity.SquareMetersPerSecond, Is.EqualTo(5.0));
    }
}
