using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class VoltageTests
{
    [Test]
    public void SIUnit_IsTheVolt()
    {
        var voltage = Voltage.FromVolts(5);

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Value, Is.EqualTo(5.0));
            Assert.That(voltage.UnitSymbol, Is.EqualTo("V"));
            Assert.That(Voltage.Symbol, Is.EqualTo("V"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondCubedPerAmpere()
    {
        var voltage = Voltage.FromVolts(1);

        Assert.That(voltage.BaseFormula, Is.EqualTo("kg·m²·s⁻³·A⁻¹"));
    }

    [Test]
    public void Voltage_IsElectricFieldTimesLength()
    {
        var electricField = ElectricField.FromVoltsPerMeter(2);
        var length = Length.FromMeters(5);

        Voltage voltage = electricField * length;
        Voltage reversed = length * electricField;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Voltage_IsMagneticFluxTimesAngularVelocity()
    {
        var magneticFlux = MagneticFlux.FromWebers(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Voltage voltage = magneticFlux * angularVelocity;
        Voltage reversed = angularVelocity * magneticFlux;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Voltage_IsResistanceTimesElectricCurrent()
    {
        var resistance = Resistance.FromOhms(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Voltage voltage = resistance * electricCurrent;
        Voltage reversed = electricCurrent * resistance;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Voltage_IsChargeOverCapacitance()
    {
        var charge = Charge.FromCoulombs(10);
        var capacitance = Capacitance.FromFarads(5);

        Voltage voltage = charge / capacitance;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsElectricCurrentOverConductance()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var conductance = Conductance.FromSiemens(5);

        Voltage voltage = electricCurrent / conductance;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsEnergyOverCharge()
    {
        var energy = Energy.FromJoules(10);
        var charge = Charge.FromCoulombs(5);

        Voltage voltage = energy / charge;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsMagneticFluxOverTime()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var time = Time.FromSeconds(5);

        Voltage voltage = magneticFlux / time;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsPowerOverElectricCurrent()
    {
        var power = Power.FromWatts(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Voltage voltage = power / electricCurrent;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsWorkOverCharge()
    {
        var work = Work.FromJoules(10);
        var charge = Charge.FromCoulombs(5);

        Voltage voltage = work / charge;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsReactanceTimesElectricCurrent()
    {
        var reactance = Reactance.FromOhms(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Voltage voltage = reactance * electricCurrent;
        Voltage reversed = electricCurrent * reactance;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Voltage_IsElectricCurrentOverSusceptance()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var susceptance = Susceptance.FromSiemens(5);

        Voltage voltage = electricCurrent / susceptance;

        Assert.That(voltage.Volts, Is.EqualTo(2.0));
    }

    [Test]
    public void Voltage_IsVoltageChangeRateTimesTime()
    {
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(2);
        var time = Time.FromSeconds(5);

        Voltage voltage = voltageChangeRate * time;
        Voltage reversed = time * voltageChangeRate;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Voltage_IsInductanceTimesCurrentChangeRate()
    {
        var inductance = Inductance.FromHenries(2);
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(5);

        Voltage voltage = inductance * currentChangeRate;
        Voltage reversed = currentChangeRate * inductance;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(reversed.Volts, Is.EqualTo(10.0));
        });
    }
}
