using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class InductanceTests
{
    [Test]
    public void SIUnit_IsTheHenry()
    {
        var inductance = Inductance.FromHenries(5);

        Assert.Multiple(() =>
        {
            Assert.That(inductance.Value, Is.EqualTo(5.0));
            Assert.That(inductance.UnitSymbol, Is.EqualTo("H"));
            Assert.That(Inductance.Symbol, Is.EqualTo("H"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquaredPerAmpereSquared()
    {
        var inductance = Inductance.FromHenries(1);

        Assert.That(inductance.BaseFormula, Is.EqualTo("kg·m²·s⁻²·A⁻²"));
    }

    [Test]
    public void Inductance_IsResistanceTimesTime()
    {
        var resistance = Resistance.FromOhms(2);
        var time = Time.FromSeconds(5);

        Inductance inductance = resistance * time;
        Inductance reversed = time * resistance;

        Assert.Multiple(() =>
        {
            Assert.That(inductance.Henries, Is.EqualTo(10.0));
            Assert.That(reversed.Henries, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Inductance_IsMagneticFluxOverElectricCurrent()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Inductance inductance = magneticFlux / electricCurrent;

        Assert.That(inductance.Henries, Is.EqualTo(2.0));
    }

    [Test]
    public void OfSolenoid_IsPermeabilityTimesTheTurnsSquaredTimesCrossSectionOverLength()
    {
        var permeability = Permeability.FromHenriesPerMeter(5);
        var crossSection = Area.FromSquareMeters(5);
        var length = Length.FromMeters(10);

        Inductance inductance = Inductance.OfSolenoid(permeability, 2, crossSection, length);

        Assert.That(inductance.Henries, Is.EqualTo(10.0));
    }

    [Test]
    public void Inductance_IsNotPermeabilityTimesLength()
    {
        var missing = typeof(Permeability).GetMethod("op_Multiply", new[] { typeof(Permeability), typeof(Length) });
        var neighbour = typeof(Permeability).GetMethod("op_Multiply", new[] { typeof(Permeability), typeof(MagneticFieldStrength) });

        Assert.That(missing, Is.Null);
        Assert.That(neighbour, Is.Not.Null);
    }

    [Test]
    public void OfCoil_IsTheTurnsSquaredOverTheReluctance()
    {
        var reluctance = MagneticReluctance.FromAmperesPerWeber(50000);

        Inductance inductance = Inductance.OfCoil(100, reluctance);

        Assert.That(inductance.Henries, Is.EqualTo(0.2));
    }

    [Test]
    public void Inductance_IsReactanceOverAngularVelocity()
    {
        var reactance = Reactance.FromOhms(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Inductance inductance = reactance / angularVelocity;

        Assert.That(inductance.Henries, Is.EqualTo(2.0));
    }

    [Test]
    public void Inductance_IsVoltageOverCurrentChangeRate()
    {
        var voltage = Voltage.FromVolts(10);
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(5);

        Inductance inductance = voltage / currentChangeRate;

        Assert.That(inductance.Henries, Is.EqualTo(2.0));
    }
}
