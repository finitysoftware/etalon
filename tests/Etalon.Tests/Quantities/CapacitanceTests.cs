using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class CapacitanceTests
{
    [Test]
    public void SIUnit_IsTheFarad()
    {
        var capacitance = Capacitance.FromFarads(5);

        Assert.Multiple(() =>
        {
            Assert.That(capacitance.Value, Is.EqualTo(5.0));
            Assert.That(capacitance.UnitSymbol, Is.EqualTo("F"));
            Assert.That(Capacitance.Symbol, Is.EqualTo("F"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondToTheFourthAmpereSquaredPerKilogramPerMeterSquared()
    {
        var capacitance = Capacitance.FromFarads(1);

        Assert.That(capacitance.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s⁴·A²"));
    }

    [Test]
    public void Capacitance_IsChargeOverVoltage()
    {
        var charge = Charge.FromCoulombs(10);
        var voltage = Voltage.FromVolts(5);

        Capacitance capacitance = charge / voltage;

        Assert.That(capacitance.Farads, Is.EqualTo(2.0));
    }

    [Test]
    public void Capacitance_IsTimeOverResistance()
    {
        var time = Time.FromSeconds(10);
        var resistance = Resistance.FromOhms(5);

        Capacitance capacitance = time / resistance;

        Assert.That(capacitance.Farads, Is.EqualTo(2.0));
    }

    [Test]
    public void OfParallelPlates_IsPermittivityTimesAreaOverSeparation()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(10);
        var area = Area.FromSquareMeters(2);
        var separation = Length.FromMeters(5);

        Capacitance capacitance = Capacitance.OfParallelPlates(permittivity, area, separation);

        Assert.That(capacitance.Farads, Is.EqualTo(4.0));
    }

    [Test]
    public void Capacitance_IsNotPermittivityTimesLength()
    {
        var missing = typeof(Permittivity).GetMethod("op_Multiply", new[] { typeof(Permittivity), typeof(Length) });
        var neighbour = typeof(Permittivity).GetMethod("op_Multiply", new[] { typeof(Permittivity), typeof(ElectricFlux) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Capacitance_IsSusceptanceOverAngularVelocity()
    {
        var susceptance = Susceptance.FromSiemens(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Capacitance capacitance = susceptance / angularVelocity;

        Assert.That(capacitance.Farads, Is.EqualTo(2.0));
    }

    [Test]
    public void Capacitance_IsCurrentOverVoltageChangeRate()
    {
        var current = ElectricCurrent.FromAmperes(10);
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(5);

        Capacitance capacitance = current / voltageChangeRate;

        Assert.That(capacitance.Farads, Is.EqualTo(2.0));
    }
}
