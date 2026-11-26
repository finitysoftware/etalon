using System.Text.Json;
using Etalon.Quantities;
using Etalon.Tests.Shared;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class DimensionalFormulaTests
{
    [Test]
    public void Constructor_TakesTheExponentsInTheOrderOfTheSIBaseUnits()
    {
        var formula = new DimensionalFormula(1, 2, 3, 4, 5, 6, 7);

        var exponents = (formula.Mass, formula.Length, formula.Time, formula.Current, formula.Temperature, formula.Amount, formula.Luminous);

        Assert.That(exponents, Is.EqualTo((1, 2, 3, 4, 5, 6, 7)));
    }

    [Test]
    public void Constructor_DefaultsTheExponentsItIsNotGivenToZero()
    {
        var formula = new DimensionalFormula(time: -2);

        var exponents = (formula.Mass, formula.Length, formula.Time, formula.Current, formula.Temperature, formula.Amount, formula.Luminous);

        Assert.That(exponents, Is.EqualTo((0, 0, -2, 0, 0, 0, 0)));
    }

    [Test]
    public void IsZero_IsTrueForTheEmptyFormula()
    {
        var formula = new DimensionalFormula();

        var isZero = formula.IsZero;

        Assert.That(isZero, Is.True);
    }

    [TestCase(1, 0, 0, 0, 0, 0, 0)]
    [TestCase(0, 1, 0, 0, 0, 0, 0)]
    [TestCase(0, 0, 1, 0, 0, 0, 0)]
    [TestCase(0, 0, 0, 1, 0, 0, 0)]
    [TestCase(0, 0, 0, 0, 1, 0, 0)]
    [TestCase(0, 0, 0, 0, 0, 1, 0)]
    [TestCase(0, 0, 0, 0, 0, 0, 1)]
    public void IsZero_IsFalseForAnyExponent(int mass, int length, int time, int current, int temperature, int amount, int luminous)
    {
        var formula = new DimensionalFormula(mass, length, time, current, temperature, amount, luminous);

        var isZero = formula.IsZero;

        Assert.That(isZero, Is.False);
    }

    [Test]
    public void Multiplication_AddsTheExponents()
    {
        var first = new DimensionalFormula(1, 2, 3, 4, 5, 6, 7);
        var second = new DimensionalFormula(10, 20, 30, 40, 50, 60, 70);

        var product = first * second;

        Assert.That(product, Is.EqualTo(new DimensionalFormula(11, 22, 33, 44, 55, 66, 77)));
    }

    [Test]
    public void Division_SubtractsTheExponents()
    {
        var first = new DimensionalFormula(1, 2, 3, 4, 5, 6, 7);
        var second = new DimensionalFormula(10, 20, 30, 40, 50, 60, 70);

        var quotient = first / second;

        Assert.That(quotient, Is.EqualTo(new DimensionalFormula(-9, -18, -27, -36, -45, -54, -63)));
    }

    [Test]
    public void Scale_MultipliesEveryExponent()
    {
        var formula = new DimensionalFormula(1, 2, 3, 4, 5, 6, 7);

        var scaled = formula.Scale(-2);

        Assert.That(scaled, Is.EqualTo(new DimensionalFormula(-2, -4, -6, -8, -10, -12, -14)));
    }

    [TestCase(2, 4, -6, 2)]
    [TestCase(-2, -4, 6, -2)]
    [TestCase(1, 2, -3, 1)]
    public void TryGetScaleFactor_IsTheMultipleOfTheBaseFormula(int mass, int length, int time, int expected)
    {
        var formula = new DimensionalFormula(mass: mass, length: length, time: time);

        var factor = formula.TryGetScaleFactor(new DimensionalFormula(mass: 1, length: 2, time: -3));

        Assert.That(factor, Is.EqualTo(expected));
    }

    [Test]
    public void TryGetScaleFactor_OfTheEmptyFormula_IsZero()
    {
        var formula = new DimensionalFormula();

        var factor = formula.TryGetScaleFactor(new DimensionalFormula(length: 1));

        Assert.That(factor, Is.EqualTo(0));
    }

    [Test]
    public void TryGetScaleFactor_IsNullForADimensionTheBaseFormulaLacks()
    {
        var force = new DimensionalFormula(mass: 1, length: 1, time: -2);

        var factor = force.TryGetScaleFactor(new DimensionalFormula(length: 1));

        Assert.That(factor, Is.Null);
    }

    [TestCase(2, -1, 1, -1)]
    [TestCase(3, 0, 2, 0)]
    public void TryGetScaleFactor_IsNullWhenTheFormulaIsNoWholeMultipleOfTheBaseFormula(int length, int time, int baseLength, int baseTime)
    {
        var formula = new DimensionalFormula(length: length, time: time);

        var factor = formula.TryGetScaleFactor(new DimensionalFormula(length: baseLength, time: baseTime));

        Assert.That(factor, Is.Null);
    }

    [Test]
    public void TryGetScaleFactor_IsNullForTheEmptyBaseFormula()
    {
        var formula = new DimensionalFormula(length: 1);

        var factor = formula.TryGetScaleFactor(new DimensionalFormula());

        Assert.That(factor, Is.Null);
    }

    [Test]
    public void Equals_IsTrueForTheSameExponents()
    {
        var first = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);
        var second = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);

        var equal = first.Equals(second);

        Assert.That(equal, Is.True);
    }

    [TestCase(1, 0, 0, 0, 0, 0, 0)]
    [TestCase(0, 1, 0, 0, 0, 0, 0)]
    [TestCase(0, 0, 1, 0, 0, 0, 0)]
    [TestCase(0, 0, 0, 1, 0, 0, 0)]
    [TestCase(0, 0, 0, 0, 1, 0, 0)]
    [TestCase(0, 0, 0, 0, 0, 1, 0)]
    [TestCase(0, 0, 0, 0, 0, 0, 1)]
    public void Equals_IsFalseWhenAnyExponentDiffers(int mass, int length, int time, int current, int temperature, int amount, int luminous)
    {
        var formula = new DimensionalFormula(mass, length, time, current, temperature, amount, luminous);

        var equal = formula.Equals(new DimensionalFormula());

        Assert.That(equal, Is.False);
    }

    [Test]
    public void EqualsObject_IsTrueForABoxedFormulaWithTheSameExponents()
    {
        var formula = new DimensionalFormula(length: 2);
        object boxed = new DimensionalFormula(length: 2);

        var equal = formula.Equals(boxed);

        Assert.That(equal, Is.True);
    }

    [Test]
    public void EqualityOperator_IsTrueForTheSameExponents()
    {
        var first = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);
        var second = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);

        var equal = first == second;

        Assert.That(equal, Is.True);
    }

    [Test]
    public void InequalityOperator_IsTrueForDifferentExponents()
    {
        var first = new DimensionalFormula(length: 2);
        var second = new DimensionalFormula(length: 3);

        var unequal = first != second;

        Assert.That(unequal, Is.True);
    }

    [Test]
    public void GetHashCode_IsTheSameForTheSameExponents()
    {
        var first = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);
        var second = new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1);

        var firstHash = first.GetHashCode();
        var secondHash = second.GetHashCode();

        Assert.That(firstHash, Is.EqualTo(secondHash));
    }

    [TestCase(1, 2, -3, -1, 0, 0, 0, "kg·m²·s⁻³·A⁻¹")]
    [TestCase(1, 2, 3, 4, 5, 6, 7, "kg·m²·s³·A⁴·K⁵·mol⁶·cd⁷")]
    [TestCase(7, 3, -11, 10, 0, 0, 0, "kg⁷·m³·s⁻¹¹·A¹⁰")]
    [TestCase(0, 0, 0, 0, 0, 0, 0, "1")]
    public void ToBaseString_WritesTheSIBaseUnitsWithTheirExponentsAsSuperscripts(int mass, int length, int time, int current, int temperature, int amount, int luminous, string expected)
    {
        var formula = new DimensionalFormula(mass, length, time, current, temperature, amount, luminous);

        var text = formula.ToBaseString();

        Assert.That(text, Is.EqualTo(expected));
    }

    [Test]
    [SetCulture("sv-SE")]
    public void ToBaseString_WritesANegativeExponentTheSameInEveryCulture()
    {
        var formula = new DimensionalFormula(time: -1);

        var text = formula.ToBaseString();

        Assert.That(text, Is.EqualTo("s⁻¹"));
    }

    [Test]
    public void Scale_ThrowsWhereAnExponentLeavesTheRangeOfAnInt()
    {
        var area = new DimensionalFormula(length: 2);

        var scale = () => area.Scale(int.MaxValue);

        Assert.That(scale, Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void Formula_IsWrittenToJsonWithItsExponents()
    {
        var formula = new DimensionalFormula(mass: 1, length: 2, time: -2);

        var json = JsonSerializer.Serialize(formula);

        Assert.That(json, Is.EqualTo(
            "{\"Mass\":1,\"Length\":2,\"Time\":-2,\"Current\":0,\"Temperature\":0,\"Amount\":0,\"Luminous\":0}"));
    }

    [Test]
    public void Formula_IsReadBackFromJsonAsItWasWritten()
    {
        var formula = new DimensionalFormula(1, 2, -3, 4, -5, 6, 7);

        var read = JsonSerializer.Deserialize<DimensionalFormula>(JsonSerializer.Serialize(formula));

        Assert.That(read, Is.EqualTo(formula));
    }

    [Test]
    public void Formula_IsWrittenThroughADataContractWithItsExponents()
    {
        var formula = new DimensionalFormula(mass: 1, length: 2, time: -2);

        var xml = DataContractXml.Write(formula);

        Assert.That(xml, Is.EqualTo(
            $"<DimensionalFormula {DataContractXml.Namespaces}><Amount>0</Amount><Current>0</Current><Length>2</Length>"
            + "<Luminous>0</Luminous><Mass>1</Mass><Temperature>0</Temperature><Time>-2</Time></DimensionalFormula>"));
    }

    [Test]
    public void Formula_IsReadBackThroughADataContractAsItWasWritten()
    {
        var formula = new DimensionalFormula(1, 2, -3, 4, -5, 6, 7);

        var read = DataContractXml.Read<DimensionalFormula>(DataContractXml.Write(formula));

        Assert.That(read, Is.EqualTo(formula));
    }

    [Test]
    public void ToString_IsTheBaseString()
    {
        var formula = new DimensionalFormula(mass: 1, length: 1, time: -2);

        var text = formula.ToString();

        Assert.That(text, Is.EqualTo("kg·m·s⁻²"));
    }
}
