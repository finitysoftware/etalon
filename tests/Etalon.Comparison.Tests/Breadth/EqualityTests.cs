using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Breadth;

/// <summary>
/// When two quantities of one type are the same. UnitsNet marks its typed <c>Equals</c> and <c>==</c> obsolete and
/// points to the overload with a tolerance; the tests here call <c>Equals(object)</c>, which is not marked.
/// </summary>
[TestFixture]
public class EqualityTests
{
    [Test]
    public void OneMeterAndOneHundredCentimeters_AreEqualInEtalon_AndNotEqualInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMeters(1).Equals(Length.FromCentimeters(100)), Is.True);
            Assert.That(Length.FromMeters(1) == Length.FromCentimeters(100), Is.True);
            Assert.That(Un.Length.FromMeters(1).Equals((object)Un.Length.FromCentimeters(100)), Is.False);
        });
    }

    [Test]
    public void UnitsNet_ComparesOneMeterAndOneHundredCentimetersAsEqual_WhileEqualsSaysTheyAreNot()
    {
        var meter = Un.Length.FromMeters(1);
        var centimeters = Un.Length.FromCentimeters(100);

        Assert.Multiple(() =>
        {
            Assert.That(meter.CompareTo(centimeters), Is.Zero);
            Assert.That(meter.Equals((object)centimeters), Is.False);
        });
    }

    [Test]
    public void UnitsNet_MarksExactEqualityObsolete_EtalonKeepsItBesideATolerantComparison()
    {
        var typedEquals = typeof(Un.Length).GetMethod(nameof(Equals), [typeof(Un.Length)]);
        var equalityOperator = typeof(Un.Length).GetMethod("op_Equality", [typeof(Un.Length), typeof(Un.Length)]);

        Assert.Multiple(() =>
        {
            Assert.That(typedEquals!.IsDefined(typeof(ObsoleteAttribute), false), Is.True);
            Assert.That(equalityOperator!.IsDefined(typeof(ObsoleteAttribute), false), Is.True);
            Assert.That(typeof(Length).GetMethod("op_Equality", [typeof(Length), typeof(Length)])!.IsDefined(typeof(ObsoleteAttribute), false), Is.False);
        });
    }

    [Test]
    public void ATolerance_IsAQuantityInUnitsNet_AndARelativeNumberInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Length.FromFeet(1).Equals(Un.Length.FromInches(12), Un.Length.FromNanometers(1)), Is.True);
            Assert.That(Length.FromFeet(1).ApproximatelyEquals(Length.FromInches(12), 1e-12), Is.True);
        });
    }

    [Test]
    public void OneFootAndTwelveInches_AreNotExactlyEqualInEtalon()
    {
        Assert.That(Length.FromFeet(1).Equals(Length.FromInches(12)), Is.False);
    }
}
