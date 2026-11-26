using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagneticDipoleMomentTests
{
    [Test]
    public void SIUnit_IsTheAmpereSquareMeter()
    {
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(magneticDipoleMoment.Value, Is.EqualTo(5.0));
            Assert.That(magneticDipoleMoment.UnitSymbol, Is.EqualTo("A·m²"));
            Assert.That(MagneticDipoleMoment.Symbol, Is.EqualTo("A·m²"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterSquaredAmpere()
    {
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(1);

        Assert.That(magneticDipoleMoment.BaseFormula, Is.EqualTo("m²·A"));
    }

    [Test]
    public void MagneticDipoleMoment_IsElectricCurrentTimesArea()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(2);
        var area = Area.FromSquareMeters(5);

        MagneticDipoleMoment magneticDipoleMoment = electricCurrent * area;
        MagneticDipoleMoment reversed = area * electricCurrent;

        Assert.Multiple(() =>
        {
            Assert.That(magneticDipoleMoment.AmpereSquareMeters, Is.EqualTo(10.0));
            Assert.That(reversed.AmpereSquareMeters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MagneticDipoleMoment_IsEnergyOverMagneticField()
    {
        var energy = Energy.FromJoules(10);
        var magneticField = MagneticField.FromTeslas(5);

        MagneticDipoleMoment magneticDipoleMoment = energy / magneticField;

        Assert.That(magneticDipoleMoment.AmpereSquareMeters, Is.EqualTo(2.0));
    }
}
