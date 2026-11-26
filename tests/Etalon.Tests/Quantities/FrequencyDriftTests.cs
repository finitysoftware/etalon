using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class FrequencyDriftTests
{
    [Test]
    public void SIUnit_IsTheHertzPerSecond()
    {
        var frequencyDrift = FrequencyDrift.FromHertzPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(frequencyDrift.Value, Is.EqualTo(5.0));
            Assert.That(frequencyDrift.UnitSymbol, Is.EqualTo("Hz/s"));
            Assert.That(FrequencyDrift.Symbol, Is.EqualTo("Hz/s"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecondSquared()
    {
        var frequencyDrift = FrequencyDrift.FromHertzPerSecond(1);

        Assert.That(frequencyDrift.BaseFormula, Is.EqualTo("s⁻²"));
    }

    [Test]
    public void FrequencyDrift_IsFrequencyOverTime()
    {
        var frequency = Frequency.FromHertz(10);
        var time = Time.FromSeconds(5);

        FrequencyDrift frequencyDrift = frequency / time;

        Assert.That(frequencyDrift.HertzPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void ToAngularAcceleration_MultipliesByTwoPi()
    {
        var frequencyDrift = FrequencyDrift.FromHertzPerSecond(1);

        AngularAcceleration angularAcceleration = frequencyDrift.ToAngularAcceleration();

        Assert.That(angularAcceleration.RadiansPerSecondSquared, Is.EqualTo(6.283185307179586).Within(1e-12));
    }

    [TestCase(typeof(FrequencyDrift), "AsAngularAcceleration", typeof(FrequencyDrift), "ToAngularAcceleration")]
    [TestCase(typeof(AngularAcceleration), "AsFrequencyDrift", typeof(AngularAcceleration), "ToFrequencyDrift")]
    public void FrequencyDrift_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
