using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class RatioTests
{
    [Test]
    public void SIUnit_HasNoSymbol()
    {
        var ratio = Ratio.FromDecimalFractions(5);

        Assert.Multiple(() =>
        {
            Assert.That(ratio.Value, Is.EqualTo(5.0));
            Assert.That(ratio.UnitSymbol, Is.Empty);
            Assert.That(Ratio.Symbol, Is.Empty);
        });
    }

    [Test]
    public void BaseFormula_IsOne()
    {
        var ratio = Ratio.FromDecimalFractions(1);

        Assert.That(ratio.BaseFormula, Is.EqualTo("1"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(Ratio).GetMethod("FromKilodecimalFractions");
        var unprefixed = typeof(Ratio).GetMethod("FromDecimalFractions");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void Parse_ReadsANumberWithoutASymbol()
    {
        var ratio = Ratio.Parse("0.5", CultureInfo.InvariantCulture);

        Assert.That(ratio.DecimalFractions, Is.EqualTo(0.5));
    }

    [Test]
    public void ToString_WritesOnlyTheNumber()
    {
        var ratio = Ratio.FromDecimalFractions(0.5);

        var text = ratio.ToString(null, CultureInfo.InvariantCulture);

        Assert.That(text, Is.EqualTo("0.5"));
    }

    [Test]
    public void Ratio_IsThermalExpansionCoefficientTimesTemperatureDifference()
    {
        var thermalExpansionCoefficient = ThermalExpansionCoefficient.FromReciprocalKelvins(2);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Ratio ratio = thermalExpansionCoefficient * temperatureDifference;
        Ratio reversed = temperatureDifference * thermalExpansionCoefficient;

        Assert.Multiple(() =>
        {
            Assert.That(ratio.DecimalFractions, Is.EqualTo(10.0));
            Assert.That(reversed.DecimalFractions, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Ratio_IsLengthOverLength()
    {
        var elongation = Length.FromMeters(10);
        var length = Length.FromMeters(5);

        Ratio ratio = elongation / length;

        Assert.That(ratio.DecimalFractions, Is.EqualTo(2.0));
    }

    [Test]
    public void Ratio_IsStressOverBulkModulus()
    {
        var stress = Stress.FromPascals(10);
        var bulkModulus = BulkModulus.FromPascals(5);

        Ratio ratio = stress / bulkModulus;

        Assert.That(ratio.DecimalFractions, Is.EqualTo(2.0));
    }

    [Test]
    public void Ratio_IsStressOverShearModulus()
    {
        var stress = Stress.FromPascals(10);
        var shearModulus = ShearModulus.FromPascals(5);

        Ratio ratio = stress / shearModulus;

        Assert.That(ratio.DecimalFractions, Is.EqualTo(2.0));
    }

    [Test]
    public void Ratio_IsStressOverYoungModulus()
    {
        var stress = Stress.FromPascals(10);
        var youngModulus = YoungModulus.FromPascals(5);

        Ratio ratio = stress / youngModulus;

        Assert.That(ratio.DecimalFractions, Is.EqualTo(2.0));
    }

    [Test]
    public void RatioTimesRatio_IsARatio()
    {
        var first = Ratio.FromDecimalFractions(2);
        var second = Ratio.FromDecimalFractions(5);

        Ratio product = first * second;

        Assert.That(product.DecimalFractions, Is.EqualTo(10.0));
    }

    [Test]
    public void RatioOverRatio_IsANumber()
    {
        var first = Ratio.FromDecimalFractions(10);
        var second = Ratio.FromDecimalFractions(5);

        double ratio = first / second;

        Assert.That(ratio, Is.EqualTo(2.0));
    }

    [Test]
    public void Percent_IsAHundredth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Ratio.FromPercent(25).DecimalFractions, Is.EqualTo(0.25));
            Assert.That(Ratio.FromDecimalFractions(0.5).Percent, Is.EqualTo(50.0));
            Assert.That(Ratio.Parse("25 %", CultureInfo.InvariantCulture).DecimalFractions, Is.EqualTo(0.25));
        });
    }

    [Test]
    public void PartPerMillion_IsAMillionth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Ratio.FromPartsPerMillion(3).DecimalFractions, Is.EqualTo(3e-6));
            Assert.That(Ratio.FromDecimalFractions(1).PartsPerMillion, Is.EqualTo(1e6));
            Assert.That(Ratio.Parse("3 ppm", CultureInfo.InvariantCulture).DecimalFractions, Is.EqualTo(3e-6));
        });
    }

    [Test]
    public void PartPerBillion_IsABillionth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Ratio.FromPartsPerBillion(3).DecimalFractions, Is.EqualTo(3e-9));
            Assert.That(Ratio.FromDecimalFractions(1).PartsPerBillion, Is.EqualTo(1e9));
            Assert.That(Ratio.Parse("3 ppb", CultureInfo.InvariantCulture).DecimalFractions, Is.EqualTo(3e-9));
        });
    }
}
