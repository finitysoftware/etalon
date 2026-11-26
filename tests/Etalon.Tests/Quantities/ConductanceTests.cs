using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ConductanceTests
{
    [Test]
    public void SIUnit_IsTheSiemens()
    {
        var conductance = Conductance.FromSiemens(5);

        Assert.Multiple(() =>
        {
            Assert.That(conductance.Value, Is.EqualTo(5.0));
            Assert.That(conductance.UnitSymbol, Is.EqualTo("S"));
            Assert.That(Conductance.Symbol, Is.EqualTo("S"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondCubedAmpereSquaredPerKilogramPerMeterSquared()
    {
        var conductance = Conductance.FromSiemens(1);

        Assert.That(conductance.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s³·A²"));
    }

    [Test]
    public void Conductance_IsANumberOverResistance()
    {
        var resistance = Resistance.FromOhms(4);

        Conductance conductance = 1 / resistance;

        Assert.That(conductance.Siemens, Is.EqualTo(0.25));
    }

    [Test]
    public void Conductance_IsElectricCurrentOverVoltage()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var voltage = Voltage.FromVolts(5);

        Conductance conductance = electricCurrent / voltage;

        Assert.That(conductance.Siemens, Is.EqualTo(2.0));
    }

    [Test]
    public void OfConductor_IsConductivityTimesCrossSectionOverLength()
    {
        var conductivity = Conductivity.FromSiemensPerMeter(10);
        var length = Length.FromMeters(5);
        var crossSection = Area.FromSquareMeters(2);

        Conductance conductance = Conductance.OfConductor(conductivity, length, crossSection);

        Assert.That(conductance.Siemens, Is.EqualTo(4.0));
    }

    [Test]
    public void Conductance_IsNotConductivityTimesLength()
    {
        var missing = typeof(Conductivity).GetMethod("op_Multiply", new[] { typeof(Conductivity), typeof(Length) });
        var neighbour = typeof(Conductivity).GetMethod("op_Multiply", new[] { typeof(Conductivity), typeof(ElectricField) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
