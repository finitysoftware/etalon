using Etalon.Quantities;
using Etalon.WpfDemo.Views.Controls;

namespace Etalon.WpfDemo.Tests.Controls;

[TestFixture]
[SetCulture("")]
[Apartment(ApartmentState.STA)]
public class UnitTextBoxTests
{
    private static UnitTextBox Millivolts(double volts) =>
        new() { Unit = nameof(Voltage.Millivolts), Value = Voltage.FromVolts(volts) };

    [Test]
    public void Text_IsTheValueInItsUnit()
    {
        var box = Millivolts(3.3);

        Assert.That(box.Text, Is.EqualTo("3300"));
    }

    [Test]
    public void Text_ThatIsTyped_SetsTheValueAndStaysAsTyped()
    {
        var box = Millivolts(3.3);

        box.Text = "250.";

        Assert.That((box.Value, box.Text, box.IsRejected), Is.EqualTo(((IPhysicalQuantity)Voltage.FromMillivolts(250), "250.", false)));
    }

    [Test]
    public void Text_ThatIsNoNumber_IsRejectedAndLeavesTheValue()
    {
        var box = Millivolts(3.3);

        box.Text = "abc";

        Assert.That((box.Value, box.IsRejected), Is.EqualTo(((IPhysicalQuantity)Voltage.FromVolts(3.3), true)));
    }

    [Test]
    public void Unit_RewritesTheTextAndLeavesTheValue()
    {
        var box = Millivolts(3.3);
        box.Text = "abc";

        box.Unit = nameof(Voltage.Volts);

        Assert.That((box.Text, box.Value, box.IsRejected), Is.EqualTo(("3.3", (IPhysicalQuantity)Voltage.FromVolts(3.3), false)));
    }

    [Test]
    public void Value_SetFromOutside_RewritesTheText()
    {
        var box = Millivolts(3.3);

        box.Value = Voltage.FromVolts(12);

        Assert.That(box.Text, Is.EqualTo("12000"));
    }
}
