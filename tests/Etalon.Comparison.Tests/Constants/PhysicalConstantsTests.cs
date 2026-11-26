using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Constants;

/// <summary>
/// The constants against the CODATA 2022 adjustment, as NIST lists it at physics.nist.gov/constants (read on
/// 2026-11-26). Where CODATA prints an exact value with "…", the value here is worked out from the defining constants
/// with sixty digits.
/// </summary>
[TestFixture]
public class PhysicalConstantsTests
{
    public sealed record Codata(string Name, Func<double> Etalon, string Value, long EtalonUlps)
    {
        public override string ToString() => Name;
    }

    private static readonly Codata[] Codata2022 =
    [
        new("speed of light in vacuum", () => PhysicalConstants.SpeedOfLight.Value, "299792458", 0),
        new("Planck constant", () => PhysicalConstants.PlanckConstant.Value, "6.62607015e-34", 0),
        new("reduced Planck constant", () => PhysicalConstants.ReducedPlanckConstant.Value, "1.05457181764615639126242800330228074472e-34", 0),
        new("elementary charge", () => PhysicalConstants.ElementaryCharge.Value, "1.602176634e-19", 0),
        new("Boltzmann constant", () => PhysicalConstants.BoltzmannConstant.Value, "1.380649e-23", 0),
        new("Avogadro constant", () => PhysicalConstants.AvogadroConstant, "6.02214076e23", 0),
        new("luminous efficacy", () => PhysicalConstants.LuminousEfficacyAt540Terahertz.Value, "683", 0),
        new("molar gas constant", () => PhysicalConstants.MolarGasConstant.Value, "8.31446261815324", 0),
        new("Faraday constant", () => PhysicalConstants.FaradayConstant.Value, "96485.3321233100184", 0),
        new("mag. flux quantum", () => PhysicalConstants.MagneticFluxQuantum.Value, "2.06783384846192932308111541214749734017e-15", 0),
        new("Stefan-Boltzmann constant", () => PhysicalConstants.StefanBoltzmannConstant, "5.67037441918442945397099673188923087584e-8", 0),
        new("Wien wavelength displacement law constant", () => PhysicalConstants.WienConstant, "2.89777195518517266147860544809288472683e-3", 0),
        new("electron mass", () => PhysicalConstants.ElectronMass.Value, "9.1093837139e-31", 0),
        new("proton mass", () => PhysicalConstants.ProtonMass.Value, "1.67262192595e-27", 0),
        new("neutron mass", () => PhysicalConstants.NeutronMass.Value, "1.67492750056e-27", 0),
        new("atomic mass constant", () => PhysicalConstants.AtomicMassConstant.Value, "1.66053906892e-27", 0),
        new("Bohr radius", () => PhysicalConstants.BohrRadius.Value, "5.29177210544e-11", 0),
        new("Rydberg constant", () => PhysicalConstants.RydbergConstant.Value, "10973731.568157", 0),
        new("Newtonian constant of gravitation", () => PhysicalConstants.GravitationalConstant, "6.67430e-11", 0),
        new("vacuum electric permittivity", () => PhysicalConstants.VacuumPermittivity.Value, "8.8541878188e-12", 0),
        new("vacuum mag. permeability", () => PhysicalConstants.VacuumPermeability.Value, "1.25663706127e-6", 0),
        new("characteristic impedance of vacuum", () => PhysicalConstants.VacuumImpedance.Value, "376.730313412", 527),
        new("standard acceleration of gravity", () => PhysicalConstants.StandardGravity.Value, "9.80665", 0),
        new("standard atmosphere", () => PhysicalConstants.StandardAtmosphere.Value, "101325", 0),
    ];

    private static IEnumerable<TestCaseData> Cases() =>
        Codata2022.Select(constant => new TestCaseData(constant).SetArgDisplayNames(constant.Name));

    [TestCaseSource(nameof(Cases))]
    public void EtalonConstant_IsTheCodata2022Value_ToTheMeasuredNumberOfUlps(Codata constant)
    {
        Assert.That(Precision.UlpsBetween(constant.Etalon(), Precision.Exact(constant.Value)), Is.EqualTo(constant.EtalonUlps));
    }

