using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MolarConcentrationTests
{
    [Test]
    public void SIUnit_IsTheMolePerCubicMeter()
    {
        var molarConcentration = MolarConcentration.FromMolesPerCubicMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(molarConcentration.Value, Is.EqualTo(5.0));
            Assert.That(molarConcentration.UnitSymbol, Is.EqualTo("mol/m³"));
            Assert.That(MolarConcentration.Symbol, Is.EqualTo("mol/m³"));
        });
    }

    [Test]
    public void BaseFormula_IsMolePerMeterCubed()
    {
        var molarConcentration = MolarConcentration.FromMolesPerCubicMeter(1);

        Assert.That(molarConcentration.BaseFormula, Is.EqualTo("m⁻³·mol"));
    }

    [Test]
    public void MolePerLiter_IsAThousandMolesPerCubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MolarConcentration.FromMolesPerLiter(1).MolesPerCubicMeter, Is.EqualTo(1000.0));
            Assert.That(MolarConcentration.FromMolesPerCubicMeter(1).MolesPerLiter, Is.EqualTo(0.001));
            Assert.That(MolarConcentration.Parse("1 mol/L", CultureInfo.InvariantCulture).MolesPerCubicMeter, Is.EqualTo(1000.0));
        });
    }

    [Test]
    public void MolarConcentration_IsAmountOfSubstanceOverVolume()
    {
        var amountOfSubstance = AmountOfSubstance.FromMoles(10);
        var volume = Volume.FromCubicMeters(5);

        MolarConcentration molarConcentration = amountOfSubstance / volume;

        Assert.That(molarConcentration.MolesPerCubicMeter, Is.EqualTo(2.0));
    }
}
