using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SectionModulusTests
{
    [Test]
    public void SIUnit_IsTheCubicMeter()
    {
        var sectionModulus = SectionModulus.FromCubicMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(sectionModulus.Value, Is.EqualTo(5.0));
            Assert.That(sectionModulus.UnitSymbol, Is.EqualTo("m³"));
            Assert.That(SectionModulus.Symbol, Is.EqualTo("m³"));
        });
    }

    [Test]
    public void BaseFormula_IsMeterCubed()
    {
        var sectionModulus = SectionModulus.FromCubicMeters(1);

        Assert.That(sectionModulus.BaseFormula, Is.EqualTo("m³"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(SectionModulus).GetMethod("FromKilocubicMeters");
        var unprefixed = typeof(SectionModulus).GetMethod("FromCubicMeters");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void CubicCentimeter_IsAMillionthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SectionModulus.FromCubicCentimeters(1).CubicMeters, Is.EqualTo(1e-6));
            Assert.That(SectionModulus.FromCubicMeters(1).CubicCentimeters, Is.EqualTo(1e6));
            Assert.That(SectionModulus.Parse("1 cm³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1e-6));
        });
    }

    [Test]
    public void CubicMillimeter_IsABillionthOfACubicMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(SectionModulus.FromCubicMillimeters(1).CubicMeters, Is.EqualTo(1e-9));
            Assert.That(SectionModulus.FromCubicMeters(1).CubicMillimeters, Is.EqualTo(1e9));
            Assert.That(SectionModulus.Parse("1 mm³", CultureInfo.InvariantCulture).CubicMeters, Is.EqualTo(1e-9));
        });
    }

    [Test]
    public void AsVolume_KeepsTheValue()
    {
        var sectionModulus = SectionModulus.FromCubicMeters(5);

        Volume volume = sectionModulus.AsVolume();

        Assert.That(volume.CubicMeters, Is.EqualTo(5.0));
    }

    [Test]
    public void SectionModulus_IsSecondMomentOfAreaOverLength()
    {
        var secondMomentOfArea = SecondMomentOfArea.FromMetersToTheFourth(10);
        var length = Length.FromMeters(5);

        SectionModulus sectionModulus = secondMomentOfArea / length;

        Assert.That(sectionModulus.CubicMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void SectionModulus_IsTorqueOverStress()
    {
        var torque = Torque.FromNewtonMeters(10);
        var stress = Stress.FromPascals(5);

        SectionModulus sectionModulus = torque / stress;

        Assert.That(sectionModulus.CubicMeters, Is.EqualTo(2.0));
    }
}
