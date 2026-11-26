using Etalon.Generator.SourceGenerator;

namespace Etalon.Generator.Tests.Formulas;

[TestFixture]
public class NamedFormulasTests
{
    [Test]
    public void Checked_ReturnsAFormulaWhoseUnitsMatch()
    {
        var formula = new Formula(QType.Energy, "Kinetic", 0.5, ("mass", QType.Mass, 1), ("velocity", QType.Velocity, 2));

        Assert.That(NamedFormulas.Checked(formula), Is.SameAs(formula));
    }

    [Test]
    public void Checked_CountsTheUnitsOfTheConstantOfAFormula()
    {
        var gasConstant = new Constant("MolarGasConstant", QType.MolarEntropy, 8.314, "");
        var formula = new Formula(
            QType.Pressure, "OfIdealGas", 1,
            ("amount", QType.AmountOfSubstance, 1), ("temperature", QType.Temperature, 1), ("volume", QType.Volume, -1))
        {
            Constant = gasConstant,
        };

        Assert.That(NamedFormulas.Checked(formula), Is.SameAs(formula));
    }

    [Test]
    public void Checked_CountsAConstantThatDivides()
    {
        var permittivity = new Constant("VacuumPermittivity", QType.Permittivity, 8.854e-12, "");
        var formula = new Formula(
            QType.Force, "BetweenCharges", 1,
            ("charge", QType.Charge, 1), ("otherCharge", QType.Charge, 1), ("distance", QType.Length, -2))
        {
            Constant = permittivity,
            ConstantPower = -1,
        };

        Assert.That(NamedFormulas.Checked(formula), Is.SameAs(formula));
    }

    [Test]
    public void Checked_CountsAConstantWhoseUnitsNoQuantityHas()
    {
        var gravitation = new Constant(
            "GravitationalConstant", new DimensionalFormula(mass: -1, length: 3, time: -2), 6.674e-11, "");
        var formula = new Formula(
            QType.Force, "OfGravity", 1,
            ("mass", QType.Mass, 1), ("otherMass", QType.Mass, 1), ("distance", QType.Length, -2))
        {
            Constant = gravitation,
        };

        Assert.That(NamedFormulas.Checked(formula), Is.SameAs(formula));
    }

    [Test]
    public void Checked_ReturnsAFormulaForANumberWhoseUnitsCancel()
    {
        var formula = new Formula(
            QType.Dimensionless, "Reynolds", 1,
            ("density", QType.Density, 1), ("velocity", QType.Velocity, 1), ("length", QType.Length, 1),
            ("dynamicViscosity", QType.DynamicViscosity, -1));

        Assert.That(NamedFormulas.Checked(formula), Is.SameAs(formula));
    }

    [Test]
    public void Checked_ThrowsForANumberWhoseUnitsDoNotCancel()
    {
        var formula = new Formula(
            QType.Dimensionless, "Reynolds", 1,
            ("density", QType.Density, 1), ("velocity", QType.Velocity, 1), ("dynamicViscosity", QType.DynamicViscosity, -1));

        Assert.That(
            () => NamedFormulas.Checked(formula),
            Throws.InvalidOperationException.With.Message.Contains("Dimensionless.Reynolds does not hold"));
    }

    [TestCase(0.0, "0")]
    [TestCase(double.NaN, "NaN")]
    [TestCase(double.NegativeInfinity, "-Infinity")]
    public void Checked_ThrowsForAFactorThatIsZeroOrNoNumber(double factor, string written)
    {
        var formula = new Formula(QType.Energy, "Kinetic", factor, ("mass", QType.Mass, 1), ("velocity", QType.Velocity, 2));

        Assert.That(
            () => NamedFormulas.Checked(formula),
            Throws.InvalidOperationException.With.Message.EqualTo(
                $"Energy.Kinetic has the factor {written}, which computes nothing."));
    }

    [Test]
    public void Checked_ThrowsForAFormulaWhoseUnitsDoNotMatch()
    {
        var formula = new Formula(QType.Energy, "Kinetic", 0.5, ("mass", QType.Mass, 1), ("velocity", QType.Velocity, 1));

        Assert.That(
            () => NamedFormulas.Checked(formula),
            Throws.InvalidOperationException.With.Message.Contains("Energy.Kinetic does not hold"));
    }
}
