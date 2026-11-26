using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagneticFluxTests
{
    [Test]
    public void SIUnit_IsTheWeber()
    {
        var magneticFlux = MagneticFlux.FromWebers(5);

        Assert.Multiple(() =>
        {
            Assert.That(magneticFlux.Value, Is.EqualTo(5.0));
            Assert.That(magneticFlux.UnitSymbol, Is.EqualTo("Wb"));
            Assert.That(MagneticFlux.Symbol, Is.EqualTo("Wb"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerAmpere()
    {
        var magneticFlux = MagneticFlux.FromWebers(1);

        Assert.That(magneticFlux.BaseFormula, Is.EqualTo("kg·m²·s⁻²·A⁻¹"));
    }

    [Test]
    public void MagneticFlux_IsInductanceTimesElectricCurrent()
    {
        var inductance = Inductance.FromHenries(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        MagneticFlux magneticFlux = inductance * electricCurrent;
        MagneticFlux reversed = electricCurrent * inductance;

        Assert.Multiple(() =>
        {
            Assert.That(magneticFlux.Webers, Is.EqualTo(10.0));
            Assert.That(reversed.Webers, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MagneticFlux_IsMagneticFieldTimesArea()
    {
        var magneticField = MagneticField.FromTeslas(2);
        var area = Area.FromSquareMeters(5);

        MagneticFlux magneticFlux = magneticField * area;
        MagneticFlux reversed = area * magneticField;

        Assert.Multiple(() =>
        {
            Assert.That(magneticFlux.Webers, Is.EqualTo(10.0));
            Assert.That(reversed.Webers, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MagneticFlux_IsVoltageTimesTime()
    {
        var voltage = Voltage.FromVolts(2);
        var time = Time.FromSeconds(5);

        MagneticFlux magneticFlux = voltage * time;
        MagneticFlux reversed = time * voltage;

        Assert.Multiple(() =>
        {
            Assert.That(magneticFlux.Webers, Is.EqualTo(10.0));
            Assert.That(reversed.Webers, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MagneticFlux_IsEnergyOverElectricCurrent()
    {
        var energy = Energy.FromJoules(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        MagneticFlux magneticFlux = energy / electricCurrent;

        Assert.That(magneticFlux.Webers, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticFlux_IsMagnetomotiveForceOverMagneticReluctance()
    {
        var magnetomotiveForce = MagnetomotiveForce.FromAmperes(10);
        var magneticReluctance = MagneticReluctance.FromAmperesPerWeber(5);

        MagneticFlux magneticFlux = magnetomotiveForce / magneticReluctance;

        Assert.That(magneticFlux.Webers, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticFlux_IsVoltageOverAngularVelocity()
    {
        var voltage = Voltage.FromVolts(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        MagneticFlux magneticFlux = voltage / angularVelocity;

        Assert.That(magneticFlux.Webers, Is.EqualTo(2.0));
    }
}
