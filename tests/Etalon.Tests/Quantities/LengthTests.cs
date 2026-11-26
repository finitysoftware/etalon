using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class LengthTests
{
    [Test]
    public void SIUnit_IsTheMeter()
    {
        var length = Length.FromMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(length.Value, Is.EqualTo(5.0));
            Assert.That(length.UnitSymbol, Is.EqualTo("m"));
            Assert.That(Length.Symbol, Is.EqualTo("m"));
        });
    }

    [Test]
    public void BaseFormula_IsMeter()
    {
        var length = Length.FromMeters(1);

        Assert.That(length.BaseFormula, Is.EqualTo("m"));
    }

    [Test]
    public void Mile_ConvertsToMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMiles(1).Meters, Is.EqualTo(1609.344));
            Assert.That(Length.FromMeters(1).Miles, Is.EqualTo(0.0006213711922373339).Within(1e-16));
            Assert.That(Length.Parse("1 mi", CultureInfo.InvariantCulture).Meters, Is.EqualTo(1609.344));
        });
    }

    [Test]
    public void Yard_ConvertsToMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromYards(1).Meters, Is.EqualTo(0.9144));
            Assert.That(Length.FromMeters(1).Yards, Is.EqualTo(1.0936132983377078).Within(1e-12));
            Assert.That(Length.Parse("1 yd", CultureInfo.InvariantCulture).Meters, Is.EqualTo(0.9144));
        });
    }

    [Test]
    public void Foot_ConvertsToMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromFeet(1).Meters, Is.EqualTo(0.3048));
            Assert.That(Length.FromMeters(1).Feet, Is.EqualTo(3.2808398950131235).Within(1e-12));
            Assert.That(Length.Parse("1 ft", CultureInfo.InvariantCulture).Meters, Is.EqualTo(0.3048));
        });
    }

    [Test]
    public void Inch_IsTwentyFivePointFourMillimeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromInches(1).Meters, Is.EqualTo(0.0254));
            Assert.That(Length.FromMeters(1).Inches, Is.EqualTo(39.37007874015748).Within(1e-11));
            Assert.That(Length.Parse("1 in", CultureInfo.InvariantCulture).Meters, Is.EqualTo(0.0254));
        });
    }

    [Test]
    public void AstronomicalUnit_IsItsDefiningNumberOfMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromAstronomicalUnits(1).Meters, Is.EqualTo(149597870700.0));
            Assert.That(Length.FromMeters(299195741400.0).AstronomicalUnits, Is.EqualTo(2.0));
            Assert.That(Length.Parse("1 au", CultureInfo.InvariantCulture).Meters, Is.EqualTo(149597870700.0));
        });
    }

    [Test]
    public void NauticalMile_IsEighteenHundredFiftyTwoMeters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromNauticalMiles(1).Meters, Is.EqualTo(1852.0));
            Assert.That(Length.FromMeters(1).NauticalMiles, Is.EqualTo(0.0005399568034557236).Within(1e-16));
            Assert.That(Length.Parse("1 nmi", CultureInfo.InvariantCulture).Meters, Is.EqualTo(1852.0));
        });
    }

    [Test]
    public void Millimeter_IsExactlyAThousandthOfAMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMillimeters(9).Meters, Is.EqualTo(0.009));
            Assert.That(Length.FromMillimeters(9), Is.EqualTo(Length.FromMeters(0.009)));
            Assert.That(Length.FromMeters(0.009).Millimeters, Is.EqualTo(9.0));
            Assert.That(Length.FromDecimeters(3).Meters, Is.EqualTo(0.3));
            Assert.That(Length.FromMicrometers(5).Meters, Is.EqualTo(0.000005));
        });
    }

    [Test]
    public void Angstrom_IsATenthOfANanometer()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromAngstroms(1).Meters, Is.EqualTo(1e-10));
            Assert.That(Length.FromMeters(1).Angstroms, Is.EqualTo(1e10));
            Assert.That(Length.Parse("1 Å", CultureInfo.InvariantCulture).Meters, Is.EqualTo(1e-10));
        });
    }

    [Test]
    public void Length_IsAngleTimesLength()
    {
        var angle = Angle.FromRadians(2);
        var radius = Length.FromMeters(5);

        Length length = angle * radius;
        Length reversed = radius * angle;

        Assert.Multiple(() =>
        {
            Assert.That(length.Meters, Is.EqualTo(10.0));
            Assert.That(reversed.Meters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Length_IsVelocityTimesTime()
    {
        var velocity = Velocity.FromMetersPerSecond(2);
        var time = Time.FromSeconds(5);

        Length length = velocity * time;
        Length reversed = time * velocity;

        Assert.Multiple(() =>
        {
            Assert.That(length.Meters, Is.EqualTo(10.0));
            Assert.That(reversed.Meters, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Length_IsANumberOverCurvature()
    {
        var curvature = Curvature.FromReciprocalMeters(4);

        Length length = 1 / curvature;

        Assert.That(length.Meters, Is.EqualTo(0.25));
    }

    [Test]
    public void Length_IsAccelerationOverAngularAcceleration()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(10);
        var angularAcceleration = AngularAcceleration.FromRadiansPerSecondSquared(5);

        Length length = acceleration / angularAcceleration;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsAngleOverAngularWavenumber()
    {
        var angle = Angle.FromRadians(10);
        var angularWavenumber = AngularWavenumber.FromRadiansPerMeter(5);

        Length length = angle / angularWavenumber;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsAngleOverCurvature()
    {
        var angle = Angle.FromRadians(10);
        var curvature = Curvature.FromReciprocalMeters(5);

        Length length = angle / curvature;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsAngularMomentumOverMomentum()
    {
        var angularMomentum = AngularMomentum.FromNewtonMeterSeconds(10);
        var momentum = Momentum.FromNewtonSeconds(5);

        Length length = angularMomentum / momentum;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsAreaDensityOverDensity()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(10);
        var density = Density.FromKilogramsPerCubicMeter(5);

        Length length = areaDensity / density;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsAreaOverLength()
    {
        var area = Area.FromSquareMeters(10);
        var width = Length.FromMeters(5);

        Length length = area / width;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsChargeOverLinearChargeDensity()
    {
        var charge = Charge.FromCoulombs(10);
        var linearChargeDensity = LinearChargeDensity.FromCoulombsPerMeter(5);

        Length length = charge / linearChargeDensity;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsElectricCurrentOverMagneticFieldStrength()
    {
        var electricCurrent = ElectricCurrent.FromAmperes(10);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        Length length = electricCurrent / magneticFieldStrength;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsElectricDipoleMomentOverCharge()
    {
        var electricDipoleMoment = ElectricDipoleMoment.FromCoulombMeters(10);
        var charge = Charge.FromCoulombs(5);

        Length length = electricDipoleMoment / charge;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsEnergyOverForce()
    {
        var energy = Energy.FromJoules(10);
        var force = Force.FromNewtons(5);

        Length length = energy / force;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsForceOverForcePerLength()
    {
        var force = Force.FromNewtons(10);
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(5);

        Length length = force / forcePerLength;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsLengthOverAngle()
    {
        var arc = Length.FromMeters(10);
        var angle = Angle.FromRadians(5);

        Length length = arc / angle;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsMassOverLinearMassDensity()
    {
        var mass = Mass.FromKilograms(10);
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(5);

        Length length = mass / linearMassDensity;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsSecondMomentOfAreaOverSectionModulus()
    {
        var secondMomentOfArea = SecondMomentOfArea.FromMetersToTheFourth(10);
        var sectionModulus = SectionModulus.FromCubicMeters(5);

        Length length = secondMomentOfArea / sectionModulus;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsSpecificEnergyOverAcceleration()
    {
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Length length = specificEnergy / acceleration;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsTorqueOverForce()
    {
        var torque = Torque.FromNewtonMeters(10);
        var force = Force.FromNewtons(5);

        Length length = torque / force;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsVelocityOverAngularVelocity()
    {
        var velocity = Velocity.FromMetersPerSecond(10);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Length length = velocity / angularVelocity;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsVoltageOverElectricField()
    {
        var voltage = Voltage.FromVolts(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Length length = voltage / electricField;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsVolumeOverArea()
    {
        var volume = Volume.FromCubicMeters(10);
        var area = Area.FromSquareMeters(5);

        Length length = volume / area;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsWorkOverForce()
    {
        var work = Work.FromJoules(10);
        var force = Force.FromNewtons(5);

        Length length = work / force;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsTheSquareRootOfArea()
    {
        var area = Area.FromSquareMeters(25);

        Length length = area.Sqrt();

        Assert.That(length.Meters, Is.EqualTo(5.0));
    }

    [Test]
    public void TravelledFromRest_IsHalfTheAccelerationTimesTheTimeSquared()
    {
        var acceleration = Acceleration.FromMetersPerSecondSquared(2);
        var time = Time.FromSeconds(5);

        Length distance = Length.TravelledFromRest(acceleration, time);

        Assert.That(distance.Meters, Is.EqualTo(25.0));
    }

    [Test]
    public void Mil_IsAThousandthOfAnInch()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMils(1).Meters, Is.EqualTo(2.54e-5));
            Assert.That(Length.FromMeters(0.0254).Mils, Is.EqualTo(1000.0).Within(1e-10));
            Assert.That(Length.Parse("1 mil", CultureInfo.InvariantCulture).Meters, Is.EqualTo(2.54e-5));
        });
    }

    [Test]
    public void LightYear_IsAJulianYearAtTheSpeedOfLight()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromLightYears(1).Meters, Is.EqualTo(9460730472580800.0));
            Assert.That(Length.FromMeters(18921460945161600.0).LightYears, Is.EqualTo(2.0));
            Assert.That(Length.Parse("1 ly", CultureInfo.InvariantCulture).Meters, Is.EqualTo(9460730472580800.0));
        });
    }

    [Test]
    public void Parsec_IsItsDefiningNumberOfAstronomicalUnits()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromParsecs(1).Meters, Is.EqualTo(3.085677581491367e16));
            Assert.That(Length.FromMeters(3.085677581491367e16).Parsecs, Is.EqualTo(1.0));
            Assert.That(Length.Parse("1 pc", CultureInfo.InvariantCulture).Meters, Is.EqualTo(3.085677581491367e16));
        });
    }

    [Test]
    public void Length_IsTemperatureDifferenceOverTemperatureGradient()
    {
        var temperatureDifference = TemperatureDifference.FromKelvins(10);
        var temperatureGradient = TemperatureGradient.FromKelvinsPerMeter(5);

        Length length = temperatureDifference / temperatureGradient;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }

    [Test]
    public void Length_IsPressureOverSpecificWeight()
    {
        var pressure = Pressure.FromPascals(10);
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(5);

        Length length = pressure / specificWeight;

        Assert.That(length.Meters, Is.EqualTo(2.0));
    }
}
