using Etalon.Quantities;
using Un = UnitsNet;

namespace Etalon.Comparison.Tests.Formulas;

/// <summary>
/// Textbook results computed in each library as far as its types go. Where a library has no operator or formula for a
/// step, the step is written on its doubles, the way a user of that library would write it, and the test says so.
/// The exact results are worked out with fifty digits.
/// </summary>
[TestFixture]
public class TextbookFormulaTests
{
    [Test]
    public void KineticEnergy_OfTwoKilogramsAtThreeMetersPerSecond_IsNineJoulesInBoth()
    {
        var etalon = Energy.Kinetic(Mass.FromKilograms(2), Velocity.FromMetersPerSecond(3));
        var speed = Un.Speed.FromMetersPerSecond(3);
        Un.Energy unitsNet = 0.5 * (Un.Mass.FromKilograms(2) * (speed * speed));

        Assert.Multiple(() =>
        {
            Assert.That(etalon.Joules, Is.EqualTo(9.0));
            Assert.That(unitsNet.Joules, Is.EqualTo(9.0));
        });
    }

    [Test]
    public void OhmsLawAndPower_TwoAmperesThroughFiveOhms_AreTenVoltsAndTwentyWattsInBoth()
    {
        var current = ElectricCurrent.FromAmperes(2);
        Voltage voltage = current * Resistance.FromOhms(5);
        Power power = voltage * current;

        var unitsNetCurrent = Un.ElectricCurrent.FromAmperes(2);
        Un.ElectricPotential unitsNetVoltage = unitsNetCurrent * Un.ElectricResistance.FromOhms(5);
        Un.Power unitsNetPower = unitsNetVoltage * unitsNetCurrent;

        Assert.Multiple(() =>
        {
            Assert.That(voltage.Volts, Is.EqualTo(10.0));
            Assert.That(power.Watts, Is.EqualTo(20.0));
            Assert.That(unitsNetVoltage.Volts, Is.EqualTo(10.0));
            Assert.That(unitsNetPower.Watts, Is.EqualTo(20m));
        });
    }

    [Test]
    public void Wave_HalfAMeterAt680Hertz_Is340MetersPerSecond_AnOperatorInEtalon_DoublesInUnitsNet()
    {
        Velocity etalon = Wavelength.FromMeters(0.5) * Frequency.FromHertz(680);
        var unitsNet = Un.Speed.FromMetersPerSecond(Un.Length.FromMeters(0.5).Meters * Un.Frequency.FromHertz(680).Hertz);

        Assert.Multiple(() =>
        {
            Assert.That(etalon.MetersPerSecond, Is.EqualTo(340.0));
            Assert.That(unitsNet.MetersPerSecond, Is.EqualTo(340.0));
            Assert.That(Operators.Product(typeof(Un.Length), typeof(Un.Frequency)), Is.Null);
        });
    }

