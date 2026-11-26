using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MassTests
{
    [Test]
    public void SIUnit_IsTheKilogram()
    {
        var mass = Mass.FromKilograms(5);

        Assert.Multiple(() =>
        {
            Assert.That(mass.Value, Is.EqualTo(5.0));
            Assert.That(mass.UnitSymbol, Is.EqualTo("kg"));
            Assert.That(Mass.Symbol, Is.EqualTo("kg"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogram()
    {
        var mass = Mass.FromKilograms(1);

        Assert.That(mass.BaseFormula, Is.EqualTo("kg"));
    }

    [Test]
    public void Gram_IsAThousandthOfAKilogram()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromGrams(1).Kilograms, Is.EqualTo(0.001));
            Assert.That(Mass.FromKilograms(1).Grams, Is.EqualTo(1000.0));
            Assert.That(Mass.Parse("1 g", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void Gram_IsExactlyAThousandthOfAKilogram()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromGrams(9).Kilograms, Is.EqualTo(0.009));
            Assert.That(Mass.FromKilograms(0.009).Grams, Is.EqualTo(9.0));
            Assert.That(Mass.FromMilligrams(9).Kilograms, Is.EqualTo(0.000009));
        });
    }

    [Test]
    public void Pound_ConvertsToKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromPounds(1).Kilograms, Is.EqualTo(0.45359237));
            Assert.That(Mass.FromKilograms(1).Pounds, Is.EqualTo(2.2046226218487757).Within(1e-12));
            Assert.That(Mass.Parse("1 lb", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(0.45359237));
        });
    }

    [Test]
    public void Ounce_ConvertsToKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromOunces(1).Kilograms, Is.EqualTo(0.028349523125));
            Assert.That(Mass.FromKilograms(1).Ounces, Is.EqualTo(35.27396194958041).Within(1e-11));
            Assert.That(Mass.Parse("1 oz", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(0.028349523125));
        });
    }

    [Test]
    public void Tonne_IsAThousandKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromTonnes(1).Kilograms, Is.EqualTo(1000.0));
            Assert.That(Mass.FromKilograms(1).Tonnes, Is.EqualTo(0.001));
            Assert.That(Mass.Parse("1 t", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(1000.0));
        });
    }

    [Test]
    public void Stone_ConvertsToKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromStones(1).Kilograms, Is.EqualTo(6.35029318));
            Assert.That(Mass.FromKilograms(1).Stones, Is.EqualTo(0.15747304441776971).Within(1e-13));
            Assert.That(Mass.Parse("1 st", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(6.35029318));
        });
    }

    [Test]
    public void Grain_ConvertsToKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromGrains(1).Kilograms, Is.EqualTo(6.479891e-5));
            Assert.That(Mass.FromKilograms(1).Grains, Is.EqualTo(15432.35835294143).Within(1e-8));
            Assert.That(Mass.Parse("1 gr", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(6.479891e-5));
        });
    }

    [Test]
    public void Slug_ConvertsToKilograms()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromSlugs(1).Kilograms, Is.EqualTo(14.593902937206364));
            Assert.That(Mass.FromKilograms(1).Slugs, Is.EqualTo(0.06852176585679176).Within(1e-15));
            Assert.That(Mass.Parse("1 slug", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(14.593902937206364).Within(1e-13));
        });
    }

    [Test]
    public void Mass_IsAreaDensityTimesArea()
    {
        var areaDensity = AreaDensity.FromKilogramsPerSquareMeter(2);
        var area = Area.FromSquareMeters(5);

        Mass mass = areaDensity * area;
        Mass reversed = area * areaDensity;

        Assert.Multiple(() =>
        {
            Assert.That(mass.Kilograms, Is.EqualTo(10.0));
            Assert.That(reversed.Kilograms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Mass_IsDensityTimesVolume()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var volume = Volume.FromCubicMeters(5);

        Mass mass = density * volume;
        Mass reversed = volume * density;

        Assert.Multiple(() =>
        {
            Assert.That(mass.Kilograms, Is.EqualTo(10.0));
            Assert.That(reversed.Kilograms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Mass_IsLinearMassDensityTimesLength()
    {
        var linearMassDensity = LinearMassDensity.FromKilogramsPerMeter(2);
        var length = Length.FromMeters(5);

        Mass mass = linearMassDensity * length;
        Mass reversed = length * linearMassDensity;

        Assert.Multiple(() =>
        {
            Assert.That(mass.Kilograms, Is.EqualTo(10.0));
            Assert.That(reversed.Kilograms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Mass_IsMassFlowRateTimesTime()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(2);
        var time = Time.FromSeconds(5);

        Mass mass = massFlowRate * time;
        Mass reversed = time * massFlowRate;

        Assert.Multiple(() =>
        {
            Assert.That(mass.Kilograms, Is.EqualTo(10.0));
            Assert.That(reversed.Kilograms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Mass_IsMolarMassTimesAmountOfSubstance()
    {
        var molarMass = MolarMass.FromKilogramsPerMole(2);
        var amountOfSubstance = AmountOfSubstance.FromMoles(5);

        Mass mass = molarMass * amountOfSubstance;
        Mass reversed = amountOfSubstance * molarMass;

        Assert.Multiple(() =>
        {
            Assert.That(mass.Kilograms, Is.EqualTo(10.0));
            Assert.That(reversed.Kilograms, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void Mass_IsEnergyOverSpecificEnergy()
    {
        var energy = Energy.FromJoules(10);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Mass mass = energy / specificEnergy;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void Mass_IsForceOverAcceleration()
    {
        var force = Force.FromNewtons(10);
        var acceleration = Acceleration.FromMetersPerSecondSquared(5);

        Mass mass = force / acceleration;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void Mass_IsHeatCapacityOverSpecificHeatCapacity()
    {
        var heatCapacity = HeatCapacity.FromJoulesPerKelvin(10);
        var specificHeatCapacity = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(5);

        Mass mass = heatCapacity / specificHeatCapacity;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void Mass_IsHeatOverSpecificEnergy()
    {
        var heat = Heat.FromJoules(10);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        Mass mass = heat / specificEnergy;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void Mass_IsMomentumOverVelocity()
    {
        var momentum = Momentum.FromNewtonSeconds(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        Mass mass = momentum / velocity;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void Mass_IsPowerOverSpecificPower()
    {
        var power = Power.FromWatts(10);
        var specificPower = SpecificPower.FromWattsPerKilogram(5);

        Mass mass = power / specificPower;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }

    [Test]
    public void ShortTon_IsTwoThousandPounds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromShortTons(1).Kilograms, Is.EqualTo(907.18474));
            Assert.That(Mass.FromKilograms(1).ShortTons, Is.EqualTo(0.001102311310924388).Within(1e-17));
            Assert.That(Mass.Parse("1 sh tn", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(907.18474));
        });
    }

    [Test]
    public void LongTon_IsTwoThousandTwoHundredFortyPounds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromLongTons(1).Kilograms, Is.EqualTo(1016.0469088));
            Assert.That(Mass.FromKilograms(1).LongTons, Is.EqualTo(0.0009842065276110606).Within(1e-17));
            Assert.That(Mass.Parse("1 long tn", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(1016.0469088));
        });
    }

    [Test]
    public void Dalton_IsTheAtomicMassConstant()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Mass.FromDaltons(1).Kilograms, Is.EqualTo(PhysicalConstants.AtomicMassConstant.Kilograms));
            Assert.That(Mass.FromKilograms(1.66053906892e-27).Daltons, Is.EqualTo(1.0));
            Assert.That(Mass.Parse("1 Da", CultureInfo.InvariantCulture).Kilograms, Is.EqualTo(PhysicalConstants.AtomicMassConstant.Kilograms));
        });
    }

    [Test]
    public void Mass_IsVolumeOverSpecificVolume()
    {
        var volume = Volume.FromCubicMeters(10);
        var specificVolume = SpecificVolume.FromCubicMetersPerKilogram(5);

        Mass mass = volume / specificVolume;

        Assert.That(mass.Kilograms, Is.EqualTo(2.0));
    }
}
