using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class DimensionalAnalysisEngineTests
{
    [Test]
    public void GetFormula_IsTheDimensionOfTheType()
    {
        var type = PhysicalQuantityType.Voltage;

        var formula = DimensionalAnalysisEngine.GetFormula(type);

        Assert.That(formula, Is.EqualTo(new DimensionalFormula(mass: 1, length: 2, time: -3, current: -1)));
    }

    [Test]
    public void GetEffectiveFormula_ScalesTheFormulaOfTheTypeByTheExponent()
    {
        var type = PhysicalQuantityType.Velocity;

        var formula = DimensionalAnalysisEngine.GetEffectiveFormula(type, 3);

        Assert.That(formula, Is.EqualTo(new DimensionalFormula(length: 3, time: -3)));
    }

    [TestCase(PhysicalQuantityType.Voltage, "V")]
    [TestCase(PhysicalQuantityType.Resistance, "Ω")]
    [TestCase(PhysicalQuantityType.Force, "N")]
    [TestCase(PhysicalQuantityType.Power, "W")]
    [TestCase(PhysicalQuantityType.Mass, "kg")]
    public void GetSymbol_IsTheSymbolOfTheSIUnit(PhysicalQuantityType type, string expected)
    {
        var symbol = DimensionalAnalysisEngine.GetSymbol(type);

        Assert.That(symbol, Is.EqualTo(expected));
    }

    [Test]
    public void Identify_OfAFormula_IsTheFirstTypeDeclaredWithIt()
    {
        var formula = new DimensionalFormula(mass: 1, length: -1, time: -2);

        var identified = DimensionalAnalysisEngine.Identify(formula);

        Assert.That(identified, Is.EqualTo(PhysicalQuantityType.Pressure));
    }

    [Test]
    public void Identify_OfAFormulaWithoutAType_IsNull()
    {
        var formula = new DimensionalFormula(mass: 7, length: 3, time: -11);

        var identified = DimensionalAnalysisEngine.Identify(formula);

        Assert.That(identified, Is.Null);
    }

    [Test]
    public void Identify_OfAFormulaThatTwoKindsShare_IsNull()
    {
        var formula = new DimensionalFormula(time: -1);

        var identified = DimensionalAnalysisEngine.Identify(formula);

        Assert.That(identified, Is.Null);
    }

    [TestCase(PhysicalQuantityType.Power)]
    [TestCase(PhysicalQuantityType.PowerPerArea)]
    [TestCase(PhysicalQuantityType.Illuminance)]
    public void Identify_OfAFormulaSharedWithTheSameOverASolidAngle_IsTheWholeQuantity(PhysicalQuantityType whole)
    {
        var formula = DimensionalAnalysisEngine.GetFormula(whole);

        var identified = DimensionalAnalysisEngine.Identify(formula);

        Assert.That(identified, Is.EqualTo(whole));
    }

    [Test]
    public void Identify_OfATypeToThePowerOne_IsTheTypeItself()
    {
        var type = PhysicalQuantityType.Stress;

        var identified = DimensionalAnalysisEngine.Identify(type, 1);

        Assert.That(identified, Is.EqualTo(PhysicalQuantityType.Stress));
    }

    [Test]
    public void Identify_OfATypeToAPower_IsTheTypeOfTheScaledFormula()
    {
        var type = PhysicalQuantityType.Length;

        var identified = DimensionalAnalysisEngine.Identify(type, 3);

        Assert.That(identified, Is.EqualTo(PhysicalQuantityType.Volume));
    }

    [Test]
    public void Identify_OfATypeToAPowerThatNoTypeHas_IsNull()
    {
        var type = PhysicalQuantityType.Power;

        var identified = DimensionalAnalysisEngine.Identify(type, 99);

        Assert.That(identified, Is.Null);
    }

    [Test]
    public void GetSiblings_IsTheOtherTypesOfTheSameDimensionInDeclarationOrder()
    {
        var type = PhysicalQuantityType.Pressure;

        var siblings = DimensionalAnalysisEngine.GetSiblings(type);

        Assert.That(siblings, Is.EqualTo(new[]
        {
            PhysicalQuantityType.Stress, PhysicalQuantityType.YoungModulus, PhysicalQuantityType.EnergyDensity,
            PhysicalQuantityType.ShearModulus, PhysicalQuantityType.BulkModulus,
        }));
    }

    [Test]
    public void GetSiblings_LeavesOutTheOtherKindsOfTheSameDimension()
    {
        var siblings = DimensionalAnalysisEngine.GetSiblings(PhysicalQuantityType.Frequency);

        Assert.That(siblings, Is.EqualTo(new[] { PhysicalQuantityType.DecayConstant, PhysicalQuantityType.RadioactiveActivity }));
    }

    [Test]
    public void GetSiblings_OfATypeAloneInItsDimension_IsEmpty()
    {
        var type = PhysicalQuantityType.Mass;

        var siblings = DimensionalAnalysisEngine.GetSiblings(type);

        Assert.That(siblings, Is.Empty);
    }

    [Test]
    public void ResolveFormula_OfTheEmptyFormula_IsDimensionless()
    {
        var formula = new DimensionalFormula();

        var resolved = DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Voltage, DimensionalOp.Divide, PhysicalQuantityType.Voltage);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Dimensionless, 1)));
    }

    [Test]
    public void ResolveFormula_OfAFormulaOfOneType_IsThatType()
    {
        var formula = new DimensionalFormula(mass: 1, length: 1, time: -2);

        var resolved = DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Mass, DimensionalOp.Multiply, PhysicalQuantityType.Acceleration);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Force, 1)));
    }

    [Test]
    public void ResolveFormula_OfASharedFormulaThatNoRuleDecides_IsTheFirstTypeDeclaredWithIt()
    {
        var formula = new DimensionalFormula(mass: 1, length: 2, time: -2);

        var resolved = DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Stress, DimensionalOp.Multiply, PhysicalQuantityType.Volume);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Energy, 1)));
    }

    [Test]
    public void ResolveFormula_OfAPowerOfATypesFormula_IsThatTypeWithTheExponent()
    {
        var formula = new DimensionalFormula(mass: 2, length: 4, time: -6);

        var resolved = DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Power, DimensionalOp.Multiply, PhysicalQuantityType.Power);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Power, 2)));
    }

    [Test]
    public void ResolveFormula_OfAPowerOfTheFormulasOfSeveralTypes_IsTheFirstTypeDeclaredWithOne()
    {
        var formula = new DimensionalFormula(time: 2);

        var resolved = DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Time, DimensionalOp.Multiply, PhysicalQuantityType.Time);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Time, 2)));
    }

    [Test]
    public void ResolveFormula_ThrowsForAFormulaThatIsNoPowerOfAType()
    {
        var formula = new DimensionalFormula(mass: 2, length: 4, time: -2);

        var resolve = () => DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.PhysicalAction, DimensionalOp.Multiply, PhysicalQuantityType.AngularMomentum);

        Assert.That(resolve, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot multiply PhysicalAction and AngularMomentum: no quantity, and no power of one, names the units kg²·m⁴·s⁻²."));
    }

    [Test]
    public void ResolveFormula_ThrowsForAFormulaThatItsOperandsDoNotGive()
    {
        var formula = new DimensionalFormula(mass: 5);

        var resolve = () => DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Length, DimensionalOp.Multiply, PhysicalQuantityType.Length);

        Assert.That(resolve, Throws.ArgumentException
            .With.Message.StartsWith("Length Multiply Length has the units m², not kg⁵.").And.Property("ParamName").EqualTo("resultFormula"));
    }

    [Test]
    public void ResolveFormula_ThrowsForAnOperationThatIsNeitherOfTheTwo()
    {
        var formula = new DimensionalFormula(length: 2);

        var resolve = () => DimensionalAnalysisEngine.ResolveFormula(formula, PhysicalQuantityType.Length, (DimensionalOp)7, PhysicalQuantityType.Length);

        Assert.That(resolve, Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("op"));
    }

    [Test]
    public void MultiplyQuantities_AddsTheScaledFormulas()
    {
        var resolved = DimensionalAnalysisEngine.MultiplyQuantities(PhysicalQuantityType.Length, 1, PhysicalQuantityType.Length, 2);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Volume, 1)));
    }

    [Test]
    public void MultiplyQuantities_ResolvesTheTypeOfTheProduct()
    {
        var resolved = DimensionalAnalysisEngine.MultiplyQuantities(PhysicalQuantityType.Mass, 1, PhysicalQuantityType.Acceleration, 1);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Force, 1)));
    }

    [Test]
    public void DivideQuantities_ResolvesTheTypeOfTheQuotient()
    {
        var resolved = DimensionalAnalysisEngine.DivideQuantities(PhysicalQuantityType.Voltage, 1, PhysicalQuantityType.Resistance, 1);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Current, 1)));
    }

    [Test]
    public void DivideQuantities_SubtractsTheScaledFormulas()
    {
        var resolved = DimensionalAnalysisEngine.DivideQuantities(PhysicalQuantityType.Power, 99, PhysicalQuantityType.Power, 98);

        Assert.That(resolved, Is.EqualTo((PhysicalQuantityType.Power, 1)));
    }

    [TestCase(PhysicalQuantityType.Pressure, 1, PhysicalQuantityType.Stress)]
    [TestCase(PhysicalQuantityType.Work, 1, PhysicalQuantityType.Torque)]
    [TestCase(PhysicalQuantityType.Length, 2, PhysicalQuantityType.Area)]
    public void CanReinterpretAs_IsTrueForTheSameDimension(PhysicalQuantityType source, int exponent, PhysicalQuantityType target)
    {
        var possible = DimensionalAnalysisEngine.CanReinterpretAs(source, exponent, target);

        Assert.That(possible, Is.True);
    }

    [Test]
    public void CanReinterpretAs_IsTrueForAPowerOfTheTarget()
    {
        var possible = DimensionalAnalysisEngine.CanReinterpretAs(PhysicalQuantityType.Area, 1, PhysicalQuantityType.Length);

        Assert.That(possible, Is.True);
    }

    [Test]
    public void CanReinterpretAs_IsFalseForAnotherDimension()
    {
        var possible = DimensionalAnalysisEngine.CanReinterpretAs(PhysicalQuantityType.Voltage, 1, PhysicalQuantityType.Force);

        Assert.That(possible, Is.False);
    }

    [Test]
    public void CanReinterpretAs_IsFalseForADimensionlessSource()
    {
        var possible = DimensionalAnalysisEngine.CanReinterpretAs(PhysicalQuantityType.Ratio, 1, PhysicalQuantityType.Length);

        Assert.That(possible, Is.False);
    }

    private const PhysicalQuantityType NoQuantity = (PhysicalQuantityType)999;

    private static readonly TestCaseData[] MembersGivenATypeThatIsNoQuantity =
    {
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.GetFormula(NoQuantity))).SetArgDisplayNames("GetFormula"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.GetEffectiveFormula(NoQuantity, 2))).SetArgDisplayNames("GetEffectiveFormula"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.GetSymbol(NoQuantity))).SetArgDisplayNames("GetSymbol"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.Identify(NoQuantity, 1))).SetArgDisplayNames("Identify"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.GetSiblings(NoQuantity))).SetArgDisplayNames("GetSiblings"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.MultiplyQuantities(NoQuantity, 1, PhysicalQuantityType.Length, 1))).SetArgDisplayNames("MultiplyQuantities, left"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.MultiplyQuantities(PhysicalQuantityType.Length, 1, NoQuantity, 1))).SetArgDisplayNames("MultiplyQuantities, right"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.DivideQuantities(NoQuantity, 1, PhysicalQuantityType.Length, 1))).SetArgDisplayNames("DivideQuantities, left"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.DivideQuantities(PhysicalQuantityType.Length, 1, NoQuantity, 1))).SetArgDisplayNames("DivideQuantities, right"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.ResolveFormula(default, NoQuantity, DimensionalOp.Multiply, PhysicalQuantityType.Length))).SetArgDisplayNames("ResolveFormula, left"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.ResolveFormula(default, PhysicalQuantityType.Length, DimensionalOp.Multiply, NoQuantity))).SetArgDisplayNames("ResolveFormula, right"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.CanReinterpretAs(NoQuantity, 1, PhysicalQuantityType.Length))).SetArgDisplayNames("CanReinterpretAs, source"),
        new TestCaseData((Action)(() => DimensionalAnalysisEngine.CanReinterpretAs(PhysicalQuantityType.Length, 1, NoQuantity))).SetArgDisplayNames("CanReinterpretAs, target"),
        new TestCaseData((Action)(() => new PhysicalQuantity(1, PhysicalQuantityType.Length).As(NoQuantity))).SetArgDisplayNames("PhysicalQuantity.As"),
    };

    [TestCaseSource(nameof(MembersGivenATypeThatIsNoQuantity))]
    public void EveryMember_ThrowsForATypeThatIsNotAQuantity(Action call)
    {
        Assert.That(call, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase(PhysicalQuantityType.Frequency, PhysicalQuantityType.AngularVelocity)]
    [TestCase(PhysicalQuantityType.Frequency, PhysicalQuantityType.Time)]
    [TestCase(PhysicalQuantityType.Angle, PhysicalQuantityType.Dimensionless)]
    public void CanReinterpretAs_IsFalseWhereAsThrows(PhysicalQuantityType source, PhysicalQuantityType target)
    {
        var relabel = () => new PhysicalQuantity(1, source).As(target);

        var possible = DimensionalAnalysisEngine.CanReinterpretAs(source, 1, target);

        Assert.Multiple(() =>
        {
            Assert.That(relabel, Throws.TypeOf<InvalidOperationException>());
            Assert.That(possible, Is.False);
        });
    }
}
