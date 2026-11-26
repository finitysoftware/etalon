using Etalon.Quantities;

namespace Etalon.Tests.Runtime;

[TestFixture]
public class PhysicalQuantityTemperatureTests
{
    [Test]
    public void DifferenceOfTwoTemperatures_IsATemperatureDifference()
    {
        var warmer = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);
        var colder = new PhysicalQuantity(290, PhysicalQuantityType.Temperature);

        var difference = warmer - colder;

        Assert.That((difference.Value, difference.Type), Is.EqualTo((10.0, PhysicalQuantityType.TemperatureDifference)));
    }

    [Test]
    public void DifferenceOfTwoTemperatures_AgreesWithTheTypedDifference()
    {
        PhysicalQuantity warmer = Temperature.FromDegreesCelsius(80);
        PhysicalQuantity colder = Temperature.FromDegreesCelsius(20);

        var difference = (TemperatureDifference)(warmer - colder);

        Assert.That(difference.DegreesCelsius, Is.EqualTo(60.0).Within(1e-9));
    }

    [Test]
    public void TemperaturePlusDifference_IsATemperature()
    {
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);

        var sum = temperature + difference;
        var reversed = difference + temperature;

        Assert.Multiple(() =>
        {
            Assert.That((sum.Value, sum.Type), Is.EqualTo((310.0, PhysicalQuantityType.Temperature)));
            Assert.That((reversed.Value, reversed.Type), Is.EqualTo((310.0, PhysicalQuantityType.Temperature)));
        });
    }

    [Test]
    public void PowerWithTheUnitsOfATemperaturePlusTemperature_IsATemperature()
    {
        var kelvins = new PhysicalQuantity(5, PhysicalQuantityType.ThermalExpansionCoefficient, exponent: -1);
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);

        var sum = kelvins + temperature;

        Assert.That((sum.Value, sum.Type, sum.Exponent), Is.EqualTo((305.0, PhysicalQuantityType.Temperature, 1)));
    }

    [Test]
    public void TemperatureMinusDifference_IsATemperature()
    {
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);

        var result = temperature - difference;

        Assert.That((result.Value, result.Type), Is.EqualTo((290.0, PhysicalQuantityType.Temperature)));
    }

    [Test]
    public void SumOfTwoTemperatures_Throws()
    {
        var first = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);
        var second = new PhysicalQuantity(290, PhysicalQuantityType.Temperature);

        var add = () => first + second;

        Assert.That(add, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot add two absolute Temperature values: the scale has an arbitrary zero. Add a TemperatureDifference to one of them instead."));
    }

    [Test]
    public void DifferenceMinusTemperature_Throws()
    {
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);

        var subtract = () => difference - temperature;

        Assert.That(subtract, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void NegatedTemperature_Throws()
    {
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);

        var negate = () => -temperature;

        Assert.That(negate, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void TemperatureTimesNumber_Throws()
    {
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);

        var scale = () => temperature * 2;
        var reversed = () => 2 * temperature;

        Assert.Multiple(() =>
        {
            Assert.That(scale, Throws.TypeOf<InvalidOperationException>());
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void TemperatureOverNumber_Throws()
    {
        var temperature = new PhysicalQuantity(300, PhysicalQuantityType.Temperature);

        var scale = () => temperature / 2;

        Assert.That(scale, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void TemperatureTimesAQuantityWithoutAFormula_Throws()
    {
        var temperature = new PhysicalQuantity(293.15, PhysicalQuantityType.Temperature);
        var heatCapacity = new PhysicalQuantity(2, PhysicalQuantityType.HeatCapacity);

        var multiply = () => temperature * heatCapacity;
        var reversed = () => heatCapacity * temperature;

        Assert.Multiple(() =>
        {
            Assert.That(multiply, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
                "Cannot multiply an absolute Temperature: the scale has an arbitrary zero. Use a TemperatureDifference instead."));
            Assert.That(reversed, Throws.TypeOf<InvalidOperationException>());
        });
    }

    [Test]
    public void QuantityOverATemperatureWithoutAFormula_Throws()
    {
        var length = new PhysicalQuantity(10, PhysicalQuantityType.Length);
        var temperature = new PhysicalQuantity(293.15, PhysicalQuantityType.Temperature);

        var divide = () => length / temperature;

        Assert.That(divide, Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo(
            "Cannot divide an absolute Temperature: the scale has an arbitrary zero. Use a TemperatureDifference instead."));
    }

    [Test]
    public void TemperatureTimesEntropy_IsAnEnergy()
    {
        var temperature = new PhysicalQuantity(5, PhysicalQuantityType.Temperature);
        var entropy = new PhysicalQuantity(2, PhysicalQuantityType.Entropy);

        var product = temperature * entropy;

        Assert.That((product.Value, product.Type), Is.EqualTo((10.0, PhysicalQuantityType.Energy)));
    }

    [Test]
    public void RatioOfTwoTemperatures_IsANumber()
    {
        var temperature = new PhysicalQuantity(10, PhysicalQuantityType.Temperature);
        var divisor = new PhysicalQuantity(5, PhysicalQuantityType.Temperature);

        var ratio = temperature / divisor;

        Assert.That((ratio.Value, ratio.Type), Is.EqualTo((2.0, PhysicalQuantityType.Dimensionless)));
    }

    [Test]
    public void SumOfTwoDifferences_IsATemperatureDifference()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);
        var second = new PhysicalQuantity(5, PhysicalQuantityType.TemperatureDifference);

        var sum = first + second;

        Assert.That((sum.Value, sum.Type), Is.EqualTo((15.0, PhysicalQuantityType.TemperatureDifference)));
    }

    [Test]
    public void DifferenceOfTwoDifferences_IsATemperatureDifference()
    {
        var first = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);
        var second = new PhysicalQuantity(4, PhysicalQuantityType.TemperatureDifference);

        var difference = first - second;

        Assert.That((difference.Value, difference.Type), Is.EqualTo((6.0, PhysicalQuantityType.TemperatureDifference)));
    }

    [Test]
    public void NegatedDifference_FlipsTheSign()
    {
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);

        var negated = -difference;

        Assert.That(negated.Value, Is.EqualTo(-10.0));
    }

    [Test]
    public void DifferenceTimesNumber_ScalesTheValue()
    {
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);

        var scaled = difference * 2;

        Assert.That(scaled.Value, Is.EqualTo(20.0));
    }

    [Test]
    public void ProductWithTheDimensionOfATemperature_IsATemperatureDifference()
    {
        var difference = new PhysicalQuantity(10, PhysicalQuantityType.TemperatureDifference);
        var ratio = new PhysicalQuantity(0.5, PhysicalQuantityType.Ratio);

        var product = difference * ratio;

        Assert.That(product.Type, Is.EqualTo(PhysicalQuantityType.TemperatureDifference));
    }

    [Test]
    public void SumOfTwoSquaredTemperatures_AddsTheValues()
    {
        var first = new PhysicalQuantity(9, PhysicalQuantityType.Temperature, exponent: 2);
        var second = new PhysicalQuantity(4, PhysicalQuantityType.Temperature, exponent: 2);

        var sum = first + second;

        Assert.That(sum.Value, Is.EqualTo(13.0));
    }

    [Test]
    public void DifferenceOfTwoSquaredTemperatures_StaysASquaredTemperature()
    {
        var first = new PhysicalQuantity(9, PhysicalQuantityType.Temperature, exponent: 2);
        var second = new PhysicalQuantity(4, PhysicalQuantityType.Temperature, exponent: 2);

        var difference = first - second;

        Assert.That((difference.Type, difference.Exponent), Is.EqualTo((PhysicalQuantityType.Temperature, 2)));
    }

    [Test]
    public void SquaredTemperatureTimesNumber_ScalesTheValue()
    {
        var squaredTemperature = new PhysicalQuantity(9, PhysicalQuantityType.Temperature, exponent: 2);

        var scaled = squaredTemperature * 2;

        Assert.That(scaled.Value, Is.EqualTo(18.0));
    }
}