    [Test]
    public void VacuumImpedance_IsMuZeroTimesC_WhichCodataPrintsRoundedToItsUncertainty()
    {
        var etalon = PhysicalConstants.VacuumImpedance.Ohms;

        Assert.Multiple(() =>
        {
            Assert.That(etalon, Is.EqualTo(1.25663706127e-6 * 299792458.0));
            Assert.That(Precision.RelativeError(etalon, 376.730313412), Is.LessThan(1e-13));
            // CODATA 2022: 376.730 313 412(59) Ω, a relative standard uncertainty of 1.6·10⁻¹⁰.
            Assert.That(Math.Abs(etalon - 376.730313412), Is.LessThan(0.000000059));
        });
    }

    [Test]
    public void Etalon_Ships24Constants_AllOfThemCompared()
    {
        var shipped = typeof(PhysicalConstants).GetProperties().Length + typeof(PhysicalConstants).GetFields().Length;

        Assert.That(shipped, Is.EqualTo(Codata2022.Length));
    }

    [Test]
    public void UnitsNet_ShipsNoConstants()
    {
        var types = typeof(Un.Length).Assembly.GetExportedTypes().Where(type => type.Name.Contains("Constant", StringComparison.Ordinal));

        Assert.That(types, Is.Empty);
    }

    [Test]
    public void UnitsNet_HoldsTheElectronvoltOfCodata2010_InEveryUnitBuiltOnIt()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Energy.FromElectronVolts(1).Joules, Is.EqualTo(1.602176565e-19));
            Assert.That(Un.Energy.FromMegaelectronVolts(1).Joules, Is.EqualTo(1.602176565e-13));
            Assert.That(Energy.FromElectronvolts(1).Joules, Is.EqualTo(PhysicalConstants.ElementaryCharge.Coulombs));
        });
    }

    [Test]
    public void StandardGravity_IsInTheKilogramForceOfBoth()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Un.Force.FromKilogramsForce(1).Newtons, Is.EqualTo(9.80665));
            Assert.That(Force.FromKilogramsForce(1).Newtons, Is.EqualTo(PhysicalConstants.StandardGravity.MetersPerSecondSquared));
        });
    }

    [Test]
    public void TheUnitsOfAstronomy_AreExactInEtalon_AndTwoOfThemAreRoundedInUnitsNet()
    {
        Assert.Multiple(() =>
        {
            // IAU 2012, exact.
            Assert.That(Un.Length.FromAstronomicalUnits(1).Meters, Is.EqualTo(149597870700.0));
            Assert.That(Length.FromAstronomicalUnits(1).Meters, Is.EqualTo(149597870700.0));
            // A Julian year at the speed of light is 9 460 730 472 580 800 m exactly.
            Assert.That(Length.FromLightYears(1).Meters, Is.EqualTo(9460730472580800.0));
            Assert.That(Un.Length.FromLightYears(1).Meters, Is.EqualTo(9460730472580000.0));
            Assert.That(Precision.RelativeError(Un.Length.FromLightYears(1).Meters, 9460730472580800.0), Is.EqualTo(8.46e-14).Within(0.01e-14));
            // 648 000/π astronomical units is 30 856 775 814 913 673 m.
            Assert.That(Length.FromParsecs(1).Meters, Is.EqualTo(30856775814913673.0));
            Assert.That(Precision.RelativeError(Un.Length.FromParsecs(1).Meters, 30856775814913673.0), Is.EqualTo(6.84e-11).Within(0.01e-11));
            Assert.That(Un.Mass.FromEarthMasses(1).Kilograms, Is.EqualTo(5.9722e24));
            Assert.That(Un.Mass.FromSolarMasses(1).Kilograms, Is.EqualTo(1.98947e30));

            Assert.That(UnitConversion.GetUnits(typeof(Mass)).Select(unit => unit.Name),
                Has.None.Contains("EarthMass").And.None.Contains("SolarMass"));
        });
    }
}
