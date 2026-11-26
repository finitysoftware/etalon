using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagneticReluctanceTests
{
    [Test]
    public void SIUnit_IsTheAmperePerWeber()
    {
        var magneticReluctance = MagneticReluctance.FromAmperesPerWeber(5);

        Assert.Multiple(() =>
        {
            Assert.That(magneticReluctance.Value, Is.EqualTo(5.0));
            Assert.That(magneticReluctance.UnitSymbol, Is.EqualTo("A/Wb"));
            Assert.That(MagneticReluctance.Symbol, Is.EqualTo("A/Wb"));
        });
    }

    [Test]
    public void BaseFormula_IsSecondSquaredAmpereSquaredPerKilogramPerMeterSquared()
    {
        var magneticReluctance = MagneticReluctance.FromAmperesPerWeber(1);

        Assert.That(magneticReluctance.BaseFormula, Is.EqualTo("kg⁻¹·m⁻²·s²·A²"));
    }

    [Test]
    public void OfCore_IsTheLengthOverThePermeabilityAndTheCrossSection()
    {
        var length = Length.FromMeters(0.5);
        var permeability = Permeability.FromHenriesPerMeter(0.001);
        var crossSection = Area.FromSquareMeters(0.01);

        MagneticReluctance reluctance = MagneticReluctance.OfCore(length, permeability, crossSection);

        Assert.That(reluctance.AmperesPerWeber, Is.EqualTo(50000.0).Within(1e-6));
    }

    [Test]
    public void MagneticReluctance_IsMagnetomotiveForceOverMagneticFlux()
    {
        var magnetomotiveForce = MagnetomotiveForce.FromAmperes(10);
        var magneticFlux = MagneticFlux.FromWebers(5);

        MagneticReluctance magneticReluctance = magnetomotiveForce / magneticFlux;

        Assert.That(magneticReluctance.AmperesPerWeber, Is.EqualTo(2.0));
    }
}
