using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Rotation;

// A turning wheel: the arc an angle spans on its rim, and the velocity of the rim.
public sealed partial class Wheel : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Arc), nameof(RimVelocity))]
    public partial Length Radius { get; set; } = Length.FromMeters(0.5);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Arc))]
    public partial Angle Angle { get; set; } = Angle.FromDegrees(90);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(RimVelocity))]
    public partial AngularVelocity Speed { get; set; } = AngularVelocity.FromRevolutionsPerMinute(60);

    public Length Arc => Radius * Angle;
    public Velocity RimVelocity => Speed * Radius;
}
