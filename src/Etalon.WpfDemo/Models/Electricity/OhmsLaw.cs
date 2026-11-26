using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Electricity;

// Ohm's law: the current a voltage drives through a resistance, the power that goes with it and the conductance
// of that resistance.
public sealed partial class OhmsLaw : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Current), nameof(Power))]
    public partial Voltage Voltage { get; set; } = Voltage.FromVolts(3.3);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Current), nameof(Power), nameof(Conductance))]
    public partial Resistance Resistance { get; set; } = Resistance.FromKiloohms(4.7);

    public ElectricCurrent Current => Voltage / Resistance;
    public Power Power => Voltage * Current;
    public Conductance Conductance => 1 / Resistance;
}
