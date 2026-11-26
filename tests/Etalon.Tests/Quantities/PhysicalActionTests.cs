using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class PhysicalActionTests
{
    [Test]
    public void SIUnit_IsTheJouleSecond()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(5);

        Assert.Multiple(() =>
        {
            Assert.That(physicalAction.Value, Is.EqualTo(5.0));
            Assert.That(physicalAction.UnitSymbol, Is.EqualTo("J·s"));
            Assert.That(PhysicalAction.Symbol, Is.EqualTo("J·s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecond()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(1);

        Assert.That(physicalAction.BaseFormula, Is.EqualTo("kg·m²·s⁻¹"));
    }

    [Test]
    public void PhysicalAction_IsNotEnergyTimesTime()
    {
        var missing = typeof(Energy).GetMethod("op_Multiply", new[] { typeof(Energy), typeof(Time) });
        var neighbour = typeof(Energy).GetMethod("op_Multiply", new[] { typeof(Energy), typeof(Frequency) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void PhysicalAction_IsEnergyOverFrequency()
    {
        var energy = Energy.FromJoules(10);
        var frequency = Frequency.FromHertz(5);

        PhysicalAction physicalAction = energy / frequency;

        Assert.That(physicalAction.JouleSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void PhysicalAction_IsMomentumOverWavenumber()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var wavenumber = Wavenumber.FromReciprocalMeters(5);

        PhysicalAction physicalAction = momentum / wavenumber;

        Assert.That(physicalAction.JouleSeconds, Is.EqualTo(2.0));
    }

    [Test]
    public void ToAngularMomentum_DividesByTwoPi()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(1);

        AngularMomentum angularMomentum = physicalAction.ToAngularMomentum();

        Assert.That(angularMomentum.NewtonMeterSeconds, Is.EqualTo(0.15915494309189535).Within(1e-13));
    }

    [TestCase(typeof(PhysicalAction), "AsAngularMomentum", typeof(PhysicalAction), "ToAngularMomentum")]
    [TestCase(typeof(AngularMomentum), "AsPhysicalAction", typeof(AngularMomentum), "ToPhysicalAction")]
    public void PhysicalAction_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void AngularMomentum_DoesNotStandInForPhysicalAction()
    {
        var missing = typeof(AngularMomentum).GetMethod("op_Multiply", new[] { typeof(AngularMomentum), typeof(Frequency) });
        var neighbour = typeof(PhysicalAction).GetMethod("op_Multiply", new[] { typeof(PhysicalAction), typeof(Frequency) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void PhysicalAction_IsMomentumTimesWavelength()
    {
        var momentum = Momentum.FromNewtonSeconds(2);
        var wavelength = Wavelength.FromMeters(5);

        PhysicalAction physicalAction = momentum * wavelength;
        PhysicalAction reversed = wavelength * momentum;

        Assert.Multiple(() =>
        {
            Assert.That(physicalAction.JouleSeconds, Is.EqualTo(10.0));
            Assert.That(reversed.JouleSeconds, Is.EqualTo(10.0));
        });
    }
}
