using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagneticFieldStrengthTests
{
    [Test]
    public void SIUnit_IsTheAmperePerMeter()
    {
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(magneticFieldStrength.Value, Is.EqualTo(5.0));
            Assert.That(magneticFieldStrength.UnitSymbol, Is.EqualTo("A/m"));
            Assert.That(MagneticFieldStrength.Symbol, Is.EqualTo("A/m"));
        });
    }

    [Test]
    public void BaseFormula_IsAmperePerMeter()
    {
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(1);

        Assert.That(magneticFieldStrength.BaseFormula, Is.EqualTo("m⁻¹·A"));
    }

    [Test]
    public void MagneticFieldStrength_IsElectricCurrentOverLength()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var length = Length.FromMeters(5);

        MagneticFieldStrength magneticFieldStrength = electricCurrent / length;

        Assert.That(magneticFieldStrength.AmperesPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticFieldStrength_IsMagneticFieldOverPermeability()
    {
        var magneticField = MagneticField.FromTeslas(10);
        var permeability = Permeability.FromHenriesPerMeter(5);

        MagneticFieldStrength magneticFieldStrength = magneticField / permeability;

        Assert.That(magneticFieldStrength.AmperesPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticFieldStrength_IsPowerPerAreaOverElectricField()
    {
        var powerPerArea = PowerPerArea.FromWattsPerSquareMeter(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        MagneticFieldStrength magneticFieldStrength = powerPerArea / electricField;

        Assert.That(magneticFieldStrength.AmperesPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void Oersted_IsAThousandOverFourPiAmperesPerMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MagneticFieldStrength.FromOersteds(1).AmperesPerMeter, Is.EqualTo(79.57747154594767));
            Assert.That(MagneticFieldStrength.FromAmperesPerMeter(79.57747154594767).Oersteds, Is.EqualTo(1.0).Within(1e-14));
            Assert.That(MagneticFieldStrength.Parse("1 Oe", CultureInfo.InvariantCulture).AmperesPerMeter, Is.EqualTo(79.57747154594767));
        });
    }
}
