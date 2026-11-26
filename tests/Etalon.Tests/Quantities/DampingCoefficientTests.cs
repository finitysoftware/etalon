using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DampingCoefficientTests
{
    [Test]
    public void SIUnit_IsTheNewtonSecondPerMeter()
    {
        var dampingCoefficient = DampingCoefficient.FromNewtonSecondsPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(dampingCoefficient.Value, Is.EqualTo(5.0));
            Assert.That(dampingCoefficient.UnitSymbol, Is.EqualTo("N·s/m"));
            Assert.That(DampingCoefficient.Symbol, Is.EqualTo("N·s/m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecond()
    {
        var dampingCoefficient = DampingCoefficient.FromNewtonSecondsPerMeter(1);

        Assert.That(dampingCoefficient.BaseFormula, Is.EqualTo("kg·s⁻¹"));
    }

    [Test]
    public void DampingCoefficient_IsForceOverVelocity()
    {
        var force = Force.FromNewtons(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        DampingCoefficient dampingCoefficient = force / velocity;

        Assert.That(dampingCoefficient.NewtonSecondsPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void AsMassFlowRate_KeepsTheValue()
    {
        var dampingCoefficient = DampingCoefficient.FromNewtonSecondsPerMeter(5);

        MassFlowRate massFlowRate = dampingCoefficient.AsMassFlowRate();

        Assert.That(massFlowRate.KilogramsPerSecond, Is.EqualTo(5.0));
    }
}
