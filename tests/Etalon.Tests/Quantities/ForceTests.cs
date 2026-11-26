using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ForceTests
{
    [Test]
    public void SIUnit_IsTheNewton()
    {
        var force = Force.FromNewtons(5);

        Assert.Multiple(() =>
        {
            Assert.That(force.Value, Is.EqualTo(5.0));
            Assert.That(force.UnitSymbol, Is.EqualTo("N"));
            Assert.That(Force.Symbol, Is.EqualTo("N"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterPerSecondSquared()
    {
        var force = Force.FromNewtons(1);

        Assert.That(force.BaseFormula, Is.EqualTo("kg·m·s⁻²"));
    }

    [Test]
    public void PoundForce_ConvertsToNewtons()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Force.FromPoundsForce(1).Newtons, Is.EqualTo(4.4482216152605));
            Assert.That(Force.FromNewtons(1).PoundsForce, Is.EqualTo(0.22480894309971047).Within(1e-13));
            Assert.That(Force.Parse("1 lbf", CultureInfo.InvariantCulture).Newtons, Is.EqualTo(4.4482216152605));
        });
    }

    [Test]
    public void KilogramForce_ConvertsToNewtons()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Force.FromKilogramsForce(1).Newtons, Is.EqualTo(9.80665));
            Assert.That(Force.FromNewtons(1).KilogramsForce, Is.EqualTo(0.10197162129779283).Within(1e-13));
            Assert.That(Force.Parse("1 kgf", CultureInfo.InvariantCulture).Newtons, Is.EqualTo(9.80665));
        });
    }

    [Test]
    public void Dyne_IsAHundredThousandthOfANewton()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Force.FromDynes(1).Newtons, Is.EqualTo(1e-5));
            Assert.That(Force.FromNewtons(1).Dynes, Is.EqualTo(1e5).Within(1e-7));
            Assert.That(Force.Parse("1 dyn", CultureInfo.InvariantCulture).Newtons, Is.EqualTo(1e-5));
        });
    }

    [Test]
    public void Force_IsChargeTimesElectricField()
    {
        var charge = Charge.FromCoulombs(2);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Force force = charge * electricField;
        Force reversed = electricField * charge;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsForcePerLengthTimesLength()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(2);
        var length = Length.FromMeters(5);

        Force force = forcePerLength * length;
        Force reversed = length * forcePerLength;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsMassTimesAcceleration()
    {
        var mass = Mass.FromKilograms(2);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Force force = mass * acceleration;
        Force reversed = acceleration * mass;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsMomentumTimesAngularVelocity()
    {
        var momentum = Momentum.FromNewtonSeconds(2);
        var angularVelocity = AngularVelocity.FromRadiansPerSecond(5);

        Force force = momentum * angularVelocity;
        Force reversed = angularVelocity * momentum;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsPressureTimesArea()
    {
        var pressure = Pressure.FromPascals(2);
        var area = Area.FromSquareMeters(5);

        Force force = pressure * area;
        Force reversed = area * pressure;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsStressTimesArea()
    {
        var stress = Stress.FromPascals(2);
        var area = Area.FromSquareMeters(5);

        Force force = stress * area;
        Force reversed = area * stress;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsEnergyOverLength()
    {
        var energy = Energy.FromJoules(10);
        var length = Length.FromMeters(5);

        Force force = energy / length;

        Assert.That(force.Newtons, Is.EqualTo(2.0));
    }

    [Test]
    public void Force_IsMomentumOverTime()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var time = Time.FromSeconds(5);

        Force force = momentum / time;

        Assert.That(force.Newtons, Is.EqualTo(2.0));
    }

    [Test]
    public void Force_IsPowerOverVelocity()
    {
        var power = Power.FromWatts(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Force force = power / velocity;

        Assert.That(force.Newtons, Is.EqualTo(2.0));
    }

    [Test]
    public void Force_IsTorqueOverLength()
    {
        var torque = Torque.FromNewtonMeters(10);
        var length = Length.FromMeters(5);

        Force force = torque / length;

        Assert.That(force.Newtons, Is.EqualTo(2.0));
    }

    [Test]
    public void Force_IsWorkOverLength()
    {
        var work = Work.FromJoules(10);
        var length = Length.FromMeters(5);

        Force force = work / length;

        Assert.That(force.Newtons, Is.EqualTo(2.0));
    }

    [Test]
    public void BetweenCharges_IsCoulombsLaw()
    {
        var charge = Charge.FromCoulombs(2);
        var otherCharge = Charge.FromCoulombs(3);
        var distance = Length.FromMeters(2);

        Force force = Force.BetweenCharges(charge, otherCharge, distance);

        Assert.That(force.Newtons, Is.EqualTo(2 * 3 / (4 * Math.PI * 8.8541878188e-12 * 2 * 2)).Within(1e-3));
    }

    [Test]
    public void BetweenCharges_OfACoulombEachAtAMeter_IsTheCoulombConstant()
    {
        var charge = Charge.FromCoulombs(1);
        var distance = Length.FromMeters(1);

        Force force = Force.BetweenCharges(charge, charge, distance);

        Assert.That(force.Newtons, Is.EqualTo(8.9875517862e9).Within(10));
    }

    [Test]
    public void OfGravity_IsNewtonsLaw()
    {
        var earth = Mass.FromKilograms(5.972e24);
        var body = Mass.FromKilograms(1);
        var radius = Length.FromKilometers(6371);

        Force force = Force.OfGravity(earth, body, radius);

        Assert.That(force.Newtons, Is.EqualTo(6.67430e-11 * 5.972e24 / (6371000.0 * 6371000.0)).Within(1e-9));
    }

    [Test]
    public void Kip_IsAThousandPoundsForce()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Force.FromKips(1).Newtons, Is.EqualTo(4448.2216152605));
            Assert.That(Force.FromNewtons(8896.443230521).Kips, Is.EqualTo(2.0));
            Assert.That(Force.Parse("1 kip", CultureInfo.InvariantCulture).Newtons, Is.EqualTo(4448.2216152605));
        });
    }

    [Test]
    public void Force_IsSpecificWeightTimesVolume()
    {
        var specificWeight = SpecificWeight.FromNewtonsPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        Force force = specificWeight * volume;
        Force reversed = volume * specificWeight;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Force_IsDampingCoefficientTimesVelocity()
    {
        var dampingCoefficient = DampingCoefficient.FromNewtonSecondsPerMeter(2);
        var velocity = Velocity.FromMetersPerSecond(5);

        Force force = dampingCoefficient * velocity;
        Force reversed = velocity * dampingCoefficient;

        Assert.Multiple(() =>
        {
            Assert.That(force.Newtons, Is.EqualTo(10.0));
            Assert.That(reversed.Newtons, Is.EqualTo(10.0));
        });
    }
}
