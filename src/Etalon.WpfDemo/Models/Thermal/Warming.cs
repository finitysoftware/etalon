using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Thermal;

// Two temperatures and the rise between them. A temperature is a point on a scale and the rise is an amount: two
// temperatures can be subtracted and cannot be added.
public sealed partial class Warming : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Rise))]
    public partial Temperature Initial { get; set; } = Temperature.FromDegreesCelsius(20);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Rise))]
    public partial Temperature Final { get; set; } = Temperature.FromDegreesCelsius(80);

    public TemperatureDifference Rise => Final - Initial;
}
