using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class JerkTests
{
    [Test]
    public void SIUnit_IsTheMeterPerSecondCubed()
    {
        var jerk = Jerk.FromMetersPerSecondCubed(5);

        Assert.Multiple(() =>
        {
            Assert.That(jerk.Value, Is.EqualTo(5.0));
            Assert.That(jerk.UnitSymbol, Is.EqualTo("m/s³"));
            Assert.That(Jerk.Symbol, Is.EqualTo("m/s³"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterPerSecondCubed()
    {
        var jerk = Jerk.FromMetersPerSecondCubed(1);

        Assert.That(jerk.BaseFormula, Is.EqualTo("m·s⁻³"));
    }

    [Test]
    public void Jerk_IsAccelerationOverTime()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var time = Time.FromSeconds(5);

        Jerk jerk = acceleration / time;

        Assert.That(jerk.MetersPerSecondCubed, Is.EqualTo(2.0));
    }
}
