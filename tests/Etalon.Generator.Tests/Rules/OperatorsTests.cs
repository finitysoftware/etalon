using Etalon.Generator.SourceGenerator;

namespace Etalon.Generator.Tests.Rules;

[TestFixture]
public class OperatorsTests
{
    [Test]
    public void Reciprocal_IsWhatANumberOverTheQuantityIs()
    {
        var reciprocals = new[] { (QType.Frequency, QType.Time) };

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Reciprocal(QType.Frequency, reciprocals), Is.EqualTo(QType.Time));
            Assert.That(Operators.Reciprocal(QType.Mass, reciprocals), Is.Null);
        });
    }

    [Test]
    public void Reciprocal_IsNotStatedTheOtherWayRound()
    {
        var reciprocals = new[] { (QType.Frequency, QType.Time) };

        Assert.That(Operators.Reciprocal(QType.Time, reciprocals), Is.Null);
    }

    [Test]
    public void Reciprocal_ThrowsForAQuantityStatedTwice()
    {
        var reciprocals = new[] { (QType.Frequency, QType.Time), (QType.Frequency, QType.Wavenumber) };

        Assert.That(
            () => Operators.Reciprocal(QType.Frequency, reciprocals),
            Throws.InvalidOperationException.With.Message.Contains("One over Frequency is stated twice, as Time and as Wavenumber"));
    }

    [Test]
    public void Reciprocal_ThrowsForAPairThatIsNotOneOverTheOther()
    {
        var reciprocals = new[] { (QType.Time, QType.Length) };

        Assert.That(
            () => Operators.Reciprocal(QType.Time, reciprocals),
            Throws.InvalidOperationException.With.Message.Contains("Time and Length are not one over the other"));
    }
}
