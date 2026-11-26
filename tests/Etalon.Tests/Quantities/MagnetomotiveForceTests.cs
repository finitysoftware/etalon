using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagnetomotiveForceTests
{
    [Test]
    public void SIUnit_IsTheAmpere()
    {
        var magnetomotiveForce = MagnetomotiveForce.FromAmperes(5);

        Assert.Multiple(() =>
        {
            Assert.That(magnetomotiveForce.Value, Is.EqualTo(5.0));
            Assert.That(magnetomotiveForce.UnitSymbol, Is.EqualTo("A"));
            Assert.That(MagnetomotiveForce.Symbol, Is.EqualTo("A"));
        });
    }

    [Test]
    public void BaseFormula_IsAmpere()
    {
        var magnetomotiveForce = MagnetomotiveForce.FromAmperes(1);

        Assert.That(magnetomotiveForce.BaseFormula, Is.EqualTo("A"));
    }

    [Test]
    public void OfCoil_IsTheTurnsTimesTheCurrent()
    {
        var current = ElectricCurrent.FromAmperes(0.5);

        MagnetomotiveForce magnetomotiveForce = MagnetomotiveForce.OfCoil(200, current);

        Assert.That(magnetomotiveForce.Amperes, Is.EqualTo(100.0));
    }

    [Test]
    public void AsElectricCurrent_KeepsTheValue()
    {
        var magnetomotiveForce = MagnetomotiveForce.FromAmperes(5);

        ElectricCurrent electricCurrent = magnetomotiveForce.AsElectricCurrent();

        Assert.That(electricCurrent.Amperes, Is.EqualTo(5.0));
    }

    [Test]
    public void MagnetomotiveForce_IsMagneticReluctanceTimesMagneticFlux()
    {
        var magneticReluctance = MagneticReluctance.FromAmperesPerWeber(2);
        var magneticFlux = MagneticFlux.FromWebers(5);

        MagnetomotiveForce magnetomotiveForce = magneticReluctance * magneticFlux;
        MagnetomotiveForce reversed = magneticFlux * magneticReluctance;

        Assert.Multiple(() =>
        {
            Assert.That(magnetomotiveForce.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }
}
