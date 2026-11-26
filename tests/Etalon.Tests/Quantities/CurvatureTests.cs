using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class CurvatureTests
{
    [Test]
    public void SIUnit_IsTheReciprocalMeter()
    {
        var curvature = Curvature.FromReciprocalMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(curvature.Value, Is.EqualTo(5.0));
            Assert.That(curvature.UnitSymbol, Is.EqualTo("m⁻¹"));
            Assert.That(Curvature.Symbol, Is.EqualTo("m⁻¹"));
        });
    }

    [Test]
    public void BaseFormula_IsPerMeter()
    {
        var curvature = Curvature.FromReciprocalMeters(1);

        Assert.That(curvature.BaseFormula, Is.EqualTo("m⁻¹"));
    }

    [Test]
    public void SIUnit_TakesNoPrefix()
    {
        var prefixed = typeof(Curvature).GetMethod("FromKiloreciprocalMeters");
        var unprefixed = typeof(Curvature).GetMethod("FromReciprocalMeters");

        Assert.That(prefixed, Is.Null);
        Assert.That(unprefixed, Is.Not.Null);
    }

    [Test]
    public void FromRadius_IsOneOverTheRadius()
    {
        var radius = Length.FromMeters(4);

        Curvature curvature = Curvature.FromRadius(radius);

        Assert.That(curvature.ReciprocalMeters, Is.EqualTo(0.25));
    }

    [Test]
    public void OfArc_IsTheAngleTurnedThroughOverTheLengthOfTheArc()
    {
        var angle = Angle.FromRadians(1.5);
        var arc = Length.FromMeters(3);

        Curvature curvature = Curvature.OfArc(angle, arc);

        Assert.That(curvature.ReciprocalMeters, Is.EqualTo(0.5));
    }

    [TestCase(typeof(Curvature), "AsWavenumber", typeof(Pressure), "AsStress")]
    [TestCase(typeof(Wavenumber), "AsCurvature", typeof(Stress), "AsPressure")]
    public void Curvature_IsNotRelabellable(Type quantity, string methodName, Type neighbourQuantity, string neighbourMethodName)
    {
        var missing = quantity.GetMethod(methodName, Type.EmptyTypes);
        var neighbour = neighbourQuantity.GetMethod(neighbourMethodName, Type.EmptyTypes);

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }
}
