using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class RadioactiveActivityTests
{
    [Test]
    public void SIUnit_IsTheBecquerel()
    {
        var radioactiveActivity = RadioactiveActivity.FromBecquerels(5);

        Assert.Multiple(() =>
        {
            Assert.That(radioactiveActivity.Value, Is.EqualTo(5.0));
            Assert.That(radioactiveActivity.UnitSymbol, Is.EqualTo("Bq"));
            Assert.That(RadioactiveActivity.Symbol, Is.EqualTo("Bq"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecond()
    {
        var radioactiveActivity = RadioactiveActivity.FromBecquerels(1);

        Assert.That(radioactiveActivity.BaseFormula, Is.EqualTo("s⁻¹"));
    }

    [Test]
    public void OfNuclei_IsTheDecayConstantTimesTheirNumber()
    {
        var decayConstant = DecayConstant.FromReciprocalSeconds(2);

        RadioactiveActivity radioactiveActivity = RadioactiveActivity.OfNuclei(decayConstant, 5);

        Assert.That(radioactiveActivity.Becquerels, Is.EqualTo(10.0));
    }

    [Test]
    public void AsDecayConstant_KeepsTheValue()
    {
        var radioactiveActivity = RadioactiveActivity.FromBecquerels(5);

        DecayConstant decayConstant = radioactiveActivity.AsDecayConstant();

        Assert.That(decayConstant.ReciprocalSeconds, Is.EqualTo(5.0));
    }

    [Test]
    public void AsFrequency_KeepsTheValue()
    {
        var radioactiveActivity = RadioactiveActivity.FromBecquerels(5);

        Frequency frequency = radioactiveActivity.AsFrequency();

        Assert.That(frequency.Hertz, Is.EqualTo(5.0));
    }

    [Test]
    public void RadioactiveActivity_DoesNotStandInForAngularVelocity()
    {
        var missing = typeof(Inductance).GetMethod("op_Multiply", new[] { typeof(Inductance), typeof(RadioactiveActivity) });
        var neighbour = typeof(Inductance).GetMethod("op_Multiply", new[] { typeof(Inductance), typeof(AngularVelocity) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Curie_IsItsDefiningNumberOfBecquerels()
    {
        Assert.Multiple(() =>
        {
            Assert.That(RadioactiveActivity.FromCuries(1).Becquerels, Is.EqualTo(3.7e10));
            Assert.That(RadioactiveActivity.FromBecquerels(7.4e10).Curies, Is.EqualTo(2.0));
            Assert.That(RadioactiveActivity.Parse("1 Ci", CultureInfo.InvariantCulture).Becquerels, Is.EqualTo(3.7e10));
        });
    }
}
