using Etalon.Quantities;
using Etalon.WpfDemo.Models.Runtime;

namespace Etalon.WpfDemo.Tests.Models;

[TestFixture]
[SetCulture("")]
public class RuntimeCalculationTests
{
    private static RuntimeCalculation Calculation(
        PhysicalQuantityType left, double leftValue, Operator @operator, PhysicalQuantityType right, double rightValue)
    {
        var calculation = new RuntimeCalculation { Operator = @operator };
        (calculation.Left.Type, calculation.Left.Value) = (left, leftValue);
        (calculation.Right.Type, calculation.Right.Value) = (right, rightValue);
        return calculation;
    }

    [Test]
    public void Product_IsNamedByTheFormulaThatGivesIt()
    {
        var calculation = Calculation(PhysicalQuantityType.Voltage, 12, Operator.Multiply, PhysicalQuantityType.Current, 2);

        Assert.That(
            (calculation.Outcome.Text, calculation.Outcome.Type, calculation.Outcome.Units, calculation.Outcome.Refusal),
            Is.EqualTo(("24 W", "Power", "kg·m²·s⁻³", "")));
    }

    [Test]
    public void Quotient_WithTheUnitsOfTwoKinds_IsAPowerOfATime()
    {
        var calculation = Calculation(PhysicalQuantityType.Pressure, 10, Operator.Divide, PhysicalQuantityType.DynamicViscosity, 5);

        Assert.That((calculation.Outcome.Text, calculation.Outcome.Type), Is.EqualTo(("2 s⁻¹", "Time^-1")));
    }

    [Test]
    public void SumAndDifference_KeepTheTypeOfTheFirstOperand()
    {
        var sum = Calculation(PhysicalQuantityType.Pressure, 100, Operator.Add, PhysicalQuantityType.Stress, 200);
        var difference = Calculation(PhysicalQuantityType.Length, 10, Operator.Subtract, PhysicalQuantityType.Length, 4);

        Assert.That((sum.Outcome.Text, sum.Outcome.Type, difference.Outcome.Text), Is.EqualTo(("300 Pa", "Pressure", "6 m")));
    }

    [Test]
    public void Refusal_IsTheMessageOfTheLibraryInPlaceOfAResult()
    {
        var calculation = Calculation(PhysicalQuantityType.Torque, 2, Operator.Multiply, PhysicalQuantityType.Frequency, 50);

        Assert.That(
            (calculation.Outcome.HasResult, calculation.Outcome.IsRefused, calculation.Outcome.Text, calculation.Outcome.Refusal),
            Is.EqualTo((false, true, "", "Cannot multiply Torque and Frequency: the formula is stated for AngularVelocity, " +
                                                     "and a Frequency is not the same number. Convert it first.")));
    }

    [Test]
    public void Exponent_MakesAnOperandAPower()
    {
        var calculation = Calculation(PhysicalQuantityType.Length, 6, Operator.Multiply, PhysicalQuantityType.Time, 2);

        calculation.Right.Exponent = -1;

        Assert.That((calculation.Outcome.Text, calculation.Outcome.Type, calculation.Outcome.HasResult, calculation.Outcome.IsRefused), Is.EqualTo(("12 m/s", "Velocity", true, false)));
    }

    [Test]
    public void Operand_SaysThatTheOutcomeChanged()
    {
        var calculation = new RuntimeCalculation();
        var changed = Changes.Of(calculation);

        calculation.Left.Type = PhysicalQuantityType.Stress;

        Assert.That(changed, Is.EqualTo(new[] { nameof(calculation.Outcome) }));
    }

    [Test]
    public void Show_SetsTheOperandsAndTheOperatorOfAnExample()
    {
        var calculation = new RuntimeCalculation();
        calculation.Right.Exponent = 3;
        var example = RuntimeExamples.All.Single(candidate => candidate.Title == "Torque ÷ Time");

        calculation.Show(example);

        Assert.That(
            (calculation.Left.Quantity, calculation.Operator, calculation.Right.Quantity, calculation.Outcome.IsRefused),
            Is.EqualTo((new PhysicalQuantity(2, PhysicalQuantityType.Torque), Operator.Divide, new PhysicalQuantity(0.02, PhysicalQuantityType.Time), true)));
    }

    [Test]
    public void Types_AreEveryRuntimeTypeInAlphabeticalOrder()
    {
        Assert.Multiple(() =>
        {
            Assert.That(RuntimeCalculation.Types, Is.EquivalentTo(Enum.GetValues<PhysicalQuantityType>()));
            Assert.That(RuntimeCalculation.Types.Select(type => type.ToString()), Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
        });
    }
}
