using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Runtime;

// One side of a runtime operation: a number, the quantity it is, and the power it is raised to.
public sealed partial class Operand : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Quantity))]
    public partial PhysicalQuantityType Type { get; set; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Quantity))]
    public partial double Value { get; set; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Quantity))]
    public partial int Exponent { get; set; } = 1;

    public PhysicalQuantity Quantity => new(Value, Type, Exponent);

    public void Show(PhysicalQuantity quantity) => (Type, Value, Exponent) = (quantity.Type, quantity.Value, quantity.Exponent);
}
