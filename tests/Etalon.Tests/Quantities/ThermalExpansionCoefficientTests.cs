using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ThermalExpansionCoefficientTests
{
    [Test]
    public void SIUnit_IsTheReciprocalKelvin()
    {
        var thermalExpansionCoefficient = ThermalExpansionCoefficient.FromReciprocalKelvins(5);

        Assert.Multiple(() =>
        {
            Assert.That(thermalExpansionCoefficient.Value, Is.EqualTo(5.0));
            Assert.That(thermalExpansionCoefficient.UnitSymbol, Is.EqualTo("K⁻¹"));
            Assert.That(ThermalExpansionCoefficient.Symbol, Is.EqualTo("K⁻¹"));
        });
    }

    [Test]
    public void BaseFormula_IsPerKelvin()
    {
        var thermalExpansionCoefficient = ThermalExpansionCoefficient.FromReciprocalKelvins(1);

        Assert.That(thermalExpansionCoefficient.BaseFormula, Is.EqualTo("K⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(ThermalExpansionCoefficient).GetMethod("FromKiloperKelvin");
        var unprefixed = typeof(ThermalExpansionCoefficient).GetMethod("FromReciprocalKelvins");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void ThermalExpansionCoefficient_IsRatioOverTemperatureDifference()
    {
        var ratio = Ratio.FromDecimalFractions(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        ThermalExpansionCoefficient thermalExpansionCoefficient = ratio / temperatureDifference;

        Assert.That(thermalExpansionCoefficient.ReciprocalKelvins, Is.EqualTo(2.0));
    }
}
