using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ElectricCurrentTests
{
    [Test]
    public void SIUnit_IsTheAmpere()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Value, Is.EqualTo(5.0));
            Assert.That(electricCurrent.UnitSymbol, Is.EqualTo("A"));
            Assert.That(ElectricCurrent.Symbol, Is.EqualTo("A"));
        });
    }

    [Test]
    public void BaseFormula_IsAmpere()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(1);

        Assert.That(electricCurrent.BaseFormula, Is.EqualTo("A"));
    }

    [Test]
    public void ElectricCurrent_IsChargeTimesAngularVelocity()
    {
        var charge = Charge.FromCoulombs(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        ElectricCurrent electricCurrent = charge * angularVelocity;
        ElectricCurrent reversed = angularVelocity * charge;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsChargeTimesFrequency()
    {
        var charge = Charge.FromCoulombs(2);
        var frequency = Frequency.FromHertz(5);

        ElectricCurrent electricCurrent = charge * frequency;
        ElectricCurrent reversed = frequency * charge;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsConductanceTimesVoltage()
    {
        var conductance = Conductance.FromSiemens(2);
        var voltage = Voltage.FromVolts(5);

        ElectricCurrent electricCurrent = conductance * voltage;
        ElectricCurrent reversed = voltage * conductance;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsCurrentDensityTimesArea()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        ElectricCurrent electricCurrent = currentDensity * area;
        ElectricCurrent reversed = area * currentDensity;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsLinearChargeDensityTimesVelocity()
    {
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        ElectricCurrent electricCurrent = linearChargeDensity * velocity;
        ElectricCurrent reversed = velocity * linearChargeDensity;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsMagneticFieldStrengthTimesLength()
    {
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(2);
        var length = Length.FromMeters(5);

        ElectricCurrent electricCurrent = magneticFieldStrength * length;
        ElectricCurrent reversed = length * magneticFieldStrength;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsChargeOverTime()
    {
        var charge = Charge.FromCoulombs(10);
        var time = Time.FromSeconds(5);

        ElectricCurrent electricCurrent = charge / time;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsEnergyOverMagneticFlux()
    {
        var energy = Energy.FromJoules(10);
        var magneticFlux = MagneticFlux.FromWebers(5);

        ElectricCurrent electricCurrent = energy / magneticFlux;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsForcePerLengthOverMagneticField()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(10);
        var magneticField = MagneticField.FromTeslas(5);

        ElectricCurrent electricCurrent = forcePerLength / magneticField;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsMagneticDipoleMomentOverArea()
    {
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(10);
        var area = Area.FromSquareMeters(5);

        ElectricCurrent electricCurrent = magneticDipoleMoment / area;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsMagneticFluxOverInductance()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var inductance = Inductance.FromHenries(5);

        ElectricCurrent electricCurrent = magneticFlux / inductance;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsPowerOverVoltage()
    {
        var power = Power.FromWatts(10);
        var voltage = Voltage.FromVolts(5);

        ElectricCurrent electricCurrent = power / voltage;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void ElectricCurrent_IsVoltageOverResistance()
    {
        var voltage = Voltage.FromVolts(10);
        var resistance = Resistance.FromOhms(5);

        ElectricCurrent electricCurrent = voltage / resistance;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void AsMagnetomotiveForce_KeepsTheValue()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        MagnetomotiveForce magnetomotiveForce = electricCurrent.AsMagnetomotiveForce();

        Assert.That(magnetomotiveForce.Amperes, Is.EqualTo(5.0));
    }

    [Test]
    public void ElectricCurrent_IsSusceptanceTimesVoltage()
    {
        var susceptance = Susceptance.FromSiemens(2);
        var voltage = Voltage.FromVolts(5);

        ElectricCurrent electricCurrent = susceptance * voltage;
        ElectricCurrent reversed = voltage * susceptance;

        Assert.Multiple(() =>
        {
            Assert.That(electricCurrent.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void ElectricCurrent_IsVoltageOverReactance()
    {
        var voltage = Voltage.FromVolts(10);
        var reactance = Reactance.FromOhms(5);

        ElectricCurrent electricCurrent = voltage / reactance;

        Assert.That(electricCurrent.Amperes, Is.EqualTo(2.0));
    }

    [Test]
    public void Current_IsCapacitanceTimesVoltageChangeRate()
    {
        var capacitance = Capacitance.FromFarads(2);
        var voltageChangeRate = VoltageChangeRate.FromVoltsPerSecond(5);

        ElectricCurrent current = capacitance * voltageChangeRate;
        ElectricCurrent reversed = voltageChangeRate * capacitance;

        Assert.Multiple(() =>
        {
            Assert.That(current.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Current_IsCurrentChangeRateTimesTime()
    {
        var currentChangeRate = CurrentChangeRate.FromAmperesPerSecond(2);
        var time = Time.FromSeconds(5);

        ElectricCurrent current = currentChangeRate * time;
        ElectricCurrent reversed = time * currentChangeRate;

        Assert.Multiple(() =>
        {
            Assert.That(current.Amperes, Is.EqualTo(10.0));
            Assert.That(reversed.Amperes, Is.EqualTo(10.0));
        });
    }
}
