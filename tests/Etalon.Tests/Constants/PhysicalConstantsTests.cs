using Etalon.Quantities;

namespace Etalon.Tests.Constants;

[TestFixture]
public class PhysicalConstantsTests
{
    [Test]
    public void ConstantsThatDefineTheSI_HaveTheirExactValues()
    {
        Assert.Multiple(() =>
        {
            Assert.That(PhysicalConstants.SpeedOfLight, Is.EqualTo(Velocity.FromMetersPerSecond(299792458)));
            Assert.That(PhysicalConstants.PlanckConstant, Is.EqualTo(PhysicalAction.FromJouleSeconds(6.62607015e-34)));
            Assert.That(PhysicalConstants.ElementaryCharge, Is.EqualTo(Charge.FromCoulombs(1.602176634e-19)));
            Assert.That(PhysicalConstants.BoltzmannConstant, Is.EqualTo(Entropy.FromJoulesPerKelvin(1.380649e-23)));
        });
    }

    [Test]
    public void ReducedPlanckConstant_IsThePlanckConstantOverTwoPi()
    {
        var reduced = PhysicalConstants.ReducedPlanckConstant;

        Assert.Multiple(() =>
        {
            Assert.That(reduced, Is.EqualTo(PhysicalConstants.PlanckConstant.ToAngularMomentum()));
            Assert.That(reduced.NewtonMeterSeconds, Is.EqualTo(1.054571817e-34).Within(1e-42));
        });
    }

    [Test]
    public void MolarGasConstant_IsTheAvogadroConstantTimesTheBoltzmannConstant()
    {
        var gasConstant = PhysicalConstants.MolarGasConstant;

        Assert.Multiple(() =>
        {
            Assert.That(gasConstant, Is.EqualTo(MolarEntropy.FromJoulesPerMoleKelvin(6.02214076e23 * 1.380649e-23)));
            Assert.That(gasConstant.JoulesPerMoleKelvin, Is.EqualTo(8.314462618).Within(1e-9));
        });
    }

    [Test]
    public void FaradayConstant_IsTheAvogadroConstantTimesTheElementaryCharge()
    {
        var faraday = PhysicalConstants.FaradayConstant;

        Assert.Multiple(() =>
        {
            Assert.That(faraday, Is.EqualTo(MolarCharge.FromCoulombsPerMole(6.02214076e23 * 1.602176634e-19)));
            Assert.That(faraday.CoulombsPerMole, Is.EqualTo(96485.33212).Within(1e-5));
        });
    }

    [Test]
    public void ParticleMasses_HaveTheirCodata2022Values()
    {
        Mass electron = PhysicalConstants.ElectronMass;
        Mass proton = PhysicalConstants.ProtonMass;
        Mass neutron = PhysicalConstants.NeutronMass;
        Mass atomicMassConstant = PhysicalConstants.AtomicMassConstant;

        Assert.Multiple(() =>
        {
            Assert.That(electron.Value, Is.EqualTo(9.1093837139e-31));
            Assert.That(proton.Value, Is.EqualTo(1.67262192595e-27));
            Assert.That(neutron.Value, Is.EqualTo(1.67492750056e-27));
            Assert.That(atomicMassConstant.Value, Is.EqualTo(1.66053906892e-27));
        });
    }

    [Test]
    public void ParticleMasses_AgreeWithTheRatiosThatAreKnown()
    {
        var protonToElectron = PhysicalConstants.ProtonMass / PhysicalConstants.ElectronMass;
        var kilogramsPerMole = PhysicalConstants.AtomicMassConstant.Kilograms * PhysicalConstants.AvogadroConstant;

        Assert.Multiple(() =>
        {
            Assert.That(protonToElectron, Is.EqualTo(1836.152673426).Within(1e-6));
            Assert.That(kilogramsPerMole, Is.EqualTo(0.001).Within(1e-11));
        });
    }

    [Test]
    public void ConstantsThatNoQuantityIs_AreNumbersInSIUnits()
    {
        Assert.Multiple(() =>
        {
            Assert.That(PhysicalConstants.GravitationalConstant, Is.EqualTo(6.67430e-11));
            Assert.That(PhysicalConstants.StefanBoltzmannConstant, Is.EqualTo(5.6703744191844294e-8));
            Assert.That(PhysicalConstants.AvogadroConstant, Is.EqualTo(6.02214076e23));
        });
    }

