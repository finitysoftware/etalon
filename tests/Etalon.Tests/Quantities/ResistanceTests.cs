using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ResistanceTests
{
    [Test]
    public void SIUnit_IsTheOhm()
    {
        var resistance = Resistance.FromOhms(5);

        Assert.Multiple(() =>
        {
            Assert.That(resistance.Value, Is.EqualTo(5.0));
            Assert.That(resistance.UnitSymbol, Is.EqualTo("Ω"));
            Assert.That(Resistance.Symbol, Is.EqualTo("Ω"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubedPerAmpereSquared()
    {
        var resistance = Resistance.FromOhms(1);

        Assert.That(resistance.BaseFormula, Is.EqualTo("kg·m²·s⁻³·A⁻²"));
    }

    [Test]
    public void Resistance_IsANumberOverConductance()
    {
        var conductance = Conductance.FromSiemens(4);

        Resistance resistance = 1 / conductance;

        Assert.That(resistance.Ohms, Is.EqualTo(0.25));
    }

    [Test]
    public void Resistance_IsInductanceOverTime()
    {
        var inductance = Inductance.FromHenries(10);
        var time = Time.FromSeconds(5);

        Resistance resistance = inductance / time;

        Assert.That(resistance.Ohms, Is.EqualTo(2.0));
    }

    [Test]
    public void Resistance_IsTimeOverCapacitance()
    {
        var time = Time.FromSeconds(10);
        var capacitance = Capacitance.FromFarads(5);

        Resistance resistance = time / capacitance;

        Assert.That(resistance.Ohms, Is.EqualTo(2.0));
    }

    [Test]
    public void Resistance_IsVoltageOverElectricCurrent()
    {
        var voltage = Voltage.FromVolts(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Resistance resistance = voltage / electricCurrent;

        Assert.That(resistance.Ohms, Is.EqualTo(2.0));
    }

    [Test]
    public void OfConductor_IsResistivityTimesLengthOverCrossSection()
    {
        var resistivity = Resistivity.FromOhmMeters(10);
        var length = Length.FromMeters(2);
        var crossSection = Area.FromSquareMeters(5);

        Resistance resistance = Resistance.OfConductor(resistivity, length, crossSection);

        Assert.That(resistance.Ohms, Is.EqualTo(4.0));
    }

    [Test]
    public void Resistance_IsNotResistivityOverLength()
    {
        var missing = typeof(Resistivity).GetMethod("op_Division", new[] { typeof(Resistivity), typeof(Length) });
        var neighbour = typeof(Resistivity).GetMethod("op_Division", new[] { typeof(Resistivity), typeof(Ratio) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
