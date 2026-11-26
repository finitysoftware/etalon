using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityConstructionTests
{
    [TestCase(-1)]
    [TestCase(9999)]
    public void Constructor_ThrowsForATypeThatIsNotAQuantity(int number)
    {
        var construct = () => new PhysicalQuantity(1, (PhysicalQuantityType)number);

        Assert.That(construct, Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("type"));
    }

    [Test]
    public void Constructor_ThrowsForTheNumberAfterTheLastQuantity()
    {
        var afterTheLast = Enum.GetValues<PhysicalQuantityType>().Max() + 1;

        var construct = () => new PhysicalQuantity(1, afterTheLast);

        Assert.That(construct, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void Constructor_ThrowsForAnExponentThatTakesTheFormulaOutOfTheRangeOfAnInt()
    {
        var construct = () => new PhysicalQuantity(1, PhysicalQuantityType.Area, int.MaxValue);

        Assert.That(construct, Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void Constructor_ThrowsForTheExponentZero()
    {
        var construct = () => new PhysicalQuantity(1, PhysicalQuantityType.Length, exponent: 0);

        Assert.That(construct, Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("exponent"));
    }

    [Test]
    public void Constructor_StoresTheValue()
    {
        var quantity = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);

        var value = quantity.Value;

        Assert.That(value, Is.EqualTo(12.0));
    }

    [Test]
    public void Constructor_StoresTheType()
    {
        var quantity = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);

        var type = quantity.Type;

        Assert.That(type, Is.EqualTo(PhysicalQuantityType.Voltage));
    }

    [Test]
    public void Constructor_DefaultsTheExponentToOne()
    {
        var quantity = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);

        var exponent = quantity.Exponent;

        Assert.That(exponent, Is.EqualTo(1));
    }

    [Test]
    public void Constructor_StoresTheExponent()
    {
        var quantity = new PhysicalQuantity(4, PhysicalQuantityType.Power, exponent: 99);

        var exponent = quantity.Exponent;

        Assert.That(exponent, Is.EqualTo(99));
    }

    [Test]
    public void EffectiveFormula_OfExponentOne_IsTheFormulaOfTheType()
    {
        var force = new PhysicalQuantity(5, PhysicalQuantityType.Force);

        var formula = force.EffectiveFormula;

        Assert.That(formula, Is.EqualTo(new DimensionalFormula(mass: 1, length: 1, time: -2)));
    }

    [Test]
    public void EffectiveFormula_ScalesTheFormulaOfTheTypeByTheExponent()
    {
        var squaredVelocity = new PhysicalQuantity(25, PhysicalQuantityType.Velocity, exponent: 2);

        var formula = squaredVelocity.EffectiveFormula;

        Assert.That(formula, Is.EqualTo(new DimensionalFormula(length: 2, time: -2)));
    }

    [Test]
    public void BaseFormula_IsTheEffectiveFormulaInSIBaseUnits()
    {
        var voltage = new PhysicalQuantity(12, PhysicalQuantityType.Voltage);

        var baseFormula = voltage.BaseFormula;

        Assert.That(baseFormula, Is.EqualTo("kg·m²·s⁻³·A⁻¹"));
    }
}
