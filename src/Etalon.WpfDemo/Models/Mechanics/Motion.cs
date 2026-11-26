using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Mechanics;

// A moving mass: its momentum, and its kinetic energy by the named formula, since an operator has no place for the ½.
public sealed partial class Motion : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Momentum), nameof(KineticEnergy))]
    public partial Mass Mass { get; set; } = Mass.FromKilograms(1200);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Momentum), nameof(KineticEnergy))]
    public partial Velocity Velocity { get; set; } = Velocity.FromKilometersPerHour(90);

    public Momentum Momentum => Mass * Velocity;
    public Energy KineticEnergy => Energy.Kinetic(Mass, Velocity);
}
