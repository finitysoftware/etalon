using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Mechanics;

// The force that accelerates a mass, and the pressure of that force on an area.
public sealed partial class ForceAndPressure : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Force), nameof(Pressure))]
    public partial Mass Mass { get; set; } = Mass.FromKilograms(75);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Force), nameof(Pressure))]
    public partial Acceleration Acceleration { get; set; } = Acceleration.FromMetersPerSecondSquared(9.81);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Pressure))]
    public partial Area Area { get; set; } = Area.FromSquareCentimeters(200);

    public Force Force => Mass * Acceleration;
    public Pressure Pressure => Force / Area;
}
