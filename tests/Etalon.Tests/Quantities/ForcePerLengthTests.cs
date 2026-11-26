using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ForcePerLengthTests
{
    [Test]
    public void SIUnit_IsTheNewtonPerMeter()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(forcePerLength.Value, Is.EqualTo(5.0));
            Assert.That(forcePerLength.UnitSymbol, Is.EqualTo("N/m"));
            Assert.That(ForcePerLength.Symbol, Is.EqualTo("N/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondSquared()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(1);

        Assert.That(forcePerLength.BaseFormula, Is.EqualTo("kg·s⁻²"));
    }

    [Test]
    public void ForcePerLength_IsMagneticFieldTimesElectricCurrent()
    {
        var magneticField = MagneticField.FromTeslas(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        ForcePerLength forcePerLength = magneticField * electricCurrent;
        ForcePerLength reversed = electricCurrent * magneticField;

        Assert.Multiple(() =>
        {
            Assert.That(forcePerLength.NewtonsPerMeter, Is.EqualTo(10.0));
            Assert.That(reversed.NewtonsPerMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfLineLoad_IsPressureTimesTheWidth()
    {
        var pressure = Pressure.FromPascals(2);
        var width = Length.FromMeters(5);

        ForcePerLength load = ForcePerLength.OfLineLoad(pressure, width);

        Assert.That(load.NewtonsPerMeter, Is.EqualTo(10.0));
    }

    [Test]
    public void ForcePerLength_IsNotPressureTimesLength()
    {
        var missing = typeof(Pressure).GetMethod("op_Multiply", new[] { typeof(Pressure), typeof(Length) });
        var neighbour = typeof(Pressure).GetMethod("op_Multiply", new[] { typeof(Pressure), typeof(Area) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void ForcePerLength_IsEnergyOverArea()
    {
        var energy = Energy.FromJoules(10);
        var area = Area.FromSquareMeters(5);

        ForcePerLength forcePerLength = energy / area;

        Assert.That(forcePerLength.NewtonsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void ForcePerLength_IsForceOverLength()
    {
        var force = Force.FromNewtons(10);
        var length = Length.FromMeters(5);

        ForcePerLength forcePerLength = force / length;

        Assert.That(forcePerLength.NewtonsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AsRadiantExposure_KeepsTheValue()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(5);

        RadiantExposure radiantExposure = forcePerLength.AsRadiantExposure();

        Assert.That(radiantExposure.JoulesPerSquareMeter, Is.EqualTo(5.0));
    }
}