    [Test]
    public void LuminousEfficacyAt540Terahertz_IsTheConstantThatDefinesTheCandela()
    {
        var efficacy = PhysicalConstants.LuminousEfficacyAt540Terahertz;

        LuminousFlux flux = efficacy * Power.FromWatts(2);

        Assert.Multiple(() =>
        {
            Assert.That(efficacy, Is.EqualTo(LuminousEfficacy.FromLumensPerWatt(683)));
            Assert.That(flux.Lumens, Is.EqualTo(1366.0));
        });
    }

    [Test]
    public void AtomicConstants_HaveTheirCodata2022Values()
    {
        Length bohrRadius = PhysicalConstants.BohrRadius;
        Wavenumber rydberg = PhysicalConstants.RydbergConstant;

        Assert.Multiple(() =>
        {
            Assert.That(bohrRadius.Value, Is.EqualTo(5.29177210544e-11));
            Assert.That(rydberg.Value, Is.EqualTo(10973731.568157));
        });
    }

    [Test]
    public void MagneticFluxQuantum_IsThePlanckConstantOverTwoElementaryCharges()
    {
        MagneticFlux fluxQuantum = PhysicalConstants.MagneticFluxQuantum;

        Assert.Multiple(() =>
        {
            Assert.That(fluxQuantum.Value, Is.EqualTo(6.62607015e-34 / (2 * 1.602176634e-19)));
            Assert.That(fluxQuantum.Webers, Is.EqualTo(2.067833848e-15).Within(1e-24));
        });
    }

    [Test]
    public void VacuumImpedance_IsThePermeabilityTimesTheSpeedOfLight()
    {
        Resistance impedance = PhysicalConstants.VacuumImpedance;

        Assert.Multiple(() =>
        {
            Assert.That(impedance.Value, Is.EqualTo(1.25663706127e-6 * 299792458.0));
            Assert.That(impedance.Ohms, Is.EqualTo(376.730313412).Within(1e-9));
        });
    }

    [Test]
    public void WienConstant_IsANumberInMeterKelvins()
    {
        Assert.That(PhysicalConstants.WienConstant, Is.EqualTo(2.897771955e-3).Within(1e-12));
    }

    [Test]
    public void ConventionalConstants_HaveTheirAgreedValues()
    {
        Assert.Multiple(() =>
        {
            Assert.That(PhysicalConstants.StandardGravity, Is.EqualTo(Acceleration.FromMetersPerSecondSquared(9.80665)));
            Assert.That(PhysicalConstants.StandardAtmosphere, Is.EqualTo(Pressure.FromAtmospheres(1)));
        });
    }

    [Test]
    public void VacuumConstants_HaveTheirCodata2022Values()
    {
        Assert.Multiple(() =>
        {
            Assert.That(PhysicalConstants.VacuumPermittivity, Is.EqualTo(Permittivity.FromFaradsPerMeter(8.8541878188e-12)));
            Assert.That(PhysicalConstants.VacuumPermeability, Is.EqualTo(Permeability.FromHenriesPerMeter(1.25663706127e-6)));
        });
    }

    [Test]
    public void VacuumConstants_GiveTheSpeedOfLight()
    {
        var permittivity = PhysicalConstants.VacuumPermittivity.FaradsPerMeter;
        var permeability = PhysicalConstants.VacuumPermeability.HenriesPerMeter;

        var speed = 1 / Math.Sqrt(permittivity * permeability);

        Assert.That(speed, Is.EqualTo(PhysicalConstants.SpeedOfLight.MetersPerSecond).Within(0.1));
    }

    [Test]
    public void PlanckConstantTimesAFrequency_IsTheEnergyOfAPhoton()
    {
        var frequency = Frequency.FromHertz(5e14);

        Energy energy = PhysicalConstants.PlanckConstant * frequency;

        Assert.That(energy.Joules, Is.EqualTo(6.62607015e-34 * 5e14));
    }

    [Test]
    public void BoltzmannConstantTimesATemperature_IsAnEnergy()
    {
        var temperature = Temperature.FromKelvins(300);

        Energy energy = PhysicalConstants.BoltzmannConstant * temperature;

        Assert.That(energy.Joules, Is.EqualTo(1.380649e-23 * 300));
    }
}
