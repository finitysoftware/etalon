using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class FrequencyTests
{
    [Test]
    public void SIUnit_IsTheHertz()
    {
        var frequency = Frequency.FromHertz(5);

        Assert.Multiple(() =>
        {
            Assert.That(frequency.Value, Is.EqualTo(5.0));
            Assert.That(frequency.UnitSymbol, Is.EqualTo("Hz"));
            Assert.That(Frequency.Symbol, Is.EqualTo("Hz"));
        });
    }

    [Test]
    public void BaseFormula_IsPerSecond()
    {
        var frequency = Frequency.FromHertz(1);

        Assert.That(frequency.BaseFormula, Is.EqualTo("s⁻¹"));
    }

    [Test]
    public void RevolutionPerMinute_IsASixtiethOfAHertz()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Frequency.FromRevolutionsPerMinute(1).Hertz, Is.EqualTo(0.016666666666666666).Within(1e-14));
            Assert.That(Frequency.FromHertz(1).RevolutionsPerMinute, Is.EqualTo(60.0));
            Assert.That(Frequency.Parse("1 rpm", CultureInfo.InvariantCulture).Hertz, Is.EqualTo(0.016666666666666666).Within(1e-14));
        });
    }

    [Test]
    public void RevolutionPerMinute_IsExactlyASixtiethOfAHertz()
    {
        Assert.That(Frequency.FromRevolutionsPerMinute(23).Hertz, Is.EqualTo(23.0 / 60.0));
    }

    [Test]
    public void Frequency_IsFrequencyDriftTimesTime()
    {
        var frequencyDrift = FrequencyDrift.FromHertzPerSecond(2);
        var time = Time.FromSeconds(5);

        Frequency frequency = frequencyDrift * time;
        Frequency reversed = time * frequencyDrift;

        Assert.Multiple(() =>
        {
            Assert.That(frequency.Hertz, Is.EqualTo(10.0));
            Assert.That(reversed.Hertz, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Frequency_IsWavenumberTimesVelocity()
    {
        var wavenumber = Wavenumber.FromReciprocalMeters(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        Frequency frequency = wavenumber * velocity;
        Frequency reversed = velocity * wavenumber;

        Assert.Multiple(() =>
        {
            Assert.That(frequency.Hertz, Is.EqualTo(10.0));
            Assert.That(reversed.Hertz, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfPump_IsTheFlowRateOverTheDisplacement()
    {
        var flowRate = VolumeFlowRate.FromLitersPerSecond(25);
        var displacement = Volume.FromLiters(1);

        Frequency frequency = Frequency.OfPump(flowRate, displacement);

        Assert.That(frequency.Hertz, Is.EqualTo(25.0).Within(1e-12));
    }

    [Test]
    public void OfPulses_IsTheCurrentOverTheChargeOfAPulse()
    {
        var current = ElectricCurrent.FromAmperes(0.5);
        var chargeOfAPulse = Charge.FromCoulombs(0.01);

        Frequency frequency = Frequency.OfPulses(current, chargeOfAPulse);

        Assert.That(frequency.Hertz, Is.EqualTo(50.0).Within(1e-12));
    }

    [TestCase(typeof(ElectricCurrent), typeof(Charge))]
    [TestCase(typeof(VolumeFlowRate), typeof(Volume))]
    public void Frequency_IsNotAQuotientThatIsAsMuchAnAngularVelocity(Type dividend, Type divisor)
    {
        var missing = dividend.GetMethod("op_Division", new[] { dividend, divisor });
        var neighbour = dividend.GetMethod("op_Division", new[] { dividend, typeof(Frequency) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Frequency_IsNotANumberOverATime()
    {
        var missing = typeof(Time).GetMethod("op_Division", new[] { typeof(double), typeof(Time) });
        var neighbour = typeof(Frequency).GetMethod("op_Division", new[] { typeof(double), typeof(Frequency) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Frequency_IsEnergyOverPhysicalAction()
    {
        var energy = Energy.FromJoules(10);
        var physicalAction = PhysicalAction.FromJouleSeconds(5);

        Frequency frequency = energy / physicalAction;

        Assert.That(frequency.Hertz, Is.EqualTo(2.0));
    }

    [Test]
    public void Frequency_IsPowerOverEnergy()
    {
        var power = Power.FromWatts(10);
        var energy = Energy.FromJoules(5);

        Frequency frequency = power / energy;

        Assert.That(frequency.Hertz, Is.EqualTo(2.0));
    }

    [Test]
    public void AsDecayConstant_KeepsTheValue()
    {
        var frequency = Frequency.FromHertz(5);

        DecayConstant decayConstant = frequency.AsDecayConstant();

        Assert.That(decayConstant.ReciprocalSeconds, Is.EqualTo(5.0));
    }

    [Test]
    public void AsRadioactiveActivity_KeepsTheValue()
    {
        var frequency = Frequency.FromHertz(5);

        RadioactiveActivity radioactiveActivity = frequency.AsRadioactiveActivity();

        Assert.That(radioactiveActivity.Becquerels, Is.EqualTo(5.0));
    }

    [Test]
    public void ToAngularVelocity_MultipliesByTwoPi()
    {
        var frequency = Frequency.FromHertz(1);

        AngularVelocity angularVelocity = frequency.ToAngularVelocity();

        Assert.That(angularVelocity.RadiansPerSecond, Is.EqualTo(6.283185307179586).Within(1e-12));
    }

    [TestCase(typeof(Inductance), "op_Multiply", typeof(Frequency), typeof(Inductance), typeof(AngularVelocity))]
    [TestCase(typeof(Frequency), "op_Multiply", typeof(Inductance), typeof(AngularVelocity), typeof(Inductance))]
    [TestCase(typeof(Capacitance), "op_Multiply", typeof(Frequency), typeof(Capacitance), typeof(AngularVelocity))]
    [TestCase(typeof(MagneticFlux), "op_Multiply", typeof(Frequency), typeof(MagneticFlux), typeof(AngularVelocity))]
    [TestCase(typeof(Velocity), "op_Multiply", typeof(Frequency), typeof(Velocity), typeof(AngularVelocity))]
    [TestCase(typeof(Reactance), "op_Division", typeof(Frequency), typeof(Reactance), typeof(AngularVelocity))]
    [TestCase(typeof(Voltage), "op_Division", typeof(Frequency), typeof(Voltage), typeof(AngularVelocity))]
    public void Frequency_DoesNotStandInForAngularVelocity(Type left, string operatorName, Type right, Type neighbourLeft, Type neighbourRight)
    {
        var missing = left.GetMethod(operatorName, new[] { left, right });
        var neighbour = neighbourLeft.GetMethod(operatorName, new[] { neighbourLeft, neighbourRight });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Frequency_GetsNoSquareFromUnitsAlone()
    {
        var missing = typeof(Frequency).GetMethod("Pow2", Type.EmptyTypes);
        var neighbour = typeof(Length).GetMethod("Pow2", Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Frequency_IsNotARatioOverATime()
    {
        var missing = typeof(Ratio).GetMethod("op_Division", new[] { typeof(Ratio), typeof(Time) });
        var neighbour = typeof(Power).GetMethod("op_Division", new[] { typeof(Power), typeof(Energy) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void Frequency_IsVelocityOverWavelength()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var wavelength = Wavelength.FromMeters(5);

        Frequency frequency = velocity / wavelength;

        Assert.That(frequency.Hertz, Is.EqualTo(2.0));
    }

    [Test]
    public void Frequency_IsANumberOverPeriod()
    {
        var period = Period.FromSeconds(0.25);

        Frequency frequency = 1 / period;

        Assert.That(frequency.Hertz, Is.EqualTo(4.0));
    }
}
