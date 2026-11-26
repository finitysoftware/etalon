using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Rotation;

// What repeats with a period, as a frequency and as an angular velocity. One over a period is the frequency; one
// over a time that is not said to be a period is no operator, because one over a time constant would be an angular
// velocity.
public sealed partial class Cycle : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Frequency), nameof(AngularVelocity))]
    public partial Period Period { get; set; } = Period.FromMilliseconds(20);

    public Frequency Frequency => 1 / Period;
    public AngularVelocity AngularVelocity => AngularVelocity.FromPeriod(Period);
}
