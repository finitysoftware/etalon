using System.Globalization;
using Etalon.Quantities;

namespace Etalon.Tests.Quantities;

[TestFixture]
public class MagneticFieldTests
{
    [Test]
    public void SIUnit_IsTheTesla()
    {
        var magneticField = MagneticField.FromTeslas(5);

        Assert.Multiple(() =>
        {
            Assert.That(magneticField.Value, Is.EqualTo(5.0));
            Assert.That(magneticField.UnitSymbol, Is.EqualTo("T"));
            Assert.That(MagneticField.Symbol, Is.EqualTo("T"));
        });
    }

    [Test]
    public void Gauss_IsATenThousandthOfATesla()
    {
        Assert.Multiple(() =>
        {
            Assert.That(MagneticField.FromGauss(3).Teslas, Is.EqualTo(0.0003));
            Assert.That(MagneticField.FromTeslas(1).Gauss, Is.EqualTo(1e4));
            Assert.That(MagneticField.Parse("1 G", CultureInfo.InvariantCulture).Teslas, Is.EqualTo(1e-4));
        });
    }

    [Test]
    public void BaseFormula_IsKilogramPerSecondSquaredPerAmpere()
    {
        var magneticField = MagneticField.FromTeslas(1);

        Assert.That(magneticField.BaseFormula, Is.EqualTo("kg·s⁻²·A⁻¹"));
    }

    [Test]
    public void MagneticField_IsPermeabilityTimesMagneticFieldStrength()
    {
        var permeability = Permeability.FromHenriesPerMeter(2);
        var magneticFieldStrength = MagneticFieldStrength.FromAmperesPerMeter(5);

        MagneticField magneticField = permeability * magneticFieldStrength;
        MagneticField reversed = magneticFieldStrength * permeability;

        Assert.Multiple(() =>
        {
            Assert.That(magneticField.Teslas, Is.EqualTo(10.0));
            Assert.That(reversed.Teslas, Is.EqualTo(10.0));
        });
    }

    [Test]
    public void MagneticField_IsElectricFieldOverVelocity()
    {
        var electricField = ElectricField.FromVoltsPerMeter(10);
        var velocity = Velocity.FromMetersPerSecond(5);

        MagneticField magneticField = electricField / velocity;

        Assert.That(magneticField.Teslas, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticField_IsEnergyOverMagneticDipoleMoment()
    {
        var energy = Energy.FromJoules(10);
        var magneticDipoleMoment = MagneticDipoleMoment.FromAmpereSquareMeters(5);

        MagneticField magneticField = energy / magneticDipoleMoment;

        Assert.That(magneticField.Teslas, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticField_IsForcePerLengthOverElectricCurrent()
    {
        var forcePerLength = ForcePerLength.FromNewtonsPerMeter(10);
        var electricCurrent = ElectricCurrent.FromAmperes(5);

        MagneticField magneticField = forcePerLength / electricCurrent;

        Assert.That(magneticField.Teslas, Is.EqualTo(2.0));
    }

    [Test]
    public void MagneticField_IsMagneticFluxOverArea()
    {
        var magneticFlux = MagneticFlux.FromWebers(10);
        var area = Area.FromSquareMeters(5);

        MagneticField magneticField = magneticFlux / area;

        Assert.That(magneticField.Teslas, Is.EqualTo(2.0));
    }
}
