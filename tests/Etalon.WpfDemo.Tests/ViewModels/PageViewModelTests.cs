using Etalon.Quantities;
using Etalon.WpfDemo.Models.Conversion;
using Etalon.WpfDemo.Models.Runtime;
using Etalon.WpfDemo.Models.Units;
using Etalon.WpfDemo.ViewModels;
using Etalon.WpfDemo.ViewModels.Conversion;
using Etalon.WpfDemo.ViewModels.Runtime;

namespace Etalon.WpfDemo.Tests.ViewModels;

[TestFixture]
[SetCulture("")]
public class PageViewModelTests
{
    [Test]
    public void Converter_ShowsTheQuantityAndTheValueOfItsModel()
    {
        var converter = new Converter();
        var page = new ConverterViewModel(converter);
        var changed = Changes.Of(page);

        page.Quantity = QuantityCatalog.Of(typeof(Voltage));
        page.Value = Voltage.FromVolts(5);

        Assert.That((converter.Quantity.Type, converter.Value), Is.EqualTo((typeof(Voltage), (IPhysicalQuantity)Voltage.FromVolts(5))));
        Assert.That(changed, Does.Contain(nameof(page.Quantity)).And.Contain(nameof(page.Value)));
    }

    [Test]
    public void Converter_KeepsTheQuantityWhenTheListThatNoLongerShowsItSelectsNothing()
    {
        var page = new ConverterViewModel(new Converter());

        page.Quantity = null;

        Assert.That(page.Quantity.Type, Is.EqualTo(typeof(Length)));
    }

    [Test]
    public void Converter_NarrowsItsQuantitiesByTheFilter()
    {
        var page = new ConverterViewModel(new Converter());
        var changed = Changes.Of(page);

        page.Filter = "veloc";

        Assert.That(page.Quantities.Select(quantity => quantity.Title), Is.EqualTo(new[] { "Angular Velocity", "Velocity" }));
        Assert.That(changed, Does.Contain(nameof(page.Quantities)));
    }

    [Test]
    public void Converter_ReadsTheTextAndSaysWhenItIsNotThatQuantity()
    {
        var converter = new Converter { Quantity = QuantityCatalog.Of(typeof(Voltage)) };
        var page = new ConverterViewModel(converter);

        page.Text = "500 mV";
        var read = (converter.Value, page.IsTextRejected);
        page.Text = "500 kg";
        var rejected = (converter.Value, page.IsTextRejected);
        page.Text = "";

        Assert.That(
            (read, rejected, page.IsTextRejected),
            Is.EqualTo((((IPhysicalQuantity)Voltage.FromVolts(0.5), false), ((IPhysicalQuantity)Voltage.FromVolts(0.5), true), false)));
    }

    [Test]
    public void Converter_ClearsTheTextForAnotherQuantity()
    {
        var page = new ConverterViewModel(new Converter()) { Text = "abc" };

        page.Quantity = QuantityCatalog.Of(typeof(Voltage));

        Assert.That((page.Text, page.IsTextRejected), Is.EqualTo(("", false)));
    }

    [Test]
    public void Runtime_ShowsTheOperandsAndTheResultOfItsModel()
    {
        var calculation = new RuntimeCalculation();
        var page = new RuntimeViewModel(calculation);
        var changed = Changes.Of(page);

        page.Left.Type = PhysicalQuantityType.Length;
        page.Left.Value = 6;
        page.Right.Type = PhysicalQuantityType.Time;
        page.Right.Value = 2;
        page.Right.Exponent = -1;

        Assert.That(
            (calculation.Left.Quantity, calculation.Right.Quantity, page.Outcome),
            Is.EqualTo((new PhysicalQuantity(6, PhysicalQuantityType.Length), new PhysicalQuantity(2, PhysicalQuantityType.Time, -1), calculation.Outcome)));
        Assert.That(page.Outcome.Text, Is.EqualTo("12 m/s"));
        Assert.That(changed, Does.Contain(nameof(page.Outcome)));
    }

    [Test]
    public void Runtime_PassesTheOperatorToItsModelAndTellsTheView()
    {
        var calculation = new RuntimeCalculation();
        var page = new RuntimeViewModel(calculation);
        var changed = Changes.Of(page);

        page.Operator = Operator.Divide;

        Assert.That((calculation.Operator, page.Operator), Is.EqualTo((Operator.Divide, Operator.Divide)));
        Assert.That(changed, Does.Contain(nameof(page.Operator)).And.Contain(nameof(page.Outcome)));
    }

    [Test]
    public void Runtime_FillsInAnExample()
    {
        var page = new RuntimeViewModel(new RuntimeCalculation());
        var example = page.Examples.Single(candidate => candidate.Title == "Torque × Frequency");

        page.ShowCommand.Execute(example);

        Assert.That(
            (page.Left.Type, page.Left.Value, page.Left.Exponent, page.Operator, page.Right.Type, page.Outcome.IsRefused),
            Is.EqualTo((PhysicalQuantityType.Torque, 2.0, 1, Operator.Multiply, PhysicalQuantityType.Frequency, true)));
    }

    [Test]
    public void Runtime_OffersEveryTypeOperatorAndExample()
    {
        var page = new RuntimeViewModel(new RuntimeCalculation());

        Assert.That(
            (page.Types, page.Examples, string.Concat(page.Operators.Select(choice => choice.Symbol))),
            Is.EqualTo((RuntimeCalculation.Types, RuntimeExamples.All, "×÷+−")));
    }

    [Test]
    public void Shell_HasAViewModelForEveryPage()
    {
        var shell = new ShellViewModel();

        Assert.That(
            new object[] { shell.Converter, shell.Electricity, shell.Mechanics, shell.Rotation, shell.Heat, shell.Runtime },
            Is.All.Not.Null);
    }
}
