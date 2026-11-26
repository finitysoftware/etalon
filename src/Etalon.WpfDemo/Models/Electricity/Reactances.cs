using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Electricity;

// What a coil and a capacitor are to an alternating current: a reactance and a susceptance, which are not the
// resistance and the conductance that turn power to heat. The formulas are stated for the angular frequency, so the
// frequency in hertz is converted first: its product with an inductance does not compile.
public sealed partial class Reactances : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(AngularFrequency), nameof(InductiveReactance), nameof(CapacitiveSusceptance))]
    public partial Frequency Frequency { get; set; } = Frequency.FromHertz(50);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(InductiveReactance))]
    public partial Inductance Inductance { get; set; } = Inductance.FromMillihenries(10);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(CapacitiveSusceptance))]
    public partial Capacitance Capacitance { get; set; } = Capacitance.FromMicrofarads(100);

    public AngularVelocity AngularFrequency => Frequency.ToAngularVelocity();
    public Reactance InductiveReactance => Inductance * AngularFrequency;
    public Susceptance CapacitiveSusceptance => Capacitance * AngularFrequency;
}
