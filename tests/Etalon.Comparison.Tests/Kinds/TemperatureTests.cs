using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Kinds;

/// <summary>An absolute temperature has an arbitrary zero on most scales; a difference of temperatures has not.</summary>
[TestFixture]
public class TemperatureTests
{
    [Test]
    public void BothHaveATypeForTheDifference_AndTheDifferenceOfTwoTemperaturesIsOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Difference(typeof(Temperature), typeof(Temperature)), Is.EqualTo(typeof(TemperatureDifference)));
            Assert.That(Operators.Difference(typeof(Un.Temperature), typeof(Un.Temperature)), Is.EqualTo(typeof(Un.TemperatureDelta)));
            Assert.That((Temperature.FromDegreesCelsius(30) - Temperature.FromDegreesCelsius(20)).Kelvins, Is.EqualTo(10.0).Within(1e-12));
            Assert.That((Un.Temperature.FromDegreesCelsius(30) - Un.Temperature.FromDegreesCelsius(20)).Kelvins, Is.EqualTo(10.0).Within(1e-12));
        });
    }

    [Test]
    public void ATemperaturePlusADifference_IsATemperatureInBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Temperature), typeof(TemperatureDifference)), Is.EqualTo(typeof(Temperature)));
            Assert.That(Operators.Sum(typeof(Un.Temperature), typeof(Un.TemperatureDelta)), Is.EqualTo(typeof(Un.Temperature)));
        });
    }

    [Test]
    public void TwoTemperatures_AreNotAddedInEitherTypedLayer_AndEtalonsRuntimeLayerRefusesIt()
    {
        var addAtRuntime = () => new PhysicalQuantity(1, PhysicalQuantityType.Temperature) + new PhysicalQuantity(1, PhysicalQuantityType.Temperature);

        Assert.Multiple(() =>
        {
            Assert.That(Operators.Sum(typeof(Temperature), typeof(Temperature)), Is.Null);
            Assert.That(Operators.Sum(typeof(Un.Temperature), typeof(Un.Temperature)), Is.Null);
            Assert.That(addAtRuntime, Throws.InvalidOperationException.With.Message.Contains("arbitrary zero"));
        });
    }

    [Test]
    public void ATemperature_IsNotScaledByANumberInEither()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Temperature), typeof(double)), Is.Null);
            Assert.That(Operators.Product(typeof(double), typeof(Temperature)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.Temperature), typeof(double)), Is.Null);
            Assert.That(Operators.Product(typeof(double), typeof(Un.Temperature)), Is.Null);
        });
    }

    [Test]
    public void EntropyTimesTemperature_TakesTheAbsoluteTemperatureInEtalon_AndTheDifferenceInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Operators.Product(typeof(Entropy), typeof(Temperature)), Is.EqualTo(typeof(Energy)));
            Assert.That(Operators.Product(typeof(Entropy), typeof(TemperatureDifference)), Is.Null);
            Assert.That(Operators.Product(typeof(HeatCapacity), typeof(TemperatureDifference)), Is.EqualTo(typeof(Heat)));

            Assert.That(Operators.Product(typeof(Un.Entropy), typeof(Un.TemperatureDelta)), Is.EqualTo(typeof(Un.Energy)));
            Assert.That(Operators.Product(typeof(Un.Entropy), typeof(Un.Temperature)), Is.Null);
        });
    }

    [Test]
    public void ADifferenceOfOneDegreeFahrenheit_IsFiveNinthsOfAKelvinInBoth_WhileATemperatureOfOneIsNot()
    {
        Assert.Multiple(() =>
        {
            Assert.That(TemperatureDifference.FromDegreesFahrenheit(1).Kelvins, Is.EqualTo(5.0 / 9.0));
            Assert.That(Un.TemperatureDelta.FromDegreesFahrenheit(1).Kelvins, Is.EqualTo(5.0 / 9.0));
            Assert.That(Temperature.FromDegreesFahrenheit(1).Kelvins, Is.EqualTo(255.92777777777778).Within(1e-12));
            Assert.That(Un.Temperature.FromDegreesFahrenheit(1).Kelvins, Is.EqualTo(255.92777777777778).Within(1e-12));
        });
    }

    [Test]
    public void ATemperatureBelowAbsoluteZero_IsAcceptedByBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromKelvins(-1).Kelvins, Is.EqualTo(-1.0));
            Assert.That(Un.Temperature.FromKelvins(-1).Kelvins, Is.EqualTo(-1.0));
        });
    }
}
