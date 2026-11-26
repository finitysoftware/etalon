using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class ResistivityTests
{
    [Test]
    public void SIUnit_IsTheOhmMeter()
    {
        var resistivity = Resistivity.FromOhmMeters(5);

        Assert.Multiple(() =>
        {
            Assert.That(resistivity.Value, Is.EqualTo(5.0));
            Assert.That(resistivity.UnitSymbol, Is.EqualTo("Ω·m"));
            Assert.That(Resistivity.Symbol, Is.EqualTo("Ω·m"));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramMeterCubedPerSecondCubedPerAmpereSquared()
    {
        var resistivity = Resistivity.FromOhmMeters(1);

        Assert.That(resistivity.BaseFormula, Is.EqualTo("kg·m³·s⁻³·A⁻²"));
    }

    [Test]
    public void Resistivity_IsANumberOverConductivity()
    {
        var conductivity = Conductivity.FromSiemensPerMeter(4);

        Resistivity resistivity = 1 / conductivity;

        Assert.That(resistivity.OhmMeters, Is.EqualTo(0.25));
    }

    [Test]
    public void Resistivity_IsElectricFieldOverCurrentDensity()
    {
        var electricField = ElectricField.FromVoltsPerMeter(10);
        var currentDensity = CurrentDensity.FromAmperesPerSquareMeter(5);

        Resistivity resistivity = electricField / currentDensity;

        Assert.That(resistivity.OhmMeters, Is.EqualTo(2.0));
    }

    [Test]
    public void OfConductor_IsResistanceTimesCrossSectionOverLength()
    {
        var resistance = Resistance.FromOhms(10);
        var length = Length.FromMeters(5);
        var crossSection = Area.FromSquareMeters(2);

        Resistivity resistivity = Resistivity.OfConductor(resistance, length, crossSection);

        Assert.That(resistivity.OhmMeters, Is.EqualTo(4.0));
    }

    [Test]
    public void OhmCentimeter_IsAHundredthOfAnOhmMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Resistivity.FromOhmCentimeters(3).OhmMeters, Is.EqualTo(0.03));
            Assert.That(Resistivity.FromOhmMeters(1).OhmCentimeters, Is.EqualTo(100.0));
            Assert.That(Resistivity.Parse("3 Ω·cm", CultureInfo.InvariantCulture).OhmMeters, Is.EqualTo(0.03));
        });
    }

    [Test]
    public void OhmSquareMillimeterPerMeter_IsAMillionthOfAnOhmMeter()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Resistivity.FromOhmSquareMillimetersPerMeter(3).OhmMeters, Is.EqualTo(3e-6));
            Assert.That(Resistivity.FromOhmMeters(1).OhmSquareMillimetersPerMeter, Is.EqualTo(1e6));
            Assert.That(Resistivity.Parse("3 Ω·mm²/m", CultureInfo.InvariantCulture).OhmMeters, Is.EqualTo(3e-6));
        });
    }
}
