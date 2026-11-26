using System.Windows;
using System.Windows.Controls;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.Views.Controls;

// A text box that shows a quantity as a number in one of its units and reads it back. The value stays the typed
// quantity and the unit is only how it is written, so another unit rewrites the number and nothing else. What is
// typed stays as typed; the text is rewritten when the value or the unit changes elsewhere.
public sealed class UnitTextBox : TextBox
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(IPhysicalQuantity), typeof(UnitTextBox),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (box, _) => ((UnitTextBox)box).ShowValue()));

    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit), typeof(string), typeof(UnitTextBox), new PropertyMetadata("", (box, _) => ((UnitTextBox)box).ShowValue()));

    private static readonly DependencyPropertyKey IsRejectedKey = DependencyProperty.RegisterReadOnly(
        nameof(IsRejected), typeof(bool), typeof(UnitTextBox), new PropertyMetadata(false));

    public static readonly DependencyProperty IsRejectedProperty = IsRejectedKey.DependencyProperty;

    // Set while the box itself writes the value or the text, so that one does not answer the other.
    private bool writing;

    public IPhysicalQuantity? Value
    {
        get => (IPhysicalQuantity?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    // The name of the unit's property, such as Millivolts.
    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    // The text is no number, and the value is still what it was.
    public bool IsRejected => (bool)GetValue(IsRejectedProperty);

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        if (writing || Value is null) return;

        var read = QuantityText.Read(Text, Value.GetType(), Unit);
        SetValue(IsRejectedKey, read is null);
        if (read is not null) Write(() => SetCurrentValue(ValueProperty, read));
    }

    private void ShowValue()
    {
        if (writing || Value is null) return;

        Write(() => Text = QuantityText.Number(Value, Unit));
        SetValue(IsRejectedKey, false);
    }

    private void Write(Action change)
    {
        writing = true;
        change();
        writing = false;
    }
}
