using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PermittivityTests
{
    [Test]
    public void SIUnit_IsTheFaradPerMeter()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(permittivity.Value, Is.EqualTo(5.0));
            Assert.That(permittivity.UnitSymbol, Is.EqualTo("F/m"));
            Assert.That(Permittivity.Symbol, Is.EqualTo("F/m"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondToTheFourthAmpereSquaredPerKilogramPerMeterCubed()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(1);

        Assert.That(permittivity.BaseFormula, Is.EqualTo("kg⁻¹·m⁻³·s⁴·A²"));
    }

    [Test]
    public void Permittivity_IsChargeOverElectricFlux()
    {
        var charge = Charge.FromCoulombs(10);
        var electricFlux = ElectricFlux.FromVoltMeters(5);

        Permittivity permittivity = charge / electricFlux;

        Assert.That(permittivity.FaradsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Permittivity_IsElectricDisplacementOverElectricField()
    {
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Permittivity permittivity = electricDisplacement / electricField;

        Assert.That(permittivity.FaradsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void OfParallelPlates_IsCapacitanceTimesSeparationOverArea()
    {
        var capacitance = Capacitance.FromFarads(10);
        var area = Area.FromSquareMeters(5);
        var separation = Length.FromMeters(2);

        Permittivity permittivity = Permittivity.OfParallelPlates(capacitance, area, separation);

        Assert.That(permittivity.FaradsPerMeter, Is.EqualTo(4.0));
    }
}
