using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ElectricDisplacementTests
{
    [Test]
    public void SIUnit_IsTheCoulombPerSquareMeter()
    {
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(electricDisplacement.Value, Is.EqualTo(5.0));
            Assert.That(electricDisplacement.UnitSymbol, Is.EqualTo("C/m²"));
            Assert.That(ElectricDisplacement.Symbol, Is.EqualTo("C/m²"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondAmperePerMeterSquared()
    {
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(1);

        Assert.That(electricDisplacement.BaseFormula, Is.EqualTo("m⁻²·s·A"));
    }

    [Test]
    public void ElectricDisplacement_IsPermittivityTimesElectricField()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(2);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        ElectricDisplacement electricDisplacement = permittivity * electricField;
        ElectricDisplacement reversed = electricField * permittivity;

        Assert.Multiple(() =>
        {
            Assert.That(electricDisplacement.CoulombsPerSquareMeter, Is.EqualTo(10.0));
            Assert.That(reversed.CoulombsPerSquareMeter, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricDisplacement_IsChargeOverArea()
    {
        var charge = Charge.FromCoulombs(10);
        var area = Area.FromSquareMeters(5);

        ElectricDisplacement electricDisplacement = charge / area;

        Assert.That(electricDisplacement.CoulombsPerSquareMeter, Is.EqualTo(2.0));
    }
}
