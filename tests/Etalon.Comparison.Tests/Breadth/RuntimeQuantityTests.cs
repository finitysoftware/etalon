using System.Globalization;
using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Breadth;

/// <summary>Quantities whose type is known only when the program runs.</summary>
[TestFixture]
public class RuntimeQuantityTests
{
    [Test]
    public void AQuantityByTheNameOfItsUnit_IsMadeInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(UnitConversion.GetUnits(typeof(Length)).Single(unit => unit.Name == "Kilometers").From(3).Value, Is.EqualTo(3000.0));
            Assert.That(Un.Quantity.From(3, Un.Units.LengthUnit.Kilometer).As(Un.Units.LengthUnit.Meter), Is.EqualTo(3000.0));
            Assert.That(Un.UnitConverter.ConvertByName(1, "Length", "Mile", "Foot"), Is.EqualTo(5280.0));
        });
    }

    [Test]
    public void AText_IsParsedAsAQuantityOfAGivenTypeInBoth_AndByItsSymbolAloneInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(UnitConversion.TryParse(typeof(Length), "3 km", CultureInfo.InvariantCulture, out var etalon), Is.True);
            Assert.That(etalon!.Value, Is.EqualTo(3000.0));
            Assert.That(Un.Quantity.Parse(CultureInfo.InvariantCulture, typeof(Un.Length), "3 km").As(Un.Units.LengthUnit.Meter), Is.EqualTo(3000.0));
            Assert.That(Un.Quantity.FromUnitAbbreviation(CultureInfo.InvariantCulture, 3, "km").As(Un.Units.LengthUnit.Meter), Is.EqualTo(3000.0));
        });
    }

    [Test]
    public void ArithmeticOnQuantitiesOfAnyType_EtalonHasDimensionalAnalysis_UnitsNetHasNoOperatorOnItsInterface()
    {
        var length = new PhysicalQuantity(2, PhysicalQuantityType.Length);
        var fourth = length * length * length * length;

        Assert.Multiple(() =>
        {
            Assert.That(fourth.ToString(null, CultureInfo.InvariantCulture), Is.EqualTo("16 m⁴"));
            Assert.That(typeof(Un.IQuantity).GetMethods().Where(method => method.Name.StartsWith("op_", StringComparison.Ordinal)), Is.Empty);
        });
    }

    [Test]
    public void TheRuntimeLayer_NamesAProductByAStatedRelation_InEtalon()
    {
        var power = new PhysicalQuantity(100, PhysicalQuantityType.Torque) * new PhysicalQuantity(2, PhysicalQuantityType.AngularVelocity);

        Assert.Multiple(() =>
        {
            Assert.That(power.Type, Is.EqualTo(PhysicalQuantityType.Power));
            Assert.That(power.Value, Is.EqualTo(200.0));
        });
    }
}
