using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class EnergyTests
{
    [Test]
    public void SIUnit_IsTheJoule()
    {
        var energy = Energy.FromJoules(5);

        Assert.Multiple(() =>
        {
            Assert.That(energy.Value, Is.EqualTo(5.0));
            Assert.That(energy.UnitSymbol, Is.EqualTo("J"));
            Assert.That(Energy.Symbol, Is.EqualTo("J"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterSquaredPerSecondSquared()
    {
        var energy = Energy.FromJoules(1);

        Assert.That(energy.BaseFormula, Is.EqualTo("kg·m²·s⁻²"));
    }

    [Test]
    public void Calorie_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromCalories(1).Joules, Is.EqualTo(4.184));
            Assert.That(Energy.FromJoules(1).Calories, Is.EqualTo(0.2390057361376673).Within(1e-13));
            Assert.That(Energy.Parse("1 cal", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4.184));
        });
    }

    [Test]
    public void Kilocalorie_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromKilocalories(1).Joules, Is.EqualTo(4184.0));
            Assert.That(Energy.FromJoules(1).Kilocalories, Is.EqualTo(0.0002390057361376673).Within(1e-16));
            Assert.That(Energy.Parse("1 kcal", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4184.0));
        });
    }

    [Test]
    public void WattHour_IsThreeThousandSixHundredJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromWattHours(1).Joules, Is.EqualTo(3600.0));
            Assert.That(Energy.FromJoules(1).WattHours, Is.EqualTo(0.0002777777777777778).Within(1e-16));
            Assert.That(Energy.Parse("1 W·h", CultureInfo.InvariantCulture).Joules, Is.EqualTo(3600.0));
        });
    }

    [Test]
    public void KilowattHour_IsThreePointSixMillionJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromKilowattHours(1).Joules, Is.EqualTo(3600000.0));
            Assert.That(Energy.FromJoules(1).KilowattHours, Is.EqualTo(2.7777777777777776e-7).Within(1e-19));
            Assert.That(Energy.Parse("1 kW·h", CultureInfo.InvariantCulture).Joules, Is.EqualTo(3600000.0));
        });
    }

    [Test]
    public void BritishThermalUnit_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromBritishThermalUnits(1).Joules, Is.EqualTo(1055.05585262));
            Assert.That(Energy.FromJoules(1).BritishThermalUnits, Is.EqualTo(0.0009478171203133172).Within(1e-16));
            Assert.That(Energy.Parse("1 BTU", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1055.05585262));
        });
    }

    [Test]
    public void Erg_IsATenMillionthOfAJoule()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromErgs(13).Joules, Is.EqualTo(1.3e-6));
            Assert.That(Energy.FromJoules(1).Ergs, Is.EqualTo(1e7));
            Assert.That(Energy.Parse("1 erg", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1e-7));
        });
    }

    [Test]
    public void Electronvolt_ConvertsToJoules()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromElectronvolts(1).Joules, Is.EqualTo(1.602176634e-19));
            Assert.That(Energy.FromJoules(1).Electronvolts, Is.EqualTo(6.241509074460762e18).Within(1e6));
            Assert.That(Energy.Parse("1 eV", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1.602176634e-19));
        });
    }

    [Test]
    public void Energy_IsAngularMomentumTimesAngularVelocity()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Energy energy = angularMomentum * angularVelocity;
        Energy reversed = angularVelocity * angularMomentum;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsElectricDipoleMomentTimesElectricField()
    {
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(2);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Energy energy = electricDipoleMoment * electricField;
        Energy reversed = electricField * electricDipoleMoment;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsEnergyDensityTimesVolume()
    {
        var energyDensity = EnergyDensity.FromJoulesPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        Energy energy = energyDensity * volume;
        Energy reversed = volume * energyDensity;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsEntropyTimesTemperature()
    {
        var entropy = Entropy.FromJoulesPerKelvin(2);
        var temperature = Temperature.FromKelvins(5);

        Energy energy = entropy * temperature;
        Energy reversed = temperature * entropy;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsForcePerLengthTimesArea()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(2);
        var area = Area.FromSquareMeters(5);

        Energy energy = forcePerLength * area;
        Energy reversed = area * forcePerLength;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsMagneticDipoleMomentTimesMagneticField()
    {
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(2);
        var magneticField = MagneticField.FromTeslas(5);

        Energy energy = magneticDipoleMoment * magneticField;
        Energy reversed = magneticField * magneticDipoleMoment;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsMagneticFluxTimesElectricCurrent()
    {
        var magneticFlux = MagneticFlux.FromWebers(2);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        Energy energy = magneticFlux * electricCurrent;
        Energy reversed = electricCurrent * magneticFlux;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsMassTimesSpecificEnergy()
    {
        var mass = Mass.FromKilograms(2);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Energy energy = mass * specificEnergy;
        Energy reversed = specificEnergy * mass;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsMolarEnergyTimesAmountOfSubstance()
    {
        var molarEnergy = MolarEnergy.FromJoulesPerMole(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Energy energy = molarEnergy * amountOfSubstance;
        Energy reversed = amountOfSubstance * molarEnergy;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsMomentumTimesVelocity()
    {
        var momentum = Momentum.FromNewtonSeconds(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        Energy energy = momentum * velocity;
        Energy reversed = velocity * momentum;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsPhysicalActionTimesFrequency()
    {
        var physicalAction = PhysicalAction.FromJouleSeconds(2);
        var frequency = Frequency.FromHertz(5);

        Energy energy = physicalAction * frequency;
        Energy reversed = frequency * physicalAction;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsPowerTimesTime()
    {
        var power = Power.FromWatts(2);
        var time = Time.FromSeconds(5);

        Energy energy = power * time;
        Energy reversed = time * power;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsPressureTimesVolume()
    {
        var pressure = Pressure.FromPascals(2);
        var volume = Volume.FromCubicMeters(5);

        Energy energy = pressure * volume;
        Energy reversed = volume * pressure;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsVoltageTimesCharge()
    {
        var voltage = Voltage.FromVolts(2);
        var charge = Charge.FromCoulombs(5);

        Energy energy = voltage * charge;
        Energy reversed = charge * voltage;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Energy_IsPowerOverFrequency()
    {
        var power = Power.FromWatts(10);
        var frequency = Frequency.FromHertz(5);

        Energy energy = power / frequency;

        Assert.That(energy.Joules, Is.EqualTo(2.0));
    }

    [Test]
    public void Kinetic_IsHalfTheMassTimesTheVelocitySquared()
    {
        var mass = Mass.FromKilograms(5);
        var velocity = Velocity.FromMetersPerSecond(2);

        Energy energy = Energy.Kinetic(mass, velocity);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void Rotational_IsHalfTheMomentOfInertiaTimesTheAngularVelocitySquared()
    {
        var momentOfInertia = MomentOfInertia.FromKilogramSquareMeters(5);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(2);

        Energy energy = Energy.Rotational(momentOfInertia, angularVelocity);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void OfCapacitor_IsHalfTheCapacitanceTimesTheVoltageSquared()
    {
        var capacitance = Capacitance.FromFarads(5);
        var voltage = Voltage.FromVolts(2);

        Energy energy = Energy.OfCapacitor(capacitance, voltage);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void OfInductor_IsHalfTheInductanceTimesTheCurrentSquared()
    {
        var inductance = Inductance.FromHenries(5);
        var current = ElectricCurrent.FromAmperes(2);

        Energy energy = Energy.OfInductor(inductance, current);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void OfSpring_IsHalfTheStiffnessTimesTheDeflectionSquared()
    {
        var stiffness = ForcePerLength.FromNewtonsPerMeter(5);
        var deflection = Length.FromMeters(2);

        Energy energy = Energy.OfSpring(stiffness, deflection);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void OfTorsionSpring_IsHalfTheStiffnessTimesTheTwistSquared()
    {
        var stiffness = TorsionalStiffness.FromNewtonMetersPerRadian(5);
        var twist = Angle.FromRadians(2);

        Energy energy = Energy.OfTorsionSpring(stiffness, twist);

        Assert.That(energy.Joules, Is.EqualTo(10.0));
    }

    [Test]
    public void AsHeat_KeepsTheValue()
    {
        var energy = Energy.FromJoules(5);

        Heat heat = energy.AsHeat();

        Assert.That(heat.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorque_KeepsTheValue()
    {
        var energy = Energy.FromJoules(5);

        Torque torque = energy.AsTorque();

        Assert.That(torque.NewtonMeters, Is.EqualTo(5.0));
    }

    [Test]
    public void AsTorsionalStiffness_KeepsTheValue()
    {
        var energy = Energy.FromJoules(5);

        TorsionalStiffness torsionalStiffness = energy.AsTorsionalStiffness();

        Assert.That(torsionalStiffness.NewtonMetersPerRadian, Is.EqualTo(5.0));
    }

    [Test]
    public void AsWork_KeepsTheValue()
    {
        var energy = Energy.FromJoules(5);

        Work work = energy.AsWork();

        Assert.That(work.Joules, Is.EqualTo(5.0));
    }

    [Test]
    public void FootPoundForce_IsAPoundForceAlongAFoot()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromFootPoundsForce(1).Joules, Is.EqualTo(1.3558179483314004));
            Assert.That(Energy.FromJoules(1).FootPoundsForce, Is.EqualTo(0.7375621492772654).Within(1e-15));
            Assert.That(Energy.Parse("1 ft·lbf", CultureInfo.InvariantCulture).Joules, Is.EqualTo(1.3558179483314004));
        });
    }

    [Test]
    public void Energy_IsRadiantExposureTimesArea()
    {
        var radiantExposure = RadiantExposure.FromJoulesPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        Energy energy = radiantExposure * area;
        Energy reversed = area * radiantExposure;

        Assert.Multiple(() =>
        {
            Assert.That(energy.Joules, Is.EqualTo(10.0));
            Assert.That(reversed.Joules, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void InternationalTableCalorie_IsNotTheThermochemicalOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Energy.FromInternationalTableCalories(1).Joules, Is.EqualTo(4.1868));
            Assert.That(Energy.FromJoules(8.3736).InternationalTableCalories, Is.EqualTo(2.0));
            Assert.That(Energy.Parse("1 cal(IT)", CultureInfo.InvariantCulture).Joules, Is.EqualTo(4.1868));
        });
    }
}