    [Test]
    public void InductiveReactance_OfPointOneHenryAt50Hertz_Is31Point416Ohms_ExactInEtalon_OffBy3e12InUnitsNet()
    {
        const double exact = 31.415926535897932384626433832795;
        Reactance etalon = Inductance.FromHenries(0.1) * Frequency.FromHertz(50).ToAngularVelocity();
        // No operator between an inductance and a frequency or a rotational speed: the user writes ω·L, with the 2π
        // that UnitsNet holds for a radian per second of a frequency.
        var unitsNet = Un.ElectricReactance.FromOhms(Un.Frequency.FromHertz(50).RadiansPerSecond * Un.ElectricInductance.FromHenries(0.1).Henries);

        Assert.Multiple(() =>
        {
            Assert.That(Precision.UlpsBetween(etalon.Ohms, exact), Is.EqualTo(1));
            Assert.That(unitsNet.Ohms, Is.EqualTo(31.415926536));
            Assert.That(Precision.RelativeError(unitsNet.Ohms, exact), Is.EqualTo(3.25e-12).Within(0.01e-12));
            Assert.That(Operators.Product(typeof(Un.ElectricInductance), typeof(Un.Frequency)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.ElectricInductance), typeof(Un.RotationalSpeed)), Is.Null);
        });
    }

    [Test]
    public void MotorPower_OfOneHundredNewtonMetersAt50RevolutionsPerSecond_Is31416Watts_ExactInEtalon_OffBy3e12InUnitsNet()
    {
        const double exact = 31415.926535897932384626433832795;
        Power etalon = Torque.FromNewtonMeters(100) * Frequency.FromHertz(50).ToAngularVelocity();
        Power etalonFromRpm = Torque.FromNewtonMeters(100) * AngularVelocity.FromRevolutionsPerMinute(3000);
        // UnitsNet has power / torque and power / rotational speed, and not their product.
        var unitsNet = Un.Torque.FromNewtonMeters(100).NewtonMeters * Un.RotationalSpeed.FromRevolutionsPerSecond(50).RadiansPerSecond;
        Un.RotationalSpeed backwards = Un.Power.FromWatts(exact) / Un.Torque.FromNewtonMeters(100);

        Assert.Multiple(() =>
        {
            Assert.That(etalon.Watts, Is.EqualTo(exact));
            Assert.That(etalonFromRpm.Watts, Is.EqualTo(exact));
            Assert.That(unitsNet, Is.EqualTo(31415.926536));
            Assert.That(Precision.RelativeError(unitsNet, exact), Is.EqualTo(3.25e-12).Within(0.01e-12));
            Assert.That(backwards.RevolutionsPerSecond, Is.EqualTo(49.999999999837499));
            Assert.That(Operators.Product(typeof(Un.Torque), typeof(Un.RotationalSpeed)), Is.Null);
            Assert.That(Operators.Product(typeof(Un.RotationalSpeed), typeof(Un.Torque)), Is.Null);
            Assert.That(Operators.Quotient(typeof(Un.Power), typeof(Un.Torque)), Is.EqualTo(typeof(Un.RotationalSpeed)));
        });
    }

    [Test]
    public void IdealGas_OneMoleAt273Point15KelvinsIn22Point4Liters_AFormulaInEtalon_DoublesAndAHandTypedRInUnitsNet()
    {
        const double exact = 101388.19036377488866071428571;
        var etalon = Pressure.OfIdealGas(AmountOfSubstance.FromMoles(1), Temperature.FromKelvins(273.15), Volume.FromLiters(22.4));
        // UnitsNet has no gas constant: R = N_A·k is typed in by the user.
        const double gasConstant = 8.314462618153240;
        var unitsNet = Un.Pressure.FromPascals(
            Un.AmountOfSubstance.FromMoles(1).Moles * gasConstant * Un.Temperature.FromKelvins(273.15).Kelvins / Un.Volume.FromLiters(22.4).CubicMeters);

        Assert.Multiple(() =>
        {
            Assert.That(Precision.UlpsBetween(etalon.Pascals, exact), Is.EqualTo(1));
            Assert.That(Precision.UlpsBetween(unitsNet.Pascals, exact), Is.EqualTo(1));
        });
    }

    [Test]
    public void Coulomb_TwoMicrocoulombsTenCentimetersApart_AFormulaInEtalon_DoublesAndAHandTypedEpsilonInUnitsNet()
    {
        const double exact = 0.89875517861707986704812006225;
        var charge = Charge.FromMicrocoulombs(1);
        var etalon = Force.BetweenCharges(charge, charge, Length.FromCentimeters(10));
        // UnitsNet has a permittivity type and no vacuum permittivity in it.
        const double vacuumPermittivity = 8.8541878188e-12;
        var unitsNetCharge = Un.ElectricCharge.FromMicrocoulombs(1).Coulombs;
        var distance = Un.Length.FromCentimeters(10).Meters;
        var unitsNet = Un.Force.FromNewtons(unitsNetCharge * unitsNetCharge / (4 * Math.PI * vacuumPermittivity * distance * distance));

        Assert.Multiple(() =>
        {
            Assert.That(Precision.UlpsBetween(etalon.Newtons, exact), Is.EqualTo(1));
            Assert.That(Precision.UlpsBetween(unitsNet.Newtons, exact), Is.EqualTo(2));
        });
    }

    [Test]
    public void NamedFormulas_Etalon54_UnitsNet15()
    {
        Assert.Multiple(() =>
        {
            Assert.That(NamedFormulas(UnitConversion.QuantityTypes), Has.Length.EqualTo(54));
            Assert.That(NamedFormulas(Un.Quantity.Infos.Select(info => info.ValueType)), Is.EquivalentTo(new[]
            {
                "AmountOfSubstance.FromMass", "AmplitudeRatio.FromElectricPotential", "Area.FromCircleDiameter", "Area.FromCircleRadius",
                "EnergyDensity.CombustionEnergy", "Force.FromPressureByArea", "Force.FromMassByAcceleration", "Mass.FromGravitationalForce",
                "MassConcentration.FromMolarity", "MassConcentration.FromVolumeConcentration", "MassFraction.FromMasses",
                "Molarity.FromVolumeConcentration", "PowerRatio.FromPower", "VolumeConcentration.FromVolumes", "VolumeConcentration.FromMolarity",
            }));
        });
    }

    // A static method of a quantity, other than an operator, that takes a quantity: Energy.Kinetic(mass, velocity).
    // Factories take a number and parsing a text, so neither counts, and neither do Etalon's Min and Max.
    private static string[] NamedFormulas(IEnumerable<Type> quantities)
    {
        var set = quantities.ToHashSet();

        return set
            .SelectMany(type => type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            .Where(method => !method.IsSpecialName && method.Name is not ("Min" or "Max") && set.Contains(method.ReturnType)
                && method.GetParameters().Any(parameter => set.Contains(parameter.ParameterType)))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}")
            .Distinct()
            .ToArray();
    }
}
