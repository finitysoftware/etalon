using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SecondMomentOfAreaTests
{
    [Test]
    public void SIUnit_IsTheMeterToTheFourth()
    {
        var secondMomentOfArea = SecondMomentOfArea.FromMetersToTheFourth(5);

        Assert.Multiple(() =>
        {
            Assert.That(secondMomentOfArea.Value, Is.EqualTo(5.0));
            Assert.That(secondMomentOfArea.UnitSymbol, Is.EqualTo("m⁴"));
            Assert.That(SecondMomentOfArea.Symbol, Is.EqualTo("m⁴"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterToTheFourth()
    {
        var secondMomentOfArea = SecondMomentOfArea.FromMetersToTheFourth(1);

        Assert.That(secondMomentOfArea.BaseFormula, Is.EqualTo("m⁴"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(SecondMomentOfArea).GetMethod("FromKilometersToTheFourth");
        var unprefixed = typeof(SecondMomentOfArea).GetMethod("FromMetersToTheFourth");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void CentimeterToTheFourth_IsAHundredMillionthOfAMeterToTheFourth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SecondMomentOfArea.FromCentimetersToTheFourth(1).MetersToTheFourth, Is.EqualTo(1e-8));
            Assert.That(SecondMomentOfArea.FromMetersToTheFourth(1).CentimetersToTheFourth, Is.EqualTo(1e8));
            Assert.That(SecondMomentOfArea.Parse("1 cm⁴", CultureInfo.InvariantCulture).MetersToTheFourth, Is.EqualTo(1e-8));
        });
    }

    [Test]
    public void MillimeterToTheFourth_IsAMillionMillionthOfAMeterToTheFourth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SecondMomentOfArea.FromMillimetersToTheFourth(1).MetersToTheFourth, Is.EqualTo(1e-12));
            Assert.That(SecondMomentOfArea.FromMetersToTheFourth(1).MillimetersToTheFourth, Is.EqualTo(1e12));
            Assert.That(SecondMomentOfArea.Parse("1 mm⁴", CultureInfo.InvariantCulture).MetersToTheFourth, Is.EqualTo(1e-12));
        });
    }

    [Test]
    public void SecondMomentOfArea_IsSectionModulusTimesLength()
    {
        var sectionModulus = SectionModulus.FromCubicMeters(2);
        var length = Length.FromMeters(5);

        SecondMomentOfArea secondMomentOfArea = sectionModulus * length;
        SecondMomentOfArea reversed = length * sectionModulus;

        Assert.Multiple(() =>
        {
            Assert.That(secondMomentOfArea.MetersToTheFourth, Is.EqualTo(10.0));
            Assert.That(reversed.MetersToTheFourth, Is.EqualTo(10.0));
        });
    }
}
