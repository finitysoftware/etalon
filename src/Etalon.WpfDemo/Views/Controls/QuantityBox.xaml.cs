using System.Windows;
using System.Windows.Controls;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.Views.Controls;

// A quantity on a card: its label, its number, the list of the units it can be shown in, and its value in SI as the
// quantity itself writes it. A result is read-only; its unit can still be chosen.
public partial class QuantityBox : UserControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(nameof(Label), typeof(string), typeof(QuantityBox));

    public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(QuantityBox));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(IPhysicalQuantity), typeof(QuantityBox),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (box, _) => ((QuantityBox)box).ListUnits()));

    public QuantityBox() => InitializeComponent();

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public IPhysicalQuantity? Value
    {
        get => (IPhysicalQuantity?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    // The unit the number starts in, by the name of its property.
    public string Unit { get; set; } = "";

    // The units are those of the value's type, which is known once the first value arrives.
    private void ListUnits()
    {
        if (Value is null || Units.ItemsSource is not null) return;

        var quantity = QuantityCatalog.Of(Value.GetType());
        Units.ItemsSource = quantity.Units;
        Units.SelectedItem = quantity.UnitNamed(Unit);
    }
}
