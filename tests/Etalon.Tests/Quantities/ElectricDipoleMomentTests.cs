using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ElectricDipoleMomentTests
{
    [Test]
    public void SIUnit_IsTheCoulombMeter()
    {
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(electricDipoleMoment.Value, Is.EqualTo(5.0));
            Assert.That(electricDipoleMoment.UnitSymbol, Is.EqualTo("C·m"));
            Assert.That(ElectricDipoleMoment.Symbol, Is.EqualTo("C·m"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSecondAmpere()
    {
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(1);

        Assert.That(electricDipoleMoment.BaseFormula, Is.EqualTo("m·s·A"));
    }

    [Test]
    public void ElectricDipoleMoment_IsChargeTimesLength()
    {
        var charge = Charge.FromCoulombs(2);
        var length = Length.FromMeters(5);

        ElectricDipoleMoment electricDipoleMoment = charge * length;
        ElectricDipoleMoment reversed = length * charge;

        Assert.Multiple(() =>
        {
            Assert.That(electricDipoleMoment.CoulombMeters, Is.EqualTo(10.0));
            Assert.That(reversed.CoulombMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricDipoleMoment_IsEnergyOverElectricField()
    {
        var energy = Energy.FromJoules(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        ElectricDipoleMoment electricDipoleMoment = energy / electricField;

        Assert.That(electricDipoleMoment.CoulombMeters, Is.EqualTo(2.0));
    }
}
