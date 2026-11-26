using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ConductivityTests
{
    [Test]
    public void SIUnit_IsTheSiemensPerMeter()
    {
        var conductivity = Conductivity.FromSiemensPerMeter(5);

        Assert.Multiple(() =>
        {
            Assert.That(conductivity.Value, Is.EqualTo(5.0));
            Assert.That(conductivity.UnitSymbol, Is.EqualTo("S/m"));
            Assert.That(Conductivity.Symbol, Is.EqualTo("S/m"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondCubedAmpereSquaredPerKilogramPerMeterCubed()
    {
        var conductivity = Conductivity.FromSiemensPerMeter(1);

        Assert.That(conductivity.BaseFormula, Is.EqualTo("kg⁻¹·m⁻³·s³·A²"));
    }

    [Test]
    public void Conductivity_IsANumberOverResistivity()
    {
        var resistivity = Resistivity.FromOhmMeters(4);

        Conductivity conductivity = 1 / resistivity;

        Assert.That(conductivity.SiemensPerMeter, Is.EqualTo(0.25));
    }

    [Test]
    public void Conductivity_IsCurrentDensityOverElectricField()
    {
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(10);
        var electricField = ElectricField.FromVoltsPerMeter(5);

        Conductivity conductivity = currentDensity / electricField;

        Assert.That(conductivity.SiemensPerMeter, Is.EqualTo(2.0));
    }

    [Test]
    public void OfConductor_IsConductanceTimesLengthOverCrossSection()
    {
        var conductance = Conductance.FromSiemens(10);
        var length = Length.FromMeters(2);
        var crossSection = Area.FromSquareMeters(5);

        Conductivity conductivity = Conductivity.OfConductor(conductance, length, crossSection);

        Assert.That(conductivity.SiemensPerMeter, Is.EqualTo(4.0));
    }

    [Test]
    public void MicrosiemensPerCentimeter_IsATenThousandthOfASiemensPerMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Conductivity.FromMicrosiemensPerCentimeter(3).SiemensPerMeter, Is.EqualTo(0.0003));
            Assert.That(Conductivity.FromSiemensPerMeter(1).MicrosiemensPerCentimeter, Is.EqualTo(1e4));
            Assert.That(Conductivity.Parse("3 μS/cm", CultureInfo.InvariantCulture).SiemensPerMeter, Is.EqualTo(0.0003));
        });
    }
}
