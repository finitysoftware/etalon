using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class SusceptanceTests
{
    [Test]
    public void SIUnit_IsTheSiemens()
    {
        var susceptance = Susceptance.FromSiemens(5);

        Assert.Multiple(() =>
        {
            Assert.That(susceptance.Value, Is.EqualTo(5.0));
            Assert.That(susceptance.UnitSymbol, Is.EqualTo("S"));
            Assert.That(Susceptance.Symbol, Is.EqualTo("S"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondCubedAmpereSquaredPerKilogramPerMeterSquared()
    {
        var susceptance = Susceptance.FromSiemens(1);

        Assert.That(susceptance.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s³·A²"));
    }

    [Test]
    public void Millisiemens_IsAThousandthOfASiemens()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Susceptance.FromMillisiemens(1000).Siemens, Is.EqualTo(1.0));
            Assert.That(Susceptance.Parse("1 mS", CultureInfo.InvariantCulture).Siemens, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void Susceptance_IsCapacitanceTimesAngularVelocity()
    {
        var capacitance = Capacitance.FromFarads(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Susceptance susceptance = capacitance * angularVelocity;
        Susceptance reversed = angularVelocity * capacitance;

        Assert.Multiple(() =>
        {
            Assert.That(susceptance.Siemens, Is.EqualTo(10.0));
            Assert.That(reversed.Siemens, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void OfInductor_IsOneOverTheInductanceTimesTheAngularVelocity()
    {
        var inductance = Inductance.FromHenries(0.25);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(2);

        Susceptance susceptance = Susceptance.OfInductor(inductance, angularVelocity);

        Assert.That(susceptance.Siemens, Is.EqualTo(2.0));
    }

    [Test]
    public void AsConductance_KeepsTheValue()
    {
        var susceptance = Susceptance.FromSiemens(5);

        Conductance conductance = susceptance.AsConductance();

        Assert.That(conductance.Siemens, Is.EqualTo(5.0));
    }
}
