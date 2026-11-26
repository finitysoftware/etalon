using Etalon.Quantities;
using Etalon.WpfDemo.Models.Conversion;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.Tests.Models;

[TestFixture]
[SetCulture("")]
public class ConverterTests
{
    [Test]
    public void Converter_StartsAtOneMeter()
    {
        var converter = new Converter();

        Assert.That((converter.Quantity.Type, converter.Value), Is.EqualTo((typeof(Length), (IPhysicalQuantity)Length.FromMeters(1))));
    }

    [Test]
    public void Quantity_StartsTheValueAtOneOfItsSIUnit()
    {
        var converter = new Converter { Value = Length.FromMeters(7) };

        converter.Quantity = QuantityCatalog.Of(typeof(Temperature));

        Assert.That(converter.Value, Is.EqualTo(Temperature.FromKelvins(1)));
    }

    [Test]
    public void Read_TakesTheValueFromATextWithAUnitOfTheQuantity()
    {
        var converter = new Converter { Quantity = QuantityCatalog.Of(typeof(Voltage)) };

        var read = converter.Read("500 mV");

        Assert.That((read, converter.Value), Is.EqualTo((true, (IPhysicalQuantity)Voltage.FromVolts(0.5))));
    }

    [Test]
    public void Read_LeavesTheValueWhereTheTextIsNotThatQuantity()
    {
        var converter = new Converter { Quantity = QuantityCatalog.Of(typeof(Voltage)) };

        var read = converter.Read("500 kg");

        Assert.That((read, converter.Value), Is.EqualTo((false, (IPhysicalQuantity)Voltage.FromVolts(1))));
    }
}
