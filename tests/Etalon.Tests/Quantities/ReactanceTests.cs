using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ReactanceTests
{
    [Test]
    public void SIUnit_IsTheOhm()
    {
        var reactance = Reactance.FromOhms(5);

        Assert.Multiple(() =>
        {
            Assert.That(reactance.Value, Is.EqualTo(5.0));
            Assert.That(reactance.UnitSymbol, Is.EqualTo("Ω"));
            Assert.That(Reactance.Symbol, Is.EqualTo("Ω"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubedPerAmpereSquared()
    {
        var reactance = Reactance.FromOhms(1);

        Assert.That(reactance.BaseFormula, Is.EqualTo("kg·m²·s⁻³·A⁻²"));
    }

    [Test]
    public void Kiloohm_IsAThousandOhms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Reactance.FromKiloohms(1).Ohms, Is.EqualTo(1000.0));
            Assert.That(Reactance.Parse("1 kΩ", CultureInfo.InvariantCulture).Ohms, Is.EqualTo(1000.0));
        });
    }

    [Test]
    public void Reactance_IsInductanceTimesAngularVelocity()
    {
        var inductance = Inductance.FromHenries(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Reactance reactance = inductance * angularVelocity;
        Reactance reversed = angularVelocity * inductance;

        Assert.Multiple(() =>
        {
            Assert.That(reactance.Ohms, Is.EqualTo(10.0));
            Assert.That(reversed.Ohms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfCapacitor_IsOneOverTheCapacitanceTimesTheAngularVelocity()
    {
        var capacitance = Capacitance.FromFarads(0.25);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(2);

        Reactance reactance = Reactance.OfCapacitor(capacitance, angularVelocity);

        Assert.That(reactance.Ohms, Is.EqualTo(2.0));
    }

    [Test]
    public void AsResistance_KeepsTheValue()
    {
        var reactance = Reactance.FromOhms(5);

        Resistance resistance = reactance.AsResistance();

        Assert.That(resistance.Ohms, Is.EqualTo(5.0));
    }

    // A resistance and a reactance are at a right angle and do not add up as numbers.
    [Test]
    public void Reactance_IsNotAddedToAResistance()
    {
        var sum = typeof(Resistance).GetMethod("op_Addition", new[] { typeof(Resistance), typeof(Reactance) });
        var ofTwoReactances = typeof(Reactance).GetMethod("op_Addition", new[] { typeof(Reactance), typeof(Reactance) });

        Assert.That(sum, Is.Null);
        Assert.That(ofTwoReactances, Is.Not.Null);
    }

    // What an inductance gives with an angular velocity is a reactance, not the resistance that turns power to heat.
    [Test]
    public void Reactance_IsWhatAnInductanceTimesAnAngularVelocityIs_AndAResistanceIsNot()
    {
        var product = typeof(Inductance).GetMethod("op_Multiply", new[] { typeof(Inductance), typeof(AngularVelocity) });

        Assert.That(product!.ReturnType, Is.EqualTo(typeof(Reactance)));
    }
}
