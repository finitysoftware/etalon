using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>
/// Quantities that share their units and are different quantities: a stress and a Young modulus, a wavelength and a
/// length, a period and a time, a heat and a work. UnitsNet gives each pair one type, Etalon two.
/// </summary>
[TestFixture]
public class SharedUnitsTests
{
    [Test]
    public void StressAndYoungModulus_AreNotAddedInEtalon_AndAreOnePressureInUnitsNet()
    {
        var sum = Un.Pressure.FromMegapascals(200) + Un.Pressure.FromGigapascals(210);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Stress), typeof(YoungModulus)), Is.Null);
            Assert.That(Operators.Sum(typeof(Stress), typeof(Pressure)), Is.Null);
            Assert.That(sum.Megapascals, Is.EqualTo(210200.0));
        });
    }

    [Test]
    public void StressAndYoungModulus_AreNotComparedInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Converts(typeof(Stress), typeof(YoungModulus)), Is.False);
            Assert.That(typeof(Stress).GetMethod("op_LessThan", [typeof(Stress), typeof(YoungModulus)]), Is.Null);
            Assert.That(typeof(Stress).GetMethod("op_Equality", [typeof(Stress), typeof(YoungModulus)]), Is.Null);
        });
    }

    [Test]
    public void YoungModulusTimesStrain_IsAStressInEtalon_AndAPressureInUnitsNet()
    {
        Stress etalon = YoungModulus.FromGigapascals(200) * Ratio.FromDecimalFractions(0.001);
        var unitsNet = Un.Pressure.FromGigapascals(200) * Un.Ratio.FromDecimalFractions(0.001).DecimalFractions;

        Assert.Multiple(() =>
        {
            Assert.That(etalon.Megapascals, Is.EqualTo(200.0).Within(1e-9));
            Assert.That(unitsNet.Megapascals, Is.EqualTo(200.0).Within(1e-9));
            Assert.That(Operators.Product(typeof(Un.Pressure), typeof(Un.Ratio)), Is.Null);
        });
    }

    [Test]
    public void WavelengthAndPeriod_AreTypesInEtalon_AndALengthAndADurationInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Wavelength), typeof(Length)), Is.Null);
            Assert.That(Operators.Sum(typeof(Period), typeof(Time)), Is.Null);
            Assert.That(Operators.Quotient(typeof(double), typeof(Period)), Is.EqualTo(typeof(Frequency)));
            Assert.That(Operators.Quotient(typeof(double), typeof(Time)), Is.Null);

            Assert.That(Un.Quantity.Infos.Select(info => info.Name), Has.None.EqualTo("Wavelength").And.None.EqualTo("Period"));
            Assert.That(Operators.Quotient(typeof(double), typeof(Un.Duration)), Is.Null);
        });
    }

    [Test]
    public void HeatAndWork_AreNotAddedInEtalonWithoutARelabelling_AndAreOneEnergyInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Heat), typeof(Work)), Is.Null);
            Assert.That((Heat.FromJoules(3).AsEnergy() + Work.FromJoules(2).AsEnergy()).Joules, Is.EqualTo(5.0));
            Assert.That(Un.Quantity.Infos.Select(info => info.Name), Has.None.EqualTo("Heat").And.None.EqualTo("Work"));
        });
    }

    [Test]
    public void EtalonsRuntimeLayer_AddsSiblings_AndRefusesKinds()
    {
        var siblings = new PhysicalQuantity(100, PhysicalQuantityType.Pressure) + new PhysicalQuantity(200, PhysicalQuantityType.Stress);
        var kinds = () => new PhysicalQuantity(1, PhysicalQuantityType.Frequency) + new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity);
        var compareKinds = () => new PhysicalQuantity(1, PhysicalQuantityType.Frequency).CompareTo(new PhysicalQuantity(1, PhysicalQuantityType.AngularVelocity));

        Assert.Multiple(() =>
        {
            Assert.That(siblings.Value, Is.EqualTo(300.0));
            Assert.That(kinds, Throws.InvalidOperationException);
            Assert.That(compareKinds, Throws.InvalidOperationException);
        });
    }

    [Test]
    public void UnitsNet_RefusesToCompareTwoQuantityTypesAtRuntime()
    {
        var compare = () => ((IComparable)Un.Length.FromMeters(1)).CompareTo(Un.Duration.FromSeconds(1));

        Assert.Multiple(() =>
        {
            Assert.That(compare, Throws.ArgumentException);
            Assert.That(Un.Length.FromMeters(1).Equals((object)Un.Duration.FromSeconds(1)), Is.False);
        });
    }
}
