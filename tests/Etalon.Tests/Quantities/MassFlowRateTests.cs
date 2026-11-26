using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MassFlowRateTests
{
    [Test]
    public void SIUnit_IsTheKilogramPerSecond()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(5);

        Assert.Multiple(() =>
        {
            Assert.That(massFlowRate.Value, Is.EqualTo(5.0));
            Assert.That(massFlowRate.UnitSymbol, Is.EqualTo("kg/s"));
            Assert.That(MassFlowRate.Symbol, Is.EqualTo("kg/s"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecond()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(1);

        Assert.That(massFlowRate.BaseFormula, Is.EqualTo("kg·s⁻¹"));
    }

    [Test]
    public void GramPerSecond_IsAThousandthOfAKilogramPerSecond()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MassFlowRate.FromGramsPerSecond(1).KilogramsPerSecond, Is.EqualTo(0.001));
            Assert.That(MassFlowRate.FromKilogramsPerSecond(1).GramsPerSecond, Is.EqualTo(1000.0));
            Assert.That(MassFlowRate.Parse("1 g/s", CultureInfo.InvariantCulture).KilogramsPerSecond, Is.EqualTo(0.001));
        });
    }

    [Test]
    public void KilogramPerHour_IsExactlyAKilogramInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MassFlowRate.FromKilogramsPerHour(7).KilogramsPerSecond, Is.EqualTo(7.0 / 3600.0));
            Assert.That(MassFlowRate.FromKilogramsPerSecond(10).KilogramsPerHour, Is.EqualTo(36000.0));
            Assert.That(MassFlowRate.Parse("7 kg/h", CultureInfo.InvariantCulture).KilogramsPerSecond, Is.EqualTo(7.0 / 3600.0));
        });
    }

    [Test]
    public void MassFlowRate_IsDensityTimesVolumeFlowRate()
    {
        var density = Density.FromKilogramsPerCubicMeter(2);
        var volumeFlowRate = VolumeFlowRate.FromCubicMetersPerSecond(5);

        MassFlowRate massFlowRate = density * volumeFlowRate;
        MassFlowRate reversed = volumeFlowRate * density;

        Assert.Multiple(() =>
        {
            Assert.That(massFlowRate.KilogramsPerSecond, Is.EqualTo(10.0));
            Assert.That(reversed.KilogramsPerSecond, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MassFlowRate_IsMassOverTime()
    {
        var mass = Mass.FromKilograms(10);
        var time = Time.FromSeconds(5);

        MassFlowRate massFlowRate = mass / time;

        Assert.That(massFlowRate.KilogramsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void MassFlowRate_IsPowerOverSpecificEnergy()
    {
        var power = Power.FromWatts(10);
        var specificEnergy = SpecificEnergy.FromJoulesPerKilogram(5);

        MassFlowRate massFlowRate = power / specificEnergy;

        Assert.That(massFlowRate.KilogramsPerSecond, Is.EqualTo(2.0));
    }

    [Test]
    public void PoundPerHour_IsAPoundInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MassFlowRate.FromPoundsPerHour(3).KilogramsPerSecond, Is.EqualTo(0.00037799364166666666));
            Assert.That(MassFlowRate.FromKilogramsPerSecond(0.45359237).PoundsPerHour, Is.EqualTo(3600.0).Within(1e-9));
            Assert.That(MassFlowRate.Parse("3 lb/h", CultureInfo.InvariantCulture).KilogramsPerSecond, Is.EqualTo(0.00037799364166666666));
        });
    }

    [Test]
    public void TonnePerHour_IsATonneInAnHour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MassFlowRate.FromTonnesPerHour(9).KilogramsPerSecond, Is.EqualTo(2.5));
            Assert.That(MassFlowRate.FromKilogramsPerSecond(2.5).TonnesPerHour, Is.EqualTo(9.0));
            Assert.That(MassFlowRate.Parse("9 t/h", CultureInfo.InvariantCulture).KilogramsPerSecond, Is.EqualTo(2.5));
        });
    }

    [Test]
    public void AsDampingCoefficient_KeepsTheValue()
    {
        var massFlowRate = MassFlowRate.FromKilogramsPerSecond(5);

        DampingCoefficient dampingCoefficient = massFlowRate.AsDampingCoefficient();

        Assert.That(dampingCoefficient.NewtonSecondsPerMeter, Is.EqualTo(5.0));
    }
}
