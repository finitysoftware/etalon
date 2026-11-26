using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class TemperatureTests
{
    [Test]
    public void SIUnit_IsTheKelvin()
    {
        var temperature = Temperature.FromKelvins(5);

        Assert.Multiple(() =>
        {
            Assert.That(temperature.Value, Is.EqualTo(5.0));
            Assert.That(temperature.UnitSymbol, Is.EqualTo("K"));
            Assert.That(Temperature.Symbol, Is.EqualTo("K"));
        });
    }

    [Test]
    public void BaseFormula_IsKelvin()
    {
        var temperature = Temperature.FromKelvins(1);

        Assert.That(temperature.BaseFormula, Is.EqualTo("K"));
    }

    [Test]
    public void DegreeCelsius_ConvertsToKelvins()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromDegreesCelsius(0).Kelvins, Is.EqualTo(273.15));
            Assert.That(Temperature.FromKelvins(0).DegreesCelsius, Is.EqualTo(-273.15));
            Assert.That(Temperature.Parse("0 °C", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(273.15));
        });
    }

    [Test]
    public void DegreeFahrenheit_ConvertsToKelvins()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromDegreesFahrenheit(32).Kelvins, Is.EqualTo(273.15));
            Assert.That(Temperature.FromKelvins(0).DegreesFahrenheit, Is.EqualTo(-459.67).Within(1e-10));
            Assert.That(Temperature.Parse("32 °F", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(273.15));
        });
    }

    [Test]
    public void DegreeFahrenheit_IsNineFifthsOfADegreeCelsiusAboveThirtyTwo()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromDegreesCelsius(25).DegreesFahrenheit, Is.EqualTo(77.0));
            Assert.That(Temperature.FromDegreesCelsius(100).DegreesFahrenheit, Is.EqualTo(212.0));
            Assert.That(Temperature.FromDegreesFahrenheit(212).DegreesCelsius, Is.EqualTo(100.0));
            Assert.That(Temperature.FromDegreesFahrenheit(77).Kelvins, Is.EqualTo(298.15));
        });
    }

    [Test]
    public void DegreeRankine_IsFiveNinthsOfAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromDegreesRankine(1).Kelvins, Is.EqualTo(0.5555555555555556));
            Assert.That(Temperature.FromKelvins(1).DegreesRankine, Is.EqualTo(1.8).Within(1e-12));
            Assert.That(Temperature.Parse("1 °R", CultureInfo.InvariantCulture).Kelvins, Is.EqualTo(0.5555555555555556));
        });
    }

    [Test]
    public void DegreeRankine_IsExactlyFiveNinthsOfAKelvin()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Temperature.FromDegreesRankine(7).Kelvins, Is.EqualTo(35.0 / 9.0));
            Assert.That(Temperature.FromKelvins(5).DegreesRankine, Is.EqualTo(9.0));
        });
    }

    [Test]
    public void RatioOfTwoTemperatures_IsANumber()
    {
        var temperature = Temperature.FromKelvins(10);
        var divisor = Temperature.FromKelvins(5);

        double ratio = temperature / divisor;

        Assert.That(ratio, Is.EqualTo(2.0));
    }

    [Test]
    public void Temperature_IsEnergyOverEntropy()
    {
        var energy = Energy.FromJoules(10);
        var entropy = Entropy.FromJoulesPerKelvin(5);

        Temperature temperature = energy / entropy;

        Assert.That(temperature.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void Temperature_IsHeatOverEntropy()
    {
        var heat = Heat.FromJoules(10);
        var entropy = Entropy.FromJoulesPerKelvin(5);

        Temperature temperature = heat / entropy;

        Assert.That(temperature.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void Temperature_IsMolarEnergyOverMolarEntropy()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(10);
        var molarEntropy = MolarEntropy.FromJoulesPerMoleKelvin(5);

        Temperature temperature = molarEnergy / molarEntropy;

        Assert.That(temperature.Kelvins, Is.EqualTo(2.0));
    }

    [Test]
    public void Temperature_IsTemperatureMinusTemperatureDifference()
    {
        var start = Temperature.FromKelvins(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Temperature temperature = start - temperatureDifference;

        Assert.That(temperature.Kelvins, Is.EqualTo(5.0));
    }

    [Test]
    public void Temperature_IsTemperaturePlusTemperatureDifference()
    {
        var start = Temperature.FromKelvins(10);
        var temperatureDifference = TemperatureDifference.FromKelvins(5);

        Temperature temperature = start + temperatureDifference;
        Temperature reversed = temperatureDifference + start;

        Assert.Multiple(() =>
        {
            Assert.That(temperature.Kelvins, Is.EqualTo(15.0));
            Assert.That(reversed.Kelvins, Is.EqualTo(15.0));
        });
    }

    [Test]
    public void AsTemperatureDifference_KeepsTheValue()
    {
        var temperature = Temperature.FromKelvins(5);

        TemperatureDifference temperatureDifference = temperature.AsTemperatureDifference();

        Assert.That(temperatureDifference.Kelvins, Is.EqualTo(5.0));
    }

    [Test]
    public void Temperature_CannotBeAddedToATemperature()
    {
        var missing = typeof(Temperature).GetMethod("op_Addition", new[] { typeof(Temperature), typeof(Temperature) });
        var neighbour = typeof(TemperatureDifference).GetMethod("op_Addition", new[] { typeof(TemperatureDifference), typeof(TemperatureDifference) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Temperature_CannotBeSubtractedFromATemperatureDifference()
    {
        var missing = typeof(Temperature).GetMethod("op_Subtraction", new[] { typeof(TemperatureDifference), typeof(Temperature) });
        var neighbour = typeof(Temperature).GetMethod("op_Subtraction", new[] { typeof(Temperature), typeof(TemperatureDifference) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Temperature_CannotBeNegated()
    {
        var missing = typeof(Temperature).GetMethod("op_UnaryNegation", new[] { typeof(Temperature) });
        var neighbour = typeof(TemperatureDifference).GetMethod("op_UnaryNegation", new[] { typeof(TemperatureDifference) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [TestCase("op_Multiply", typeof(Temperature), typeof(double), typeof(TemperatureDifference), typeof(double))]
    [TestCase("op_Multiply", typeof(double), typeof(Temperature), typeof(double), typeof(TemperatureDifference))]
    [TestCase("op_Division", typeof(Temperature), typeof(double), typeof(TemperatureDifference), typeof(double))]
    public void Temperature_CannotBeScaledByANumber(string operatorName, Type left, Type right, Type neighbourLeft, Type neighbourRight)
    {
        var missing = typeof(Temperature).GetMethod(operatorName, new[] { left, right });
        var neighbour = typeof(TemperatureDifference).GetMethod(operatorName, new[] { neighbourLeft, neighbourRight });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [TestCase(typeof(Temperature), "op_Multiply", typeof(Ratio), typeof(TemperatureDifference), typeof(Ratio))]
    [TestCase(typeof(Temperature), "op_Multiply", typeof(HeatCapacity), typeof(TemperatureDifference), typeof(HeatCapacity))]
    [TestCase(typeof(Temperature), "op_Multiply", typeof(SpecificHeatCapacity), typeof(TemperatureDifference), typeof(SpecificHeatCapacity))]
    [TestCase(typeof(Temperature), "op_Multiply", typeof(ThermalExpansionCoefficient), typeof(TemperatureDifference), typeof(ThermalExpansionCoefficient))]
    [TestCase(typeof(Temperature), "op_Division", typeof(Ratio), typeof(TemperatureDifference), typeof(Ratio))]
    [TestCase(typeof(Ratio), "op_Multiply", typeof(Temperature), typeof(Ratio), typeof(TemperatureDifference))]
    [TestCase(typeof(HeatCapacity), "op_Multiply", typeof(Temperature), typeof(HeatCapacity), typeof(TemperatureDifference))]
    [TestCase(typeof(SpecificHeatCapacity), "op_Multiply", typeof(Temperature), typeof(SpecificHeatCapacity), typeof(TemperatureDifference))]
    [TestCase(typeof(ThermalExpansionCoefficient), "op_Multiply", typeof(Temperature), typeof(ThermalExpansionCoefficient), typeof(TemperatureDifference))]
    [TestCase(typeof(Ratio), "op_Division", typeof(Temperature), typeof(Ratio), typeof(TemperatureDifference))]
    [TestCase(typeof(SpecificEnergy), "op_Division", typeof(Temperature), typeof(SpecificEnergy), typeof(TemperatureDifference))]
    public void Temperature_TakesNoPartInAProductOrQuotientWithoutAFormula(Type left, string operatorName, Type right, Type neighbourLeft, Type neighbourRight)
    {
        var missing = left.GetMethod(operatorName, new[] { left, right });
        var neighbour = neighbourLeft.GetMethod(operatorName, new[] { neighbourLeft, neighbourRight });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
