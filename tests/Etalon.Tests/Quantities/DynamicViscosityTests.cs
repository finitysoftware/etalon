using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DynamicViscosityTests
{
    [Test]
    public void SIUnit_IsThePascalSecond()
    {
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(dynamicViscosity.Value, Is.EqualTo(5.0));
            Assert.That(dynamicViscosity.UnitSymbol, Is.EqualTo("Pa·s"));
            Assert.That(DynamicViscosity.Symbol, Is.EqualTo("Pa·s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerMeterPerSecond()
    {
        var dynamicViscosity = DynamicViscosity.FromPascalSeconds(1);

        Assert.That(dynamicViscosity.BaseFormula, Is.EqualTo("kg·m⁻¹·s⁻¹"));
    }

    [Test]
    public void Poise_IsATenthOfAPascalSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(DynamicViscosity.FromPoise(1).PascalSeconds, Is.EqualTo(0.1));
            Assert.That(DynamicViscosity.FromPascalSeconds(1).Poise, Is.EqualTo(10.0));
            Assert.That(DynamicViscosity.Parse("1 P", CultureInfo.InvariantCulture).PascalSeconds, Is.EqualTo(0.1));
        });
    }

    [Test]
    public void Centipoise_IsAThousandthOfAPascalSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(DynamicViscosity.FromCentipoise(1).PascalSeconds, Is.EqualTo(0.001));
            Assert.That(DynamicViscosity.FromPascalSeconds(1).Centipoise, Is.EqualTo(1000.0));
            Assert.That(DynamicViscosity.Parse("1 cP", CultureInfo.InvariantCulture).PascalSeconds, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void OfShearedFluid_IsStressTimesGapOverVelocity()
    {
        var stress = Stress.FromPascals(10);
        var velocity = Velocity.FromMetersPerSecond(5);
        var gap = Length.FromMeters(2);

        DynamicViscosity dynamicViscosity = DynamicViscosity.OfShearedFluid(stress, velocity, gap);

        Assert.That(dynamicViscosity.PascalSeconds, Is.EqualTo(4.0));
    }

    [Test]
    public void DynamicViscosity_IsKinematicViscosityTimesDensity()
    {
        var kinematicViscosity = KinematicViscosity.FromSquareMetersPerSecond(2);
        var density = Density.FromKilogramsPerCubicMeter(5);

        DynamicViscosity dynamicViscosity = kinematicViscosity * density;
        DynamicViscosity reversed = density * kinematicViscosity;

        Assert.Multiple(() =>
        {
            Assert.That(dynamicViscosity.PascalSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.PascalSeconds, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void DynamicViscosity_IsNotPressureTimesTime()
    {
        var missing = typeof(Pressure).GetMethod("op_Multiply", new[] { typeof(Pressure), typeof(Time) });
        var neighbour = typeof(Pressure).GetMethod("op_Multiply", new[] { typeof(Pressure), typeof(Volume) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
