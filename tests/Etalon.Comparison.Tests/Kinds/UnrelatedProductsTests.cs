using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>Products whose units match a quantity while no physical relation gives that quantity.</summary>
[TestFixture]
public class UnrelatedProductsTests
{
    [Test]
    public void LengthTimesSpeed_IsAKinematicViscosityInUnitsNet_AndNoOperatorInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Un.Length), typeof(Un.Speed)), Is.EqualTo(typeof(Un.KinematicViscosity)));
            Assert.That(Operators.Product(typeof(Length), typeof(Velocity)), Is.Null);
        });
    }

    [Test]
    public void ForcePerLengthTimesArea_IsATorqueInUnitsNet_AndTheWorkThatGrowsASurfaceInEtalon()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Un.ForcePerLength), typeof(Un.Area)), Is.EqualTo(typeof(Un.Torque)));
            // W = γ·ΔA, stated in Etalon's relations.
            Assert.That(Operators.Product(typeof(ForcePerLength), typeof(Area)), Is.EqualTo(typeof(Energy)));
        });
    }

    [Test]
    public void AccelerationTimesDynamicViscosity_IsNoOperatorInEither()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Acceleration), typeof(DynamicViscosity)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.Acceleration), typeof(Un.DynamicViscosity)), Is.Null);
        });
    }

    [Test]
    public void SpeedTimesSpeed_IsASpecificEnergyInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Velocity), typeof(Velocity)), Is.EqualTo(typeof(SpecificEnergy)));
            Assert.That(Operators.Product(typeof(Un.Speed), typeof(Un.Speed)), Is.EqualTo(typeof(Un.SpecificEnergy)));
        });
    }

    [Test]
    public void MassTimesSpeed_IsAMomentumInEtalon_AndNoOperatorInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Mass), typeof(Velocity)), Is.EqualTo(typeof(Momentum)));
            Assert.That(Operators.Product(typeof(Un.Mass), typeof(Un.Speed)), Is.Null);
        });
    }

    [Test]
    public void EtalonsRuntimeLayer_NamesLengthTimesVelocityAKinematicViscosityByItsUnits_AsPlanMdStatesAmongTheKnownLimits()
    {
        var product = new PhysicalQuantity(2, PhysicalQuantityType.Length) * new PhysicalQuantity(3, PhysicalQuantityType.Velocity);

        Assert.That(product.Type, Is.EqualTo(PhysicalQuantityType.KinematicViscosity));
    }

    [Test]
    public void OperatorsBetweenQuantities_Etalon1011_UnitsNet209()
    {
        var etalon = Operators.BetweenQuantities(UnitConversion.QuantityTypes);
        var unitsNet = Operators.BetweenQuantities(Un.Quantity.Infos.Select(info => info.ValueType));

        Assert.Multiple(() =>
        {
            Assert.That(etalon, Has.Count.EqualTo(1011));
            Assert.That(unitsNet, Has.Count.EqualTo(209));
        });
    }
}
