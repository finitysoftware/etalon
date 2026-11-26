using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Mechanics;

// A force that moves something over a distance in some time: the work it does, its power and the average velocity.
public sealed partial class WorkAndPower : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Work), nameof(Power))]
    public partial Force Force { get; set; } = Force.FromNewtons(500);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Work), nameof(Power), nameof(Velocity))]
    public partial Length Distance { get; set; } = Length.FromMeters(20);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Power), nameof(Velocity))]
    public partial Time Duration { get; set; } = Time.FromSeconds(10);

    public Work Work => Force * Distance;
    public Power Power => Work / Duration;
    public Velocity Velocity => Distance / Duration;
}
