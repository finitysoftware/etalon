using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Electricity;

// A capacitor charged through a resistor: how fast it charges and how much charge it holds at the supply voltage.
public sealed partial class RcCircuit : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Charge))]
    public partial Voltage Supply { get; set; } = Voltage.FromVolts(5);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(TimeConstant))]
    public partial Resistance Resistance { get; set; } = Resistance.FromKiloohms(10);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(TimeConstant), nameof(Charge))]
    public partial Capacitance Capacitance { get; set; } = Capacitance.FromMicrofarads(100);

    public Time TimeConstant => Resistance * Capacitance;
    public Charge Charge => Capacitance * Supply;
}
