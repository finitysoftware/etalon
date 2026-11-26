using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Rotation;

// The power a shaft delivers. The formula is stated for an angular velocity: a torque times a frequency does not
// compile, because it would be 2π too small.
public sealed partial class Shaft : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Power))]
    public partial Torque Torque { get; set; } = Torque.FromNewtonMeters(20);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Power))]
    public partial AngularVelocity Speed { get; set; } = AngularVelocity.FromRevolutionsPerMinute(1500);

    public Power Power => Torque * Speed;
}
