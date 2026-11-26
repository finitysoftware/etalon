using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PermeabilityTests
{
    [Test]
    public void SIUnit_IsTheHenryPerMeter()
    {
        var permeability = Permeability.FromHenriesPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(permeability.Value, Is.EqualTo(5.0));
            Assert.That(permeability.UnitSymbol, Is.EqualTo("H/m"));
            Assert.That(Permeability.Symbol, Is.EqualTo("H/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterPerSecondSquaredPerAmpereSquared()
    {
        var permeability = Permeability.FromHenriesPerMeter(1);

        Assert.That(permeability.BaseFormula, Is.EqualTo("kg·m·s⁻²·A⁻²"));
    }

    [Test]
    public void Permeability_IsMagneticFieldOverMagneticFieldStrength()
    {
        var magneticField = MagneticField.FromTeslas(10);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        Permeability permeability = magneticField / magneticFieldStrength;

        Assert.That(permeability.HenriesPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void OfSolenoid_IsInductanceTimesLengthOverTheTurnsSquaredAndCrossSection()
    {
        var inductance = Inductance.FromHenries(10);
        var crossSection = Area.FromSquareMeters(5);
        var length = Length.FromMeters(10);

        Permeability permeability = Permeability.OfSolenoid(inductance, 2, crossSection, length);

        Assert.That(permeability.HenriesPerMeter, Is.EqualTo(5.0));
    }
}
