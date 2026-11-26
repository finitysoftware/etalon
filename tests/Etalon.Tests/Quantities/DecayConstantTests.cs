using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class DecayConstantTests
{
    [Test]
    public void SIUnit_IsTheReciprocalSecond()
    {
        var decayConstant = DecayConstant.FromReciprocalSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(decayConstant.Value, Is.EqualTo(5.0));
            Assert.That(decayConstant.UnitSymbol, Is.EqualTo("s⁻¹"));
            Assert.That(DecayConstant.Symbol, Is.EqualTo("s⁻¹"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecond()
    {
        var decayConstant = DecayConstant.FromReciprocalSeconds(1);

        Assert.That(decayConstant.BaseFormula, Is.EqualTo("s⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(DecayConstant).GetMethod("FromKiloperSecond");
        var unprefixed = typeof(DecayConstant).GetMethod("FromReciprocalSeconds");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void FromHalfLife_IsTheLogarithmOfTwoOverTheHalfLife()
    {
        var halfLife = Time.FromSeconds(2);

        DecayConstant decayConstant = DecayConstant.FromHalfLife(halfLife);

        Assert.That(decayConstant.ReciprocalSeconds, Is.EqualTo(0.34657359027997264).Within(1e-15));
    }

    [Test]
    public void AsFrequency_KeepsTheValue()
    {
        var decayConstant = DecayConstant.FromReciprocalSeconds(5);

        Frequency frequency = decayConstant.AsFrequency();

        Assert.That(frequency.Hertz, Is.EqualTo(5.0));
    }

    [Test]
    public void AsRadioactiveActivity_KeepsTheValue()
    {
        var decayConstant = DecayConstant.FromReciprocalSeconds(5);

        RadioactiveActivity radioactiveActivity = decayConstant.AsRadioactiveActivity();

        Assert.That(radioactiveActivity.Becquerels, Is.EqualTo(5.0));
    }
}
