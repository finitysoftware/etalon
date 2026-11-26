using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ChargeTests
{
    [Test]
    public void SIUnit_IsTheCoulomb()
    {
        var charge = Charge.FromCoulombs(5);

        Assert.Multiple(() =>
        {
            Assert.That(charge.Value, Is.EqualTo(5.0));
            Assert.That(charge.UnitSymbol, Is.EqualTo("C"));
            Assert.That(Charge.Symbol, Is.EqualTo("C"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondAmpere()
    {
        var charge = Charge.FromCoulombs(1);

        Assert.That(charge.BaseFormula, Is.EqualTo("s·A"));
    }

    [Test]
    public void AmpereHour_IsThreeThousandSixHundredCoulombs()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Charge.FromAmpereHours(1).Coulombs, Is.EqualTo(3600.0));
            Assert.That(Charge.FromCoulombs(1).AmpereHours, Is.EqualTo(0.0002777777777777778).Within(1e-16));
            Assert.That(Charge.Parse("1 A·h", CultureInfo.InvariantCulture).Coulombs, Is.EqualTo(3600.0));
        });
    }

    [Test]
    public void MilliampereHour_IsThreePointSixCoulombs()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Charge.FromMilliampereHours(1).Coulombs, Is.EqualTo(3.6));
            Assert.That(Charge.FromCoulombs(1).MilliampereHours, Is.EqualTo(0.2777777777777778).Within(1e-13));
            Assert.That(Charge.Parse("1 mA·h", CultureInfo.InvariantCulture).Coulombs, Is.EqualTo(3.6));
        });
    }

    [Test]
    public void Charge_IsCapacitanceTimesVoltage()
    {
        var capacitance = Capacitance.FromFarads(2);
        var voltage = Voltage.FromVolts(5);

        Charge charge = capacitance * voltage;
        Charge reversed = voltage * capacitance;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsChargeDensityTimesVolume()
    {
        var chargeDensity = ChargeDensity.FromCoulombsPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        Charge charge = chargeDensity * volume;
        Charge reversed = volume * chargeDensity;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsElectricCurrentTimesTime()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(2);
        var time = Time.FromSeconds(5);

        Charge charge = electricCurrent * time;
        Charge reversed = time * electricCurrent;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsElectricDisplacementTimesArea()
    {
        var electricDisplacement = ElectricDisplacement.FromCoulombsPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        Charge charge = electricDisplacement * area;
        Charge reversed = area * electricDisplacement;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsLinearChargeDensityTimesLength()
    {
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(2);
        var length = Length.FromMeters(5);

        Charge charge = linearChargeDensity * length;
        Charge reversed = length * linearChargeDensity;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsMolarChargeTimesAmountOfSubstance()
    {
        var molarCharge = MolarCharge.FromCoulombsPerMole(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Charge charge = molarCharge * amountOfSubstance;
        Charge reversed = amountOfSubstance * molarCharge;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsPermittivityTimesElectricFlux()
    {
        var permittivity = Permittivity.FromFaradsPerMeter(2);
        var electricFlux = ElectricFlux.FromVoltMeters(5);

        Charge charge = permittivity * electricFlux;
        Charge reversed = electricFlux * permittivity;

        Assert.Multiple(() =>
        {
            Assert.That(charge.Coulombs, Is.EqualTo(10.0));
            Assert.That(reversed.Coulombs, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Charge_IsElectricCurrentOverAngularVelocity()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Charge charge = electricCurrent / angularVelocity;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }

    [Test]
    public void Charge_IsElectricCurrentOverFrequency()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var frequency = Frequency.FromHertz(5);

        Charge charge = electricCurrent / frequency;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }

    [Test]
    public void Charge_IsElectricDipoleMomentOverLength()
    {
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(10);
        var length = Length.FromMeters(5);

        Charge charge = electricDipoleMoment / length;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }

    [Test]
    public void Charge_IsEnergyOverVoltage()
    {
        var energy = Energy.FromJoules(10);
        var voltage = Voltage.FromVolts(5);

        Charge charge = energy / voltage;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }

    [Test]
    public void Charge_IsForceOverElectricField()
    {
        var force = Force.FromNewtons(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Charge charge = force / electricField;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }

    [Test]
    public void Charge_IsWorkOverVoltage()
    {
        var work = Work.FromJoules(10);
        var voltage = Voltage.FromVolts(5);

        Charge charge = work / voltage;

        Assert.That(charge.Coulombs, Is.EqualTo(2.0));
    }
}
