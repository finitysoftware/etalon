using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class UnitPrefixTests
{
    [Test]
    public void Quecto_IsTenToTheMinusThirty()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromQuectometers(1).Meters, Is.EqualTo(1e-30));
            Assert.That(Length.FromMeters(1).Quectometers, Is.EqualTo(1e30).Within(1e18));
        });
    }

    [Test]
    public void Ronto_IsTenToTheMinusTwentySeven()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromRontometers(1).Meters, Is.EqualTo(1e-27));
            Assert.That(Length.FromMeters(1).Rontometers, Is.EqualTo(1e27));
        });
    }

    [Test]
    public void Yocto_IsTenToTheMinusTwentyFour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromYoctometers(1).Meters, Is.EqualTo(1e-24));
            Assert.That(Length.FromMeters(1).Yoctometers, Is.EqualTo(1e24).Within(1e12));
        });
    }

    [Test]
    public void Zepto_IsTenToTheMinusTwentyOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromZeptometers(1).Meters, Is.EqualTo(1e-21));
            Assert.That(Length.FromMeters(1).Zeptometers, Is.EqualTo(1e21).Within(1e9));
        });
    }

    [Test]
    public void Atto_IsTenToTheMinusEighteen()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromAttometers(1).Meters, Is.EqualTo(1e-18));
            Assert.That(Length.FromMeters(1).Attometers, Is.EqualTo(1e18).Within(1e6));
        });
    }

    [Test]
    public void Femto_IsTenToTheMinusFifteen()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromFemtometers(1).Meters, Is.EqualTo(1e-15));
            Assert.That(Length.FromMeters(1).Femtometers, Is.EqualTo(1e15).Within(1e3));
        });
    }

    [Test]
    public void Pico_IsTenToTheMinusTwelve()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromPicometers(1).Meters, Is.EqualTo(1e-12));
            Assert.That(Length.FromMeters(1).Picometers, Is.EqualTo(1e12));
        });
    }

    [Test]
    public void Nano_IsTenToTheMinusNine()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromNanometers(1).Meters, Is.EqualTo(1e-9));
            Assert.That(Length.FromMeters(1).Nanometers, Is.EqualTo(1e9).Within(1e-3));
        });
    }

    [Test]
    public void Micro_IsTenToTheMinusSix()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMicrometers(1).Meters, Is.EqualTo(1e-6));
            Assert.That(Length.FromMeters(1).Micrometers, Is.EqualTo(1e6));
        });
    }

    [Test]
    public void Milli_IsTenToTheMinusThree()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMillimeters(1).Meters, Is.EqualTo(1e-3));
            Assert.That(Length.FromMeters(1).Millimeters, Is.EqualTo(1e3));
        });
    }

    [Test]
    public void Centi_IsTenToTheMinusTwo()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromCentimeters(1).Meters, Is.EqualTo(1e-2));
            Assert.That(Length.FromMeters(1).Centimeters, Is.EqualTo(1e2));
        });
    }

    [Test]
    public void Deci_IsTenToTheMinusOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromDecimeters(1).Meters, Is.EqualTo(1e-1));
            Assert.That(Length.FromMeters(1).Decimeters, Is.EqualTo(1e1));
        });
    }

    [Test]
    public void Deca_IsTenToTheOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromDecameters(1).Meters, Is.EqualTo(1e1));
            Assert.That(Length.FromMeters(1).Decameters, Is.EqualTo(1e-1));
        });
    }

    [Test]
    public void Hecto_IsTenToTheTwo()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromHectometers(1).Meters, Is.EqualTo(1e2));
            Assert.That(Length.FromMeters(1).Hectometers, Is.EqualTo(1e-2));
        });
    }

    [Test]
    public void Kilo_IsTenToTheThree()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromKilometers(1).Meters, Is.EqualTo(1e3));
            Assert.That(Length.FromMeters(1).Kilometers, Is.EqualTo(1e-3));
        });
    }

    [Test]
    public void Mega_IsTenToTheSix()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromMegameters(1).Meters, Is.EqualTo(1e6));
            Assert.That(Length.FromMeters(1).Megameters, Is.EqualTo(1e-6));
        });
    }

    [Test]
    public void Giga_IsTenToTheNine()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromGigameters(1).Meters, Is.EqualTo(1e9));
            Assert.That(Length.FromMeters(1).Gigameters, Is.EqualTo(1e-9));
        });
    }

    [Test]
    public void Tera_IsTenToTheTwelve()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromTerameters(1).Meters, Is.EqualTo(1e12));
            Assert.That(Length.FromMeters(1).Terameters, Is.EqualTo(1e-12));
        });
    }

    [Test]
    public void Peta_IsTenToTheFifteen()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromPetameters(1).Meters, Is.EqualTo(1e15));
            Assert.That(Length.FromMeters(1).Petameters, Is.EqualTo(1e-15));
        });
    }

    [Test]
    public void Exa_IsTenToTheEighteen()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromExameters(1).Meters, Is.EqualTo(1e18));
            Assert.That(Length.FromMeters(1).Exameters, Is.EqualTo(1e-18));
        });
    }

    [Test]
    public void Zetta_IsTenToTheTwentyOne()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromZettameters(1).Meters, Is.EqualTo(1e21));
            Assert.That(Length.FromMeters(1).Zettameters, Is.EqualTo(1e-21));
        });
    }

    [Test]
    public void Yotta_IsTenToTheTwentyFour()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromYottameters(1).Meters, Is.EqualTo(1e24));
            Assert.That(Length.FromMeters(1).Yottameters, Is.EqualTo(1e-24).Within(1e-36));
        });
    }

    [Test]
    public void Ronna_IsTenToTheTwentySeven()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromRonnameters(1).Meters, Is.EqualTo(1e27));
            Assert.That(Length.FromMeters(1).Ronnameters, Is.EqualTo(1e-27));
        });
    }

    [Test]
    public void Quetta_IsTenToTheThirty()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Length.FromQuettameters(1).Meters, Is.EqualTo(1e30));
            Assert.That(Length.FromMeters(1).Quettameters, Is.EqualTo(1e-30).Within(1e-42));
        });
    }
}
